using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace JobGenZZ.Pages.Premium
{
    public class ConfirmModel : PageModel
    {
        private readonly Models.StudentJobZoneContext _context;

        public ConfirmModel(Models.StudentJobZoneContext context)
        {
            _context = context;
        }

        public Models.PremiumPackage Package { get; set; } = default!;

        public IActionResult OnGet(int package = 2)
        {
            if (User.IsInRole("Admin"))
            {
                TempData["ErrorMessage"] = "Quản trị viên không thể mua gói Premium.";
                return RedirectToPage("/Index");
            }
            
            Package = _context.PremiumPackages.Find(package) ?? _context.PremiumPackages.Find(2);
            
            if (Package == null)
            {
                return RedirectToPage("/Premium/Index");
            }
            
            return Page();
        }
    }
}
