using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Threading.Tasks;
using System;
using System.IO;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using JobGenZZ.Models;

namespace JobGenZZ.Pages.Premium
{
    public class PaymentModel : PageModel
    {
        private readonly StudentJobZoneContext _context;
        private readonly IWebHostEnvironment _environment;

        public PaymentModel(StudentJobZoneContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public PremiumPackage Package { get; set; } = default!;
        public string OrderId { get; set; } = "";

        public IActionResult OnGet(int package = 2)
        {
            if (User.IsInRole("Admin"))
            {
                TempData["ErrorMessage"] = "Quản trị viên không thể mua gói Premium.";
                return RedirectToPage("/Index");
            }
            
            Package = _context.PremiumPackages.Find(package) ?? _context.PremiumPackages.Find(2);
            
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0";
            var random = new System.Random();
            var randomStr = random.Next(100, 999).ToString();
            
            OrderId = $"JOBZ{userIdStr}{randomStr}";
            
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(string order, int packageId, IFormFile billImage)
        {
            if (string.IsNullOrEmpty(order) || billImage == null || billImage.Length == 0)
            {
                return RedirectToPage("/Premium/Index");
            }

            var package = await _context.PremiumPackages.FindAsync(packageId);
            if (package == null) return RedirectToPage("/Premium/Index");
            
            var now = DateTime.Now;
            
            // Xử lý lưu ảnh
            string uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "bills");
            if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);
            
            string uniqueFileName = Guid.NewGuid().ToString() + "_" + billImage.FileName;
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);
            
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await billImage.CopyToAsync(fileStream);
            }
            
            string savedPath = "/uploads/bills/" + uniqueFileName;
            
            // Lấy user đang đăng nhập
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdStr, out int userId))
            {
                // Tìm xem user đã có đơn hàng Pending nào chưa
                var existingPendingOrder = await _context.PremiumOrders
                    .FirstOrDefaultAsync(o => o.UserId == userId && o.Status == "Pending");

                if (existingPendingOrder != null)
                {
                    existingPendingOrder.OrderCode = order;
                    existingPendingOrder.PackageId = packageId;
                    existingPendingOrder.Amount = package.SalePrice;
                    existingPendingOrder.CreatedAt = now;
                    existingPendingOrder.BillImagePath = savedPath;
                    _context.PremiumOrders.Update(existingPendingOrder);
                }
                else
                {
                    var newOrder = new PremiumOrder
                    {
                        OrderCode = order,
                        UserId = userId,
                        PackageId = packageId,
                        Amount = package.SalePrice,
                        Status = "Pending",
                        CreatedAt = now,
                        BillImagePath = savedPath
                    };
                    _context.PremiumOrders.Add(newOrder);
                }
                
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("/Premium/Success", new { order = order, packageId = packageId });
        }
    }
}
