using System;
using System.Collections.Generic;

namespace SmartTimetableApi.Models;

public partial class Class
{
    public int ClassId { get; set; }

    public int GradeId { get; set; }

    public string ClassName { get; set; } = null!;

    public virtual Grade Grade { get; set; } = null!;

    public virtual ICollection<StudentEnrollment> StudentEnrollments { get; set; } = new List<StudentEnrollment>();

    public virtual ICollection<TimetableEntry> TimetableEntries { get; set; } = new List<TimetableEntry>();
}
