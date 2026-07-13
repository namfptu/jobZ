using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace JobGenZZ.Pages.Premium
{
    public class ConfirmModel : PageModel
    {
        public string PackageName { get; set; } = "";
        public string Price { get; set; } = "";

        public IActionResult OnGet(int package = 3)
        {
            if (User.IsInRole("Admin"))
            {
                TempData["ErrorMessage"] = "Quản trị viên không thể mua gói Premium.";
                return RedirectToPage("/Index");
            }
            
            if (package == 1)
            {
                PackageName = "Premium 1 tháng";
                Price = "98.000 VNĐ";
            }
            else if (package == 6)
            {
                PackageName = "Premium 6 tháng";
                Price = "599.000 VNĐ";
            }
            else
            {
                PackageName = "Premium 3 tháng";
                Price = "199.000 VNĐ";
            }
            
            return Page();
        }
    }
}
