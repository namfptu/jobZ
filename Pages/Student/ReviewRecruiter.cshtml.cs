using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using JobGenZZ.Models;

namespace JobGenZZ.Pages.Student
{
    [Authorize(Roles = "Student")]
    public class ReviewRecruiterModel : PageModel
    {
        private readonly StudentJobZoneContext _context;

        public ReviewRecruiterModel(StudentJobZoneContext context)
        {
            _context = context;
        }

        public JobPost Job { get; set; } = null!;

        [BindProperty]
        public int Rating { get; set; } = 5;

        [BindProperty]
        public string Comment { get; set; } = string.Empty;

        public string? ErrorMessage { get; set; }
        public string? SuccessMessage { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int userId)) return RedirectToPage("/Auth/Login");

            var student = await _context.StudentProfiles.FirstOrDefaultAsync(s => s.UserId == userId);
            if (student == null) return NotFound();

            Job = await _context.JobPosts
                .Include(j => j.Recruiter)
                .FirstOrDefaultAsync(j => j.JobId == id);

            if (Job == null) return NotFound();

            // Verify if student applied and status is Completed or Accepted
            var app = await _context.Applications.FirstOrDefaultAsync(a => a.JobId == id && a.StudentId == student.StudentId);
            if (app == null)
            {
                ErrorMessage = "Bạn chỉ có thể đánh giá sau khi đã ứng tuyển thành công vào công việc này.";
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int userId)) return RedirectToPage("/Auth/Login");

            var student = await _context.StudentProfiles.FirstOrDefaultAsync(s => s.UserId == userId);
            if (student == null) return NotFound();

            Job = await _context.JobPosts
                .Include(j => j.Recruiter)
                .FirstOrDefaultAsync(j => j.JobId == id);

            if (Job == null || Job.Recruiter == null) return NotFound();

            if (Rating < 1 || Rating > 5)
            {
                ErrorMessage = "Đánh giá phải từ 1 đến 5 sao.";
                return Page();
            }

            if (string.IsNullOrEmpty(Comment))
            {
                ErrorMessage = "Vui lòng nhập nhận xét của bạn.";
                return Page();
            }

            var review = new Review
            {
                JobId = id,
                ReviewerId = userId,
                TargetUserId = Job.Recruiter.UserId,
                Rating = Rating,
                Comment = Comment,
                ReviewType = "ToRecruiter",
                ReviewDate = DateTime.Now
            };

            _context.Reviews.Add(review);

            // Notify Recruiter
            if (Job.Recruiter.UserId.HasValue)
            {
                var notif = new Notification
                {
                    UserId = Job.Recruiter.UserId.Value,
                    Title = "Đánh giá mới từ sinh viên",
                    Content = $"Sinh viên {User.FindFirst(ClaimTypes.Name)?.Value} đã đánh giá {Rating} sao cho bạn trong công việc '{Job.Title}'.",
                    IsRead = false,
                    CreatedAt = DateTime.Now
                };
                _context.Notifications.Add(notif);
            }

            await _context.SaveChangesAsync();
            SuccessMessage = "Gửi đánh giá thành công! Cảm ơn ý kiến của bạn.";

            return Page();
        }
    }
}
