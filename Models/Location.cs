using System;
using System.Collections.Generic;

namespace JobGenZZ.Models;

public partial class Location
{
    public int LocationId { get; set; }

    public string? City { get; set; }

    public string? District { get; set; }

    public string? Ward { get; set; }

    public virtual ICollection<JobPost> JobPosts { get; set; } = new List<JobPost>();
}
