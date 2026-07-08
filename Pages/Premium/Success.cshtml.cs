using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System;
using System.Security.Claims;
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

        public async Task<IActionResult> OnGetAsync(string order = "JOBZ1234", string package = "Premium 3 tháng")
        {
            OrderId = order;
            PackageName = package;
            
            var now = DateTime.Now;
            PaymentTime = now.ToString("dd/MM/yyyy HH:mm:ss");
            
            int packageId = 2; // Default Gói 2 (3 months)
            decimal amount = 199000;

            if (package.Contains("1"))
            {
                packageId = 1;
                amount = 98000;
            }
            else if (package.Contains("6"))
            {
                packageId = 3;
                amount = 599000;
            }
            
            // Lấy user đang đăng nhập
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdStr, out int userId))
            {
                // Tìm xem user đã có đơn hàng Pending nào chưa
                var existingPendingOrder = await _context.PremiumOrders
                    .FirstOrDefaultAsync(o => o.UserId == userId && o.Status == "Pending");

                if (existingPendingOrder != null)
                {
                    // Cập nhật lại thông tin thay vì tạo mới để chống spam
                    existingPendingOrder.OrderCode = order;
                    existingPendingOrder.PackageId = packageId;
                    existingPendingOrder.Amount = amount;
                    existingPendingOrder.CreatedAt = now;
                }
                else
                {
                    // Tạo đơn hàng Pending mới
                    var newOrder = new PremiumOrder
                    {
                        OrderCode = order,
                        UserId = userId,
                        PackageId = packageId,
                        Amount = amount,
                        Status = "Pending",
                        CreatedAt = now
                    };
                    
                    _context.PremiumOrders.Add(newOrder);
                }
                
                await _context.SaveChangesAsync();
            }

            return Page();
        }
    }
}
