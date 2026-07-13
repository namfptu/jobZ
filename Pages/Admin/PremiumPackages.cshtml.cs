using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using JobGenZZ.Models;

namespace JobGenZZ.Pages.Admin
{
    public class PremiumPackagesModel : PageModel
    {
        private readonly StudentJobZoneContext _context;

        public PremiumPackagesModel(StudentJobZoneContext context)
        {
            _context = context;
        }

        public IList<PremiumPackage> Packages { get; set; } = default!;

        public async Task OnGetAsync()
        {
            Packages = await _context.PremiumPackages.ToListAsync();
        }

        public async Task<IActionResult> OnPostUpdateAsync(int id, decimal salePrice, decimal originalPrice)
        {
            var package = await _context.PremiumPackages.FindAsync(id);
            if (package != null)
            {
                package.SalePrice = salePrice;
                package.OriginalPrice = originalPrice;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Đã cập nhật giá cho gói {package.Name} thành công!";
            }
            return RedirectToPage();
        }
    }
}
