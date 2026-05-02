using System;
using System.Collections.Generic;

namespace SmartTimetableApi.Models;

public partial class TimeSlot
{
    public int TimeSlotId { get; set; }

    public int DayId { get; set; }

    public int PeriodId { get; set; }

    public virtual Day Day { get; set; } = null!;

    public virtual Period Period { get; set; } = null!;

    public virtual ICollection<TeacherAvailability> TeacherAvailabilities { get; set; } = new List<TeacherAvailability>();

    public virtual ICollection<TimetableEntry> TimetableEntries { get; set; } = new List<TimetableEntry>();
}
