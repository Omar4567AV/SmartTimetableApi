using System;
using System.Collections.Generic;

namespace SmartTimetableApi.Models;

public partial class Timetable
{
    public int TimetableId { get; set; }

    public string TimetableName { get; set; } = null!;

    public DateTime? GeneratedAt { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<TimetableEntry> TimetableEntries { get; set; } = new List<TimetableEntry>();
}
