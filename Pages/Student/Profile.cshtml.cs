using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using JobGenZZ.Models;

namespace JobGenZZ.Pages.Student
{
    [Authorize(Roles = "Student")]
    public class ProfileModel : PageModel
    {
        private readonly StudentJobZoneContext _context;

        public ProfileModel(StudentJobZoneContext context)
        {
            _context = context;
        }

        [BindProperty]
        public string FullName { get; set; } = string.Empty;

        [BindProperty]
        public string? Phone { get; set; }

        [BindProperty]
        public string? University { get; set; }

        [BindProperty]
        public string? Major { get; set; }

        [BindProperty]
        public string? Skills { get; set; }

        [BindProperty]
        public string? Experience { get; set; }

        public string? AvatarPath { get; set; }
        public string? CvPath { get; set; }
        public string? PortfolioPath { get; set; }

        public int PremiumPackageId { get; set; } = 0;
        public int ProfileViews { get; set; } = 0;

        [BindProperty]
        public string? CurrentPassword { get; set; }

        [BindProperty]
        public string? NewPassword { get; set; }

        public string? SuccessMessage { get; set; }
        public string? ErrorMessage { get; set; }

        public string? PremiumPackageName { get; set; }
        public DateTime? PremiumExpiryDate { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int userId)) return RedirectToPage("/Auth/Login");

            var user = await _context.Users
                .Include(u => u.StudentProfile)
                .FirstOrDefaultAsync(u => u.UserId == userId);

            if (user == null) return NotFound();

            PremiumPackageId = user.PremiumPackageId;
            ProfileViews = user.StudentProfile?.ProfileViews ?? 0;

            if (user.PremiumPackageId > 0 && user.PremiumExpiryDate.HasValue && user.PremiumExpiryDate.Value > DateTime.Now)
            {
                var package = await _context.PremiumPackages.FindAsync(user.PremiumPackageId);
                PremiumPackageName = package?.Name;
                PremiumExpiryDate = user.PremiumExpiryDate;
            }

            FullName = user.FullName;
            Phone = user.Phone;
            AvatarPath = user.Avatar;

            if (user.StudentProfile != null)
            {
                University = user.StudentProfile.University;
                Major = user.StudentProfile.Major;
                Skills = user.StudentProfile.Skills;
                Experience = user.StudentProfile.Experience;
                CvPath = user.StudentProfile.Cvfile;
                PortfolioPath = user.StudentProfile.PortfolioFile;
            }

            return Page();
        }

        public async Task<IActionResult> OnPostUpdateAsync(IFormFile? avatarFile, IFormFile? cvFile, IFormFile? portfolioFile)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int userId)) return RedirectToPage("/Auth/Login");

            var user = await _context.Users
                .Include(u => u.StudentProfile)
                .FirstOrDefaultAsync(u => u.UserId == userId);

            if (user == null) return NotFound();

            user.FullName = FullName;
            user.Phone = Phone;

            if (avatarFile != null && avatarFile.Length > 0)
            {
                var folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "avatars");
                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
                var fileName = $"avatar_{userId}{Path.GetExtension(avatarFile.FileName)}";
                var filePath = Path.Combine(folder, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await avatarFile.CopyToAsync(stream);
                }
                user.Avatar = $"/images/avatars/{fileName}";
            }

            if (user.StudentProfile == null)
            {
                user.StudentProfile = new StudentProfile { UserId = userId };
                _context.StudentProfiles.Add(user.StudentProfile);
            }

            user.StudentProfile.University = University;
            user.StudentProfile.Major = Major;
            user.StudentProfile.Skills = Skills;
            user.StudentProfile.Experience = Experience;

            if (cvFile != null && cvFile.Length > 0)
            {
                var folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "cvs");
                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
                var fileName = $"cv_{user.StudentProfile.StudentId}{Path.GetExtension(cvFile.FileName)}";
                var filePath = Path.Combine(folder, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await cvFile.CopyToAsync(stream);
                }
                user.StudentProfile.Cvfile = $"/cvs/{fileName}";
            }

            if (portfolioFile != null && portfolioFile.Length > 0)
            {
                var folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "portfolios");
                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
                var fileName = $"portfolio_{user.StudentProfile.StudentId}{Path.GetExtension(portfolioFile.FileName)}";
                var filePath = Path.Combine(folder, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await portfolioFile.CopyToAsync(stream);
                }
                user.StudentProfile.PortfolioFile = $"/portfolios/{fileName}";
            }

            await _context.SaveChangesAsync();
            SuccessMessage = "Cập nhật thông tin hồ sơ thành công!";

            AvatarPath = user.Avatar;
            CvPath = user.StudentProfile.Cvfile;
            PortfolioPath = user.StudentProfile.PortfolioFile;

            return Page();
        }

        public async Task<IActionResult> OnPostChangePasswordAsync()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int userId)) return RedirectToPage("/Auth/Login");

            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
            if (user == null) return NotFound();

            AvatarPath = user.Avatar;
            var profile = await _context.StudentProfiles.FirstOrDefaultAsync(p => p.UserId == userId);
            CvPath = profile?.Cvfile;
            PortfolioPath = profile?.PortfolioFile;

            if (string.IsNullOrEmpty(CurrentPassword) || string.IsNullOrEmpty(NewPassword))
            {
                ErrorMessage = "Vui lòng nhập mật khẩu hiện tại và mật khẩu mới.";
                return Page();
            }

            var currentHash = DbSeeder.HashPassword(CurrentPassword);
            if (user.PasswordHash != currentHash)
            {
                ErrorMessage = "Mật khẩu hiện tại không chính xác.";
                return Page();
            }

            user.PasswordHash = DbSeeder.HashPassword(NewPassword);
            await _context.SaveChangesAsync();
            SuccessMessage = "Đổi mật khẩu thành công!";

            return Page();
        }
    }
}
