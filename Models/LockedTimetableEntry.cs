using System;
using System.Collections.Generic;

namespace SmartTimetableApi.Models;

public partial class LockedTimetableEntry
{
    public int LockedId { get; set; }

    public int TimetableEntryId { get; set; }

    public string? Reason { get; set; }

    public DateTime? LockedAt { get; set; }

    public virtual TimetableEntry TimetableEntry { get; set; } = null!;
}
