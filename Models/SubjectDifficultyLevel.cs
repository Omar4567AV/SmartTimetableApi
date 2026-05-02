using System;
using System.Collections.Generic;

namespace SmartTimetableApi.Models;

public partial class SubjectDifficultyLevel
{
    public int DifficultyId { get; set; }

    public string DifficultyName { get; set; } = null!;

    public int Weight { get; set; }

    public virtual ICollection<Subject> Subjects { get; set; } = new List<Subject>();
}
