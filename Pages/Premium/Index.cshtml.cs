using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace JobGenZZ.Pages.Premium
{
    public class IndexModel : PageModel
    {
        private readonly Models.StudentJobZoneContext _context;

        public IndexModel(Models.StudentJobZoneContext context)
        {
            _context = context;
        }

        public IList<Models.PremiumPackage> Packages { get; set; } = default!;

        public IActionResult OnGet()
        {
            if (User.IsInRole("Admin"))
            {
                TempData["ErrorMessage"] = "Quản trị viên không thể mua gói Premium.";
                return RedirectToPage("/Index");
            }
            
            Packages = _context.PremiumPackages.Where(p => p.IsActive).OrderBy(p => p.DurationMonths).ToList();
            return Page();
        }
    }
}
