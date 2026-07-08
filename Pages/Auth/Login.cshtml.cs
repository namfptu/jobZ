using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using JobGenZZ.Models;

namespace JobGenZZ.Pages.Auth
{
    public class LoginModel : PageModel
    {
        private readonly StudentJobZoneContext _context;

        public LoginModel(StudentJobZoneContext context)
        {
            _context = context;
        }

        [BindProperty]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        public string Password { get; set; } = string.Empty;

        public string? ErrorMessage { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Password))
            {
                ErrorMessage = "Vui lòng nhập đầy đủ thông tin.";
                return Page();
            }

            var hash = DbSeeder.HashPassword(Password);
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == Email && u.PasswordHash == hash);

            if (user == null)
            {
                ErrorMessage = "Email hoặc mật khẩu không chính xác.";
                return Page();
            }

            if (user.Status == "Blocked")
            {
                ErrorMessage = "Tài khoản của bạn đã bị khóa. Vui lòng liên hệ Admin.";
                return Page();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role ?? "Student")
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
            };

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity), authProperties);

            if (user.Role == "Admin")
            {
                return RedirectToPage("/Admin/Dashboard");
            }
            else if (user.Role == "Recruiter")
            {
                return RedirectToPage("/Recruiter/ManageJobs");
            }

            return RedirectToPage("/Index");
        }
    }
}
