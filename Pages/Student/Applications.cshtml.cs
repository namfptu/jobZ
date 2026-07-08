using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using JobGenZZ.Models;

namespace JobGenZZ.Pages.Student
{
    [Authorize(Roles = "Student")]
    public class ApplicationsModel : PageModel
    {
        private readonly StudentJobZoneContext _context;

        public ApplicationsModel(StudentJobZoneContext context)
        {
            _context = context;
        }

        public List<Application> Applications { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int userId)) return RedirectToPage("/Auth/Login");

            var student = await _context.StudentProfiles.FirstOrDefaultAsync(s => s.UserId == userId);
            if (student == null) return NotFound();

            Applications = await _context.Applications
                .Include(a => a.Job)
                .ThenInclude(j => j!.Recruiter)
                .Where(a => a.StudentId == student.StudentId)
                .OrderByDescending(a => a.ApplyDate)
                .ToListAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostCancelAsync(int id)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int userId)) return RedirectToPage("/Auth/Login");

            var student = await _context.StudentProfiles.FirstOrDefaultAsync(s => s.UserId == userId);
            if (student == null) return NotFound();

            var application = await _context.Applications.FirstOrDefaultAsync(a => a.ApplicationId == id && a.StudentId == student.StudentId);
            if (application != null && application.Status == "Pending")
            {
                _context.Applications.Remove(application);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Hủy đơn ứng tuyển thành công.";
            }
            else
            {
                TempData["ErrorMessage"] = "Không thể hủy đơn ứng tuyển ở trạng thái này.";
            }

            return RedirectToPage();
        }
    }
}
