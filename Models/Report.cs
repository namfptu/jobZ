using System;
using System.Collections.Generic;

namespace JobGenZZ.Models;

public partial class Report
{
    public int ReportId { get; set; }

    public int? ReporterId { get; set; }

    public int? ReportedUserId { get; set; }

    public string? Reason { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual User? ReportedUser { get; set; }

    public virtual User? Reporter { get; set; }
}
