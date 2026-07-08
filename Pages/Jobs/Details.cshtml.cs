using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using JobGenZZ.Models;

namespace JobGenZZ.Pages.Jobs
{
    public class DetailsModel : PageModel
    {
        private readonly StudentJobZoneContext _context;

        public DetailsModel(StudentJobZoneContext context)
        {
            _context = context;
        }

        public JobPost Job { get; set; } = null!;
        public bool IsSaved { get; set; }
        public Application? AppliedInfo { get; set; }
        public string? StudentCvPath { get; set; }
        public string? StudentPortfolioPath { get; set; }
        public string? SuccessMessage { get; set; }
        public string? ErrorMessage { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Job = await _context.JobPosts
                .Include(j => j.Category)
                .Include(j => j.Location)
                .Include(j => j.Recruiter)
                .ThenInclude(r => r.User)
                .Include(j => j.Reviews)
                .ThenInclude(r => r.Reviewer)
                .FirstOrDefaultAsync(j => j.JobId == id);

            if (Job == null)
            {
                return NotFound();
            }

            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            bool isPremiumUser = false;
            if (int.TryParse(userIdStr, out int userId))
            {
                var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
                isPremiumUser = user != null && user.PremiumPackageId > 0 && (!user.PremiumExpiryDate.HasValue || user.PremiumExpiryDate.Value > DateTime.Now);

                var student = await _context.StudentProfiles.FirstOrDefaultAsync(s => s.UserId == userId);
                if (student != null)
                {
                    StudentCvPath = student.Cvfile;
                    StudentPortfolioPath = student.PortfolioFile;
                    IsSaved = await _context.SavedJobs.AnyAsync(s => s.StudentId == student.StudentId && s.JobId == id);
                    AppliedInfo = await _context.Applications.FirstOrDefaultAsync(a => a.JobId == id && a.StudentId == student.StudentId);
                }
            }

            if (Job.IsPremiumJob && !isPremiumUser)
            {
                TempData["ErrorMessage"] = "Đây là công việc dành riêng cho thành viên Premium. Vui lòng nâng cấp tài khoản để xem chi tiết và ứng tuyển.";
                return RedirectToPage("/Premium/Index");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostSaveAsync(int id)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
            {
                return RedirectToPage("/Auth/Login");
            }

            var student = await _context.StudentProfiles.FirstOrDefaultAsync(s => s.UserId == userId);
            if (student == null)
            {
                TempData["ErrorMessage"] = "Chỉ có tài khoản Sinh viên mới thực hiện được chức năng này.";
                return RedirectToPage(new { id });
            }

            var alreadySaved = await _context.SavedJobs.AnyAsync(s => s.StudentId == student.StudentId && s.JobId == id);
            if (!alreadySaved)
            {
                var savedJob = new SavedJob
                {
                    StudentId = student.StudentId,
                    JobId = id,
                    SavedDate = DateTime.Now
                };
                _context.SavedJobs.Add(savedJob);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Đã lưu công việc thành công!";
            }

            return RedirectToPage(new { id });
        }

        public async Task<IActionResult> OnPostUnsaveAsync(int id)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
            {
                return RedirectToPage("/Auth/Login");
            }

            var student = await _context.StudentProfiles.FirstOrDefaultAsync(s => s.UserId == userId);
            if (student == null)
            {
                return RedirectToPage(new { id });
            }

            var savedJob = await _context.SavedJobs.FirstOrDefaultAsync(s => s.StudentId == student.StudentId && s.JobId == id);
            if (savedJob != null)
            {
                _context.SavedJobs.Remove(savedJob);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Đã bỏ lưu công việc!";
            }

            return RedirectToPage(new { id });
        }

        public async Task<IActionResult> OnPostApplyAsync(int id, string message, IFormFile? cvFile, IFormFile? portfolioFile)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
            {
                return RedirectToPage("/Auth/Login");
            }

            var student = await _context.StudentProfiles.FirstOrDefaultAsync(s => s.UserId == userId);
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);

            if (student == null)
            {
                TempData["ErrorMessage"] = "Chỉ có tài khoản Sinh viên mới thực hiện được chức năng này.";
                return RedirectToPage(new { id });
            }

            var alreadyApplied = await _context.Applications.AnyAsync(a => a.JobId == id && a.StudentId == student.StudentId);
            if (alreadyApplied)
            {
                TempData["ErrorMessage"] = "Bạn đã ứng tuyển vào công việc này rồi.";
                return RedirectToPage(new { id });
            }

            bool isPremiumUser = user != null && user.PremiumPackageId > 0 && (!user.PremiumExpiryDate.HasValue || user.PremiumExpiryDate.Value > DateTime.Now);
            
            // Check limits for free user (Max 3 applications per month)
            if (!isPremiumUser)
            {
                var startOfMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                var appsThisMonth = await _context.Applications.CountAsync(a => a.StudentId == student.StudentId && a.ApplyDate >= startOfMonth);
                if (appsThisMonth >= 3)
                {
                    TempData["ErrorMessage"] = "Bạn đã dùng hết 3 lượt ứng tuyển miễn phí trong tháng này. Vui lòng nâng cấp Premium để ứng tuyển không giới hạn.";
                    return RedirectToPage("/Premium/Index");
                }
            }

            string cvPath = student.Cvfile ?? string.Empty;

            // Handle custom CV file upload if provided
            if (cvFile != null && cvFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "cvs");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }
                var fileName = $"cv_{student.StudentId}_{Guid.NewGuid()}{Path.GetExtension(cvFile.FileName)}";
                var filePath = Path.Combine(uploadsFolder, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await cvFile.CopyToAsync(stream);
                }
                cvPath = $"/cvs/{fileName}";
            }

            if (string.IsNullOrEmpty(cvPath))
            {
                TempData["ErrorMessage"] = "Vui lòng đính kèm hoặc upload CV trong hồ sơ để ứng tuyển.";
                return RedirectToPage(new { id });
            }

            // Handle custom Portfolio file upload if provided
            string portfolioPath = student.PortfolioFile ?? string.Empty;
            if (portfolioFile != null && portfolioFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "portfolios");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }
                var fileName = $"portfolio_{student.StudentId}_{Guid.NewGuid()}{Path.GetExtension(portfolioFile.FileName)}";
                var filePath = Path.Combine(uploadsFolder, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await portfolioFile.CopyToAsync(stream);
                }
                portfolioPath = $"/portfolios/{fileName}";
            }

            var application = new Application
            {
                JobId = id,
                StudentId = student.StudentId,
                Cvfile = cvPath,
                PortfolioFile = portfolioPath,
                Message = message,
                ApplyDate = DateTime.Now,
                Status = "Pending"
            };

            _context.Applications.Add(application);

            // Notify Recruiter
            var job = await _context.JobPosts.Include(j => j.Recruiter).FirstOrDefaultAsync(j => j.JobId == id);
            if (job != null && job.Recruiter != null && job.Recruiter.UserId.HasValue)
            {
                var notif = new Notification
                {
                    UserId = job.Recruiter.UserId.Value,
                    Title = "Ứng tuyển mới",
                    Content = $"Sinh viên {User.FindFirst(ClaimTypes.Name)?.Value} đã ứng tuyển vào công việc '{job.Title}'.",
                    IsRead = false,
                    CreatedAt = DateTime.Now
                };
                _context.Notifications.Add(notif);
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Ứng tuyển thành công! Nhà tuyển dụng sẽ xem xét hồ sơ của bạn.";

            return RedirectToPage(new { id });
        }
    }
}
