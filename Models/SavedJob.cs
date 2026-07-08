using System;
using System.Collections.Generic;

namespace JobGenZZ.Models;

public partial class SavedJob
{
    public int SavedId { get; set; }

    public int? StudentId { get; set; }

    public int? JobId { get; set; }

    public DateTime? SavedDate { get; set; }

    public virtual JobPost? Job { get; set; }

    public virtual StudentProfile? Student { get; set; }
}
