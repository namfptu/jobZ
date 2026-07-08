using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using JobGenZZ.Models;

namespace JobGenZZ.Pages.Recruiter
{
    [Authorize(Roles = "Recruiter")]
    public class SaveJobModel : PageModel
    {
        private readonly StudentJobZoneContext _context;

        public SaveJobModel(StudentJobZoneContext context)
        {
            _context = context;
        }

        [BindProperty]
        public JobPost Job { get; set; } = new();

        [BindProperty]
        public string SelectedProvince { get; set; } = string.Empty;

        [BindProperty]
        public string SelectedWard { get; set; } = string.Empty;

        public List<SelectListItem> Categories { get; set; } = new();

        public string? ErrorMessage { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            await PopulateDropdownsAsync();

            if (id.HasValue)
            {
                var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!int.TryParse(userIdStr, out int userId)) return RedirectToPage("/Auth/Login");

                var recruiter = await _context.RecruiterProfiles.FirstOrDefaultAsync(r => r.UserId == userId);
                if (recruiter == null) return NotFound();

                var job = await _context.JobPosts
                    .Include(j => j.Location)
                    .FirstOrDefaultAsync(j => j.JobId == id.Value && j.RecruiterId == recruiter.RecruiterId);
                if (job == null) return NotFound();

                Job = job;
                if (job.Location != null)
                {
                    SelectedProvince = job.Location.City ?? "";
                    SelectedWard = job.Location.Ward ?? "";
                }
            }
            else
            {
                // Default settings for new job
                Job.Deadline = DateTime.Today.AddDays(30);
                Job.Quantity = 1;
                Job.WorkType = "Part-time";
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int userId)) return RedirectToPage("/Auth/Login");

            var recruiter = await _context.RecruiterProfiles.FirstOrDefaultAsync(r => r.UserId == userId);
            if (recruiter == null) return NotFound();

            if (string.IsNullOrEmpty(Job.Title) || string.IsNullOrEmpty(Job.Description) || string.IsNullOrEmpty(SelectedProvince) || string.IsNullOrEmpty(SelectedWard))
            {
                ErrorMessage = "Vui lòng điền đầy đủ các thông tin bắt buộc, bao gồm cả Khu vực (Tỉnh/Thành phố và Phường/Xã).";
                await PopulateDropdownsAsync();
                return Page();
            }

            if (Job.Deadline <= DateTime.Today)
            {
                ErrorMessage = "Hạn chót ứng tuyển phải sau ngày hôm nay.";
                await PopulateDropdownsAsync();
                return Page();
            }

            // Find or create location
            var location = await _context.Locations
                .FirstOrDefaultAsync(l => l.City == SelectedProvince && l.Ward == SelectedWard);
            if (location == null)
            {
                location = new Location { City = SelectedProvince, Ward = SelectedWard, District = "" };
                _context.Locations.Add(location);
                await _context.SaveChangesAsync();
            }

            if (id.HasValue)
            {
                // Edit mode
                var existingJob = await _context.JobPosts.FirstOrDefaultAsync(j => j.JobId == id.Value && j.RecruiterId == recruiter.RecruiterId);
                if (existingJob == null) return NotFound();

                existingJob.Title = Job.Title;
                existingJob.CategoryId = Job.CategoryId;
                existingJob.LocationId = location.LocationId;
                existingJob.Description = Job.Description;
                existingJob.Requirement = Job.Requirement;
                existingJob.Salary = Job.Salary;
                existingJob.WorkType = Job.WorkType;
                existingJob.WorkStartTime = Job.WorkStartTime;
                existingJob.WorkEndTime = Job.WorkEndTime;
                existingJob.AddressDetail = Job.AddressDetail;
                existingJob.Quantity = Job.Quantity;
                existingJob.Deadline = Job.Deadline;
                existingJob.Status = "Pending"; // Set to Pending for Admin review

                TempData["SuccessMessage"] = "Tin tuyển dụng đã được chỉnh sửa và đang chờ Admin duyệt.";
            }
            else
            {
                // Create mode
                Job.RecruiterId = recruiter.RecruiterId;
                Job.LocationId = location.LocationId;
                Job.PostDate = DateTime.Now;
                Job.Status = "Pending"; // Set to Pending for Admin review

                _context.JobPosts.Add(Job);
                TempData["SuccessMessage"] = "Đăng tin tuyển dụng thành công! Tin đang chờ Admin duyệt trước khi hiển thị.";
            }

            await _context.SaveChangesAsync();
            return RedirectToPage("/Recruiter/ManageJobs");
        }

        private async Task PopulateDropdownsAsync()
        {
            Categories = await _context.JobCategories
                .OrderBy(c => c.CategoryName)
                .Select(c => new SelectListItem
                {
                    Value = c.CategoryId.ToString(),
                    Text = c.CategoryName
                })
                .ToListAsync();
        }
    }
}
