using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using JobGenZZ.Models;

namespace JobGenZZ.Pages.Auth
{
    public class RegisterModel : PageModel
    {
        private readonly StudentJobZoneContext _context;

        public RegisterModel(StudentJobZoneContext context)
        {
            _context = context;
        }

        [BindProperty]
        public string FullName { get; set; } = string.Empty;

        [BindProperty]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        public string Password { get; set; } = string.Empty;

        [BindProperty]
        public string Phone { get; set; } = string.Empty;

        [BindProperty]
        public string Role { get; set; } = "Student"; // "Student" or "Recruiter"

        // Student fields
        [BindProperty]
        public string University { get; set; } = string.Empty;

        [BindProperty]
        public string Major { get; set; } = string.Empty;

        // Recruiter fields
        [BindProperty]
        public string CompanyName { get; set; } = string.Empty;

        [BindProperty]
        public string CompanyAddress { get; set; } = string.Empty;

        public string? ErrorMessage { get; set; }
        public string? SuccessMessage { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrEmpty(FullName) || string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Password))
            {
                ErrorMessage = "Họ tên, email và mật khẩu là bắt buộc.";
                return Page();
            }

            var exists = await _context.Users.AnyAsync(u => u.Email == Email);
            if (exists)
            {
                ErrorMessage = "Email này đã được đăng ký trên hệ thống.";
                return Page();
            }

            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var user = new User
                    {
                        FullName = FullName,
                        Email = Email,
                        PasswordHash = DbSeeder.HashPassword(Password),
                        Phone = Phone,
                        Role = Role,
                        Status = "Active",
                        CreatedAt = DateTime.Now
                    };

                    _context.Users.Add(user);
                    await _context.SaveChangesAsync();

                    if (Role == "Student")
                    {
                        var studentProfile = new StudentProfile
                        {
                            UserId = user.UserId,
                            University = University,
                            Major = Major
                        };
                        _context.StudentProfiles.Add(studentProfile);
                    }
                    else if (Role == "Recruiter")
                    {
                        var recruiterProfile = new RecruiterProfile
                        {
                            UserId = user.UserId,
                            CompanyName = CompanyName,
                            Address = CompanyAddress
                        };
                        _context.RecruiterProfiles.Add(recruiterProfile);
                    }

                    // Send welcome notification
                    var welcomeNotif = new Notification
                    {
                        UserId = user.UserId,
                        Title = "Đăng ký thành công",
                        Content = $"Chào mừng {user.FullName} gia nhập StudentJobZone!",
                        IsRead = false,
                        CreatedAt = DateTime.Now
                    };
                    _context.Notifications.Add(welcomeNotif);

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    SuccessMessage = "Đăng ký tài khoản thành công! Vui lòng tiến hành đăng nhập.";
                    return Page();
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    ErrorMessage = $"Có lỗi xảy ra: {ex.Message}";
                    return Page();
                }
            }
        }
    }
}
