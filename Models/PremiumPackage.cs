using System;

namespace JobGenZZ.Models
{
    public class PremiumPackage
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public decimal OriginalPrice { get; set; }
        public decimal SalePrice { get; set; }
        public int DurationMonths { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
