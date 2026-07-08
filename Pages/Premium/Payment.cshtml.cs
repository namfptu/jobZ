using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using System;

namespace JobGenZZ.Pages.Premium
{
    public class PaymentModel : PageModel
    {
        public string PackageName { get; set; } = "";
        public string Price { get; set; } = "";
        public string OrderId { get; set; } = "";

        public void OnGet(string package = "Premium 3 tháng", string price = "199.000 VNĐ")
        {
            PackageName = package;
            Price = price;
            
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0";
            var random = new System.Random();
            var randomStr = random.Next(100, 999).ToString();
            
            OrderId = $"JOBZ{userIdStr}{randomStr}";
        }
    }
}
