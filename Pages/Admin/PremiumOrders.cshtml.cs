using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using JobGenZZ.Models;

namespace JobGenZZ.Pages.Admin
{
    [Authorize(Roles = "Admin")]
    public class PremiumOrdersModel : PageModel
    {
        private readonly StudentJobZoneContext _context;

        public PremiumOrdersModel(StudentJobZoneContext context)
        {
            _context = context;
        }

        public List<PremiumOrder> Orders { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            Orders = await _context.PremiumOrders
                .Include(o => o.User)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostApproveAsync(int id)
        {
            var order = await _context.PremiumOrders.Include(o => o.User).FirstOrDefaultAsync(o => o.Id == id);
            if (order != null && order.Status == "Pending")
            {
                order.Status = "Approved";
                order.ApprovedAt = DateTime.Now;

                if (order.User != null)
                {
                    order.User.PremiumPackageId = order.PackageId;
                    
                    int monthsToAdd = order.PackageId == 1 ? 1 : (order.PackageId == 3 ? 6 : 3);
                    
                    if (order.User.PremiumExpiryDate.HasValue && order.User.PremiumExpiryDate.Value > DateTime.Now)
                    {
                        order.User.PremiumExpiryDate = order.User.PremiumExpiryDate.Value.AddMonths(monthsToAdd);
                    }
                    else
                    {
                        order.User.PremiumExpiryDate = DateTime.Now.AddMonths(monthsToAdd);
                    }
                }

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Đã duyệt thành công đơn hàng {order.OrderCode}";
            }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostRejectAsync(int id)
        {
            var order = await _context.PremiumOrders.FirstOrDefaultAsync(o => o.Id == id);
            if (order != null && order.Status == "Pending")
            {
                order.Status = "Rejected";
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Đã từ chối đơn hàng {order.OrderCode}";
            }
            return RedirectToPage();
        }
    }
}
