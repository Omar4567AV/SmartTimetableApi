using System;
using System.Collections.Generic;

namespace SmartTimetableApi.Models;

public partial class TeacherAvailability
{
    public int TeacherAvailabilityId { get; set; }

    public int TeacherId { get; set; }

    public int TimeSlotId { get; set; }

    public bool IsAvailable { get; set; }

    public virtual Teacher Teacher { get; set; } = null!;

    public virtual TimeSlot TimeSlot { get; set; } = null!;
}
