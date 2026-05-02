using System;
using System.Collections.Generic;

namespace SmartTimetableApi.Models;

public partial class TimetableEntry
{
    public int TimetableEntryId { get; set; }

    public int TimetableId { get; set; }

    public int ClassId { get; set; }

    public int SubjectId { get; set; }

    public int TeacherId { get; set; }

    public int RoomId { get; set; }

    public int TimeSlotId { get; set; }

    public bool? IsLocked { get; set; }

    public virtual Class Class { get; set; } = null!;

    public virtual ICollection<LockedTimetableEntry> LockedTimetableEntries { get; set; } = new List<LockedTimetableEntry>();

    public virtual Room Room { get; set; } = null!;

    public virtual Subject Subject { get; set; } = null!;

    public virtual Teacher Teacher { get; set; } = null!;

    public virtual TimeSlot TimeSlot { get; set; } = null!;

    public virtual Timetable Timetable { get; set; } = null!;
}
