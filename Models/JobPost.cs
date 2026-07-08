using System;
using System.Collections.Generic;

namespace JobGenZZ.Models;

public partial class JobPost
{
    public int JobId { get; set; }

    public int? RecruiterId { get; set; }

    public int? CategoryId { get; set; }

    public int? LocationId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public string? Requirement { get; set; }

    public decimal? Salary { get; set; }

    public string? WorkType { get; set; }

    public DateTime? WorkStartTime { get; set; }

    public DateTime? WorkEndTime { get; set; }

    public string? AddressDetail { get; set; }

    public int? Quantity { get; set; }

    public DateTime? PostDate { get; set; }

    public DateTime? Deadline { get; set; }

    public string? Status { get; set; }

    public bool IsPremiumJob { get; set; } = false;

    public virtual ICollection<Application> Applications { get; set; } = new List<Application>();

    public virtual JobCategory? Category { get; set; }

    public virtual Location? Location { get; set; }

    public virtual RecruiterProfile? Recruiter { get; set; }

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    public virtual ICollection<SavedJob> SavedJobs { get; set; } = new List<SavedJob>();
}
