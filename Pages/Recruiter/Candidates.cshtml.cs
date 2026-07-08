using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using JobGenZZ.Models;

namespace JobGenZZ.Pages.Recruiter
{
    [Authorize(Roles = "Recruiter")]
    public class CandidatesModel : PageModel
    {
        private readonly StudentJobZoneContext _context;

        public CandidatesModel(StudentJobZoneContext context)
        {
            _context = context;
        }

        public List<Application> Applications { get; set; } = new();
        public List<JobPost> RecruiterJobs { get; set; } = new();
        public int? CurrentJobId { get; set; }

        public async Task<IActionResult> OnGetAsync(int? jobId)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int userId)) return RedirectToPage("/Auth/Login");

            var recruiter = await _context.RecruiterProfiles.FirstOrDefaultAsync(r => r.UserId == userId);
            if (recruiter == null) return NotFound();

            RecruiterJobs = await _context.JobPosts
                .Where(j => j.RecruiterId == recruiter.RecruiterId)
                .ToListAsync();

            CurrentJobId = jobId;

            var query = _context.Applications
                .Include(a => a.Job)
                .Include(a => a.Student)
                .ThenInclude(s => s!.User)
                .Where(a => a.Job!.RecruiterId == recruiter.RecruiterId)
                .AsQueryable();

            if (jobId.HasValue)
            {
                query = query.Where(a => a.JobId == jobId.Value);
            }

            Applications = await query
                .OrderByDescending(a => a.Student.User.PremiumPackageId)
                .ThenByDescending(a => a.ApplyDate)
                .ToListAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostAcceptAsync(int id, int? jobId)
        {
            var app = await _context.Applications
                .Include(a => a.Job)
                .Include(a => a.Student)
                .FirstOrDefaultAsync(a => a.ApplicationId == id);

            if (app != null)
            {
                app.Status = "Accepted";

                // Notify Student
                if (app.Student != null && app.Student.UserId.HasValue)
                {
                    var notif = new Notification
                    {
                        UserId = app.Student.UserId.Value,
                        Title = "Đơn ứng tuyển được chấp nhận",
                        Content = $"Chúc mừng! Đơn ứng tuyển của bạn cho công việc '{app.Job?.Title}' đã được chấp nhận. Hãy liên hệ nhà tuyển dụng.",
                        IsRead = false,
                        CreatedAt = DateTime.Now
                    };
                    _context.Notifications.Add(notif);
                }

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Đã chấp nhận ứng viên!";
            }

            return RedirectToPage(new { jobId });
        }

        public async Task<IActionResult> OnPostRejectAsync(int id, int? jobId)
        {
            var app = await _context.Applications
                .Include(a => a.Job)
                .Include(a => a.Student)
                .FirstOrDefaultAsync(a => a.ApplicationId == id);

            if (app != null)
            {
                app.Status = "Rejected";

                // Notify Student
                if (app.Student != null && app.Student.UserId.HasValue)
                {
                    var notif = new Notification
                    {
                        UserId = app.Student.UserId.Value,
                        Title = "Đơn ứng tuyển bị từ chối",
                        Content = $"Rất tiếc! Đơn ứng tuyển của bạn cho công việc '{app.Job?.Title}' đã bị từ chối.",
                        IsRead = false,
                        CreatedAt = DateTime.Now
                    };
                    _context.Notifications.Add(notif);
                }

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Đã từ chối ứng viên.";
            }

            return RedirectToPage(new { jobId });
        }

        public async Task<IActionResult> OnPostCompleteAsync(int id, int? jobId)
        {
            var app = await _context.Applications
                .Include(a => a.Job)
                .Include(a => a.Student)
                .FirstOrDefaultAsync(a => a.ApplicationId == id);

            if (app != null)
            {
                app.Status = "Completed";

                // Notify Student
                if (app.Student != null && app.Student.UserId.HasValue)
                {
                    var notif = new Notification
                    {
                        UserId = app.Student.UserId.Value,
                        Title = "Công việc đã hoàn thành",
                        Content = $"Nhà tuyển dụng đã đánh dấu hoàn thành công việc '{app.Job?.Title}'. Cảm ơn đóng góp của bạn!",
                        IsRead = false,
                        CreatedAt = DateTime.Now
                    };
                    _context.Notifications.Add(notif);
                }

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Đã đánh dấu hoàn thành công việc!";
            }

            return RedirectToPage(new { jobId });
        }

        public async Task<IActionResult> OnPostReviewAsync(int id, int rating, string comment, int? jobId)
        {
            var app = await _context.Applications
                .Include(a => a.Job)
                .Include(a => a.Student)
                .FirstOrDefaultAsync(a => a.ApplicationId == id);

            if (app == null || app.Student == null || !app.Student.UserId.HasValue) return NotFound();

            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int userId)) return RedirectToPage("/Auth/Login");

            var review = new Review
            {
                JobId = app.JobId,
                ReviewerId = userId,
                TargetUserId = app.Student.UserId,
                Rating = rating,
                Comment = comment,
                ReviewType = "ToStudent",
                ReviewDate = DateTime.Now
            };

            _context.Reviews.Add(review);

            // Notify Student
            var notif = new Notification
            {
                UserId = app.Student.UserId.Value,
                Title = "Đánh giá mới từ nhà tuyển dụng",
                Content = $"Bạn nhận được đánh giá mới ({rating} sao) cho công việc '{app.Job?.Title}'.",
                IsRead = false,
                CreatedAt = DateTime.Now
            };
            _context.Notifications.Add(notif);

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Đã gửi đánh giá cho sinh viên thành công!";

            return RedirectToPage(new { jobId });
        }
    }
}
