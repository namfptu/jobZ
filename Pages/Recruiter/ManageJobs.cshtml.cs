using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using JobGenZZ.Models;

namespace JobGenZZ.Pages.Recruiter
{
    [Authorize(Roles = "Recruiter")]
    public class ManageJobsModel : PageModel
    {
        private readonly StudentJobZoneContext _context;

        public ManageJobsModel(StudentJobZoneContext context)
        {
            _context = context;
        }

        public List<JobPost> JobPosts { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int userId)) return RedirectToPage("/Auth/Login");

            var recruiter = await _context.RecruiterProfiles.FirstOrDefaultAsync(r => r.UserId == userId);
            if (recruiter == null)
            {
                return RedirectToPage("/Recruiter/Profile");
            }

            JobPosts = await _context.JobPosts
                .Include(j => j.Category)
                .Include(j => j.Location)
                .Include(j => j.Applications)
                .Where(j => j.RecruiterId == recruiter.RecruiterId)
                .OrderByDescending(j => j.PostDate)
                .ToListAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int userId)) return RedirectToPage("/Auth/Login");

            var recruiter = await _context.RecruiterProfiles.FirstOrDefaultAsync(r => r.UserId == userId);
            if (recruiter == null) return NotFound();

            var job = await _context.JobPosts
                .Include(j => j.Applications)
                .Include(j => j.SavedJobs)
                .Include(j => j.Reviews)
                .FirstOrDefaultAsync(j => j.JobId == id && j.RecruiterId == recruiter.RecruiterId);

            if (job != null)
            {
                // Cascade delete associated records
                _context.Applications.RemoveRange(job.Applications);
                _context.SavedJobs.RemoveRange(job.SavedJobs);
                _context.Reviews.RemoveRange(job.Reviews);

                _context.JobPosts.Remove(job);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Đã xóa tin tuyển dụng thành công.";
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostToggleStatusAsync(int id)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int userId)) return RedirectToPage("/Auth/Login");

            var recruiter = await _context.RecruiterProfiles.FirstOrDefaultAsync(r => r.UserId == userId);
            if (recruiter == null) return NotFound();

            var job = await _context.JobPosts.FirstOrDefaultAsync(j => j.JobId == id && j.RecruiterId == recruiter.RecruiterId);
            if (job != null)
            {
                if (job.Status == "Active")
                {
                    job.Status = "Hidden";
                    TempData["SuccessMessage"] = "Đã ẩn tin tuyển dụng.";
                }
                else if (job.Status == "Hidden")
                {
                    job.Status = "Active";
                    TempData["SuccessMessage"] = "Đã hiển thị lại tin tuyển dụng.";
                }
                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }
    }
}
