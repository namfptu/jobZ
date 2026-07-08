using System;
using System.Collections.Generic;

namespace JobGenZZ.Models;

public partial class Application
{
    public int ApplicationId { get; set; }

    public int? JobId { get; set; }

    public int? StudentId { get; set; }

    public string? Cvfile { get; set; }

    public string? PortfolioFile { get; set; }

    public string? Message { get; set; }

    public DateTime? ApplyDate { get; set; }

    public string? Status { get; set; }

    public virtual JobPost? Job { get; set; }

    public virtual StudentProfile? Student { get; set; }
}
