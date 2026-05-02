using System;
using System.Collections.Generic;

namespace SmartTimetableApi.Models;

public partial class Period
{
    public int PeriodId { get; set; }

    public int PeriodNumber { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public virtual ICollection<TimeSlot> TimeSlots { get; set; } = new List<TimeSlot>();
}
