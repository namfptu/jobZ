using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using JobGenZZ.Models;

namespace JobGenZZ.Pages.Student
{
    [Authorize(Roles = "Student")]
    public class SavedJobsModel : PageModel
    {
        private readonly StudentJobZoneContext _context;

        public SavedJobsModel(StudentJobZoneContext context)
        {
            _context = context;
        }

        public List<SavedJob> SavedJobs { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int userId)) return RedirectToPage("/Auth/Login");

            var student = await _context.StudentProfiles.FirstOrDefaultAsync(s => s.UserId == userId);
            if (student == null) return NotFound();

            SavedJobs = await _context.SavedJobs
                .Include(s => s.Job)
                .ThenInclude(j => j!.Category)
                .Include(s => s.Job)
                .ThenInclude(j => j!.Location)
                .Include(s => s.Job)
                .ThenInclude(j => j!.Recruiter)
                .Where(s => s.StudentId == student.StudentId && s.Job!.Status == "Active")
                .OrderByDescending(s => s.SavedDate)
                .ToListAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostRemoveAsync(int id)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int userId)) return RedirectToPage("/Auth/Login");

            var student = await _context.StudentProfiles.FirstOrDefaultAsync(s => s.UserId == userId);
            if (student == null) return NotFound();

            var saved = await _context.SavedJobs.FirstOrDefaultAsync(s => s.StudentId == student.StudentId && s.JobId == id);
            if (saved != null)
            {
                _context.SavedJobs.Remove(saved);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }
    }
}
