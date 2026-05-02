using System;
using System.Collections.Generic;

namespace SmartTimetableApi.Models;

public partial class SubjectType
{
    public int SubjectTypeId { get; set; }

    public string TypeName { get; set; } = null!;

    public virtual ICollection<Subject> Subjects { get; set; } = new List<Subject>();
}
