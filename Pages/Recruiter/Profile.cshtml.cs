using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using JobGenZZ.Models;

namespace JobGenZZ.Pages.Recruiter
{
    [Authorize(Roles = "Recruiter")]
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
        public string? CompanyName { get; set; }

        [BindProperty]
        public string? CompanyDescription { get; set; }

        [BindProperty]
        public string? AddressDetail { get; set; }

        [BindProperty]
        public string? SelectedProvince { get; set; }

        [BindProperty]
        public string? SelectedWard { get; set; }

        [BindProperty]
        public string? FacebookLink { get; set; }

        [BindProperty]
        public string? ZaloPhone { get; set; }

        [BindProperty]
        public string? Website { get; set; }

        public string? AvatarPath { get; set; }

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
                .Include(u => u.RecruiterProfile)
                .FirstOrDefaultAsync(u => u.UserId == userId);

            if (user == null) return NotFound();

            FullName = user.FullName;
            Phone = user.Phone;
            AvatarPath = user.Avatar;

            if (user.PremiumPackageId > 0 && user.PremiumExpiryDate.HasValue && user.PremiumExpiryDate.Value > DateTime.Now)
            {
                var package = await _context.PremiumPackages.FindAsync(user.PremiumPackageId);
                PremiumPackageName = package?.Name;
                PremiumExpiryDate = user.PremiumExpiryDate;
            }

            if (user.RecruiterProfile != null)
            {
                CompanyName = user.RecruiterProfile.CompanyName;
                CompanyDescription = user.RecruiterProfile.CompanyDescription;
                FacebookLink = user.RecruiterProfile.FacebookLink;
                ZaloPhone = user.RecruiterProfile.ZaloPhone;
                Website = user.RecruiterProfile.Website;

                // Parse Address
                if (!string.IsNullOrEmpty(user.RecruiterProfile.Address))
                {
                    var parts = user.RecruiterProfile.Address.Split(" - ");
                    if (parts.Length == 3)
                    {
                        AddressDetail = parts[0];
                        SelectedWard = parts[1];
                        SelectedProvince = parts[2];
                    }
                    else
                    {
                        AddressDetail = user.RecruiterProfile.Address;
                    }
                }
            }

            return Page();
        }

        public async Task<IActionResult> OnPostUpdateAsync(IFormFile? logoFile)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int userId)) return RedirectToPage("/Auth/Login");

            var user = await _context.Users
                .Include(u => u.RecruiterProfile)
                .FirstOrDefaultAsync(u => u.UserId == userId);

            if (user == null) return NotFound();

            user.FullName = FullName;
            user.Phone = Phone;

            if (logoFile != null && logoFile.Length > 0)
            {
                var folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "logos");
                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
                var fileName = $"logo_{userId}{Path.GetExtension(logoFile.FileName)}";
                var filePath = Path.Combine(folder, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await logoFile.CopyToAsync(stream);
                }
                user.Avatar = $"/images/logos/{fileName}";
            }

            if (user.RecruiterProfile == null)
            {
                user.RecruiterProfile = new RecruiterProfile { UserId = userId };
                _context.RecruiterProfiles.Add(user.RecruiterProfile);
            }

            user.RecruiterProfile.CompanyName = CompanyName;
            user.RecruiterProfile.CompanyDescription = CompanyDescription;
            user.RecruiterProfile.FacebookLink = FacebookLink;
            user.RecruiterProfile.ZaloPhone = ZaloPhone;
            user.RecruiterProfile.Website = Website;

            // Construct Address
            if (!string.IsNullOrEmpty(SelectedProvince) && !string.IsNullOrEmpty(SelectedWard))
            {
                user.RecruiterProfile.Address = $"{AddressDetail} - {SelectedWard} - {SelectedProvince}";
            }
            else
            {
                user.RecruiterProfile.Address = AddressDetail;
            }

            await _context.SaveChangesAsync();
            SuccessMessage = "Thông tin công ty đã được cập nhật thành công!";

            AvatarPath = user.Avatar;

            return Page();
        }

        public async Task<IActionResult> OnPostChangePasswordAsync()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int userId)) return RedirectToPage("/Auth/Login");

            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
            if (user == null) return NotFound();

            AvatarPath = user.Avatar;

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
