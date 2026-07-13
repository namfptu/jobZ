using System;

namespace JobGenZZ.Models
{
    public class PremiumOrder
    {
        public int Id { get; set; }
        public string OrderCode { get; set; } = null!;
        public int UserId { get; set; }
        public int PackageId { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? ApprovedAt { get; set; }
        public string? BillImagePath { get; set; }

        public virtual User? User { get; set; }
    }
}
