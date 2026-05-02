using System;
using System.Collections.Generic;

namespace SmartTimetableApi.Models;

public partial class Subject
{
    public int SubjectId { get; set; }

    public string SubjectName { get; set; } = null!;

    public string SubjectCode { get; set; } = null!;

    public int SubjectTypeId { get; set; }

    public int PriorityId { get; set; }

    public int? DifficultyId { get; set; }

    public int WeeklyHours { get; set; }

    public virtual SubjectDifficultyLevel? Difficulty { get; set; }

    public virtual SubjectPriorityLevel Priority { get; set; } = null!;

    public virtual SubjectType SubjectType { get; set; } = null!;

    public virtual ICollection<TimetableEntry> TimetableEntries { get; set; } = new List<TimetableEntry>();

    public virtual ICollection<Teacher> Teachers { get; set; } = new List<Teacher>();
}
