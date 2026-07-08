using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using JobGenZZ.Models;

namespace JobGenZZ.Pages.Student
{
    [Authorize(Roles = "Student")]
    public class ReportRecruiterModel : PageModel
    {
        private readonly StudentJobZoneContext _context;

        public ReportRecruiterModel(StudentJobZoneContext context)
        {
            _context = context;
        }

        public JobPost Job { get; set; } = null!;

        [BindProperty]
        public string Reason { get; set; } = string.Empty;

        public string? SuccessMessage { get; set; }
        public string? ErrorMessage { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Job = await _context.JobPosts
                .Include(j => j.Recruiter)
                .FirstOrDefaultAsync(j => j.JobId == id);

            if (Job == null || Job.Recruiter == null) return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int userId)) return RedirectToPage("/Auth/Login");

            Job = await _context.JobPosts
                .Include(j => j.Recruiter)
                .FirstOrDefaultAsync(j => j.JobId == id);

            if (Job == null || Job.Recruiter == null) return NotFound();

            if (string.IsNullOrEmpty(Reason))
            {
                ErrorMessage = "Vui lòng nhập lý do báo cáo.";
                return Page();
            }

            var report = new Report
            {
                ReporterId = userId,
                ReportedUserId = Job.Recruiter.UserId,
                Reason = $"[Báo cáo tin: {Job.Title}] - " + Reason,
                Status = "Pending",
                CreatedAt = DateTime.Now
            };

            _context.Reports.Add(report);
            await _context.SaveChangesAsync();

            SuccessMessage = "Báo cáo của bạn đã được gửi tới Ban quản trị. Chúng tôi sẽ tiến hành xác minh và xử lý sớm nhất.";

            return Page();
        }
    }
}
