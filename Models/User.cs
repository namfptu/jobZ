using System;
using System.Collections.Generic;

namespace JobGenZZ.Models;

public partial class User
{
    public int UserId { get; set; }

    public string FullName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string? Phone { get; set; }

    public string? Avatar { get; set; }

    public string? Role { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int PremiumPackageId { get; set; } = 0;

    public DateTime? PremiumExpiryDate { get; set; }

    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    public virtual RecruiterProfile? RecruiterProfile { get; set; }

    public virtual ICollection<Report> ReportReportedUsers { get; set; } = new List<Report>();

    public virtual ICollection<Report> ReportReporters { get; set; } = new List<Report>();

    public virtual ICollection<Review> ReviewReviewers { get; set; } = new List<Review>();

    public virtual ICollection<Review> ReviewTargetUsers { get; set; } = new List<Review>();

    public virtual StudentProfile? StudentProfile { get; set; }
}
