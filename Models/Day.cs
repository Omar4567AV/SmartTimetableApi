using System;
using System.Collections.Generic;

namespace SmartTimetableApi.Models;

public partial class Day
{
    public int DayId { get; set; }

    public string DayName { get; set; } = null!;

    public int DayOrder { get; set; }

    public virtual ICollection<TimeSlot> TimeSlots { get; set; } = new List<TimeSlot>();
}
