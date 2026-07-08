using System;
using System.Collections.Generic;

namespace JobGenZZ.Models;

public partial class RecruiterProfile
{
    public int RecruiterId { get; set; }

    public int? UserId { get; set; }

    public string? CompanyName { get; set; }

    public string? CompanyDescription { get; set; }

    public string? Address { get; set; }

    public string? FacebookLink { get; set; }

    public string? ZaloPhone { get; set; }

    public string? Website { get; set; }

    public virtual ICollection<JobPost> JobPosts { get; set; } = new List<JobPost>();

    public virtual User? User { get; set; }
}
