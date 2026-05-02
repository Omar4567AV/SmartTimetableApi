using System;
using System.Collections.Generic;

namespace SmartTimetableApi.Models;

public partial class SubjectPriorityLevel
{
    public int PriorityId { get; set; }

    public string PriorityName { get; set; } = null!;

    public int Weight { get; set; }

    public virtual ICollection<Subject> Subjects { get; set; } = new List<Subject>();
}
