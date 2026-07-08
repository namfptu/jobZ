using System;
using System.Collections.Generic;

namespace JobGenZZ.Models;

public partial class JobCategory
{
    public int CategoryId { get; set; }

    public string? CategoryName { get; set; }

    public virtual ICollection<JobPost> JobPosts { get; set; } = new List<JobPost>();
}
