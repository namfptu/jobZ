using System;
using System.Collections.Generic;

namespace JobGenZZ.Models;

public partial class StudentProfile
{
    public int StudentId { get; set; }

    public int? UserId { get; set; }

    public string? University { get; set; }

    public string? Major { get; set; }

    public string? Skills { get; set; }

    public string? Experience { get; set; }

    public string? Cvfile { get; set; }

    public string? PortfolioFile { get; set; }

    public int ProfileViews { get; set; } = 0;

    public virtual ICollection<Application> Applications { get; set; } = new List<Application>();

    public virtual ICollection<SavedJob> SavedJobs { get; set; } = new List<SavedJob>();

    public virtual User? User { get; set; }
}
