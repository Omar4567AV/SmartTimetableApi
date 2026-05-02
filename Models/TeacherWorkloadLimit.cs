using System;
using System.Collections.Generic;

namespace SmartTimetableApi.Models;

public partial class TeacherWorkloadLimit
{
    public int TeacherId { get; set; }

    public int MaxHoursPerDay { get; set; }

    public int MaxHoursPerWeek { get; set; }

    public virtual Teacher Teacher { get; set; } = null!;
}
