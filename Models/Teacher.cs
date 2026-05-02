using System;
using System.Collections.Generic;

namespace SmartTimetableApi.Models;

public partial class Teacher
{
    public int TeacherId { get; set; }

    public int TeacherTypeId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<TeacherAvailability> TeacherAvailabilities { get; set; } = new List<TeacherAvailability>();

    public virtual TeacherType TeacherType { get; set; } = null!;

    public virtual TeacherWorkloadLimit? TeacherWorkloadLimit { get; set; }

    public virtual ICollection<TimetableEntry> TimetableEntries { get; set; } = new List<TimetableEntry>();

    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();

    public virtual ICollection<Subject> Subjects { get; set; } = new List<Subject>();
}
