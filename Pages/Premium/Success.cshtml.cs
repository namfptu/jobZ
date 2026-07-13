using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using JobGenZZ.Models;

namespace JobGenZZ.Pages.Premium
{
    public class SuccessModel : PageModel
    {
        private readonly StudentJobZoneContext _context;
        
        public SuccessModel(StudentJobZoneContext context)
        {
            _context = context;
        }

        public string OrderId { get; set; } = "";
        public string PackageName { get; set; } = "";
        public string PaymentTime { get; set; } = "";

        public async Task<IActionResult> OnGetAsync(string order, int packageId)
        {
            if (string.IsNullOrEmpty(order))
            {
                return RedirectToPage("/Premium/Index");
            }
            
            OrderId = order;
            
            var package = await _context.PremiumPackages.FindAsync(packageId);
            PackageName = package != null ? package.Name : "Premium Package";
            
            var now = DateTime.Now;
            PaymentTime = now.ToString("dd/MM/yyyy HH:mm:ss");

            return Page();
        }
    }
}
