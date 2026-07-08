using System;
using System.Collections.Generic;

namespace JobGenZZ.Models;

public partial class Review
{
    public int ReviewId { get; set; }

    public int? JobId { get; set; }

    public int? ReviewerId { get; set; }

    public int? TargetUserId { get; set; }

    public int? Rating { get; set; }

    public string? Comment { get; set; }

    public string? ReviewType { get; set; }

    public DateTime? ReviewDate { get; set; }

    public virtual JobPost? Job { get; set; }

    public virtual User? Reviewer { get; set; }

    public virtual User? TargetUser { get; set; }
}
