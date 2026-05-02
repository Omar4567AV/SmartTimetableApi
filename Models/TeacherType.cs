using System;
using System.Collections.Generic;

namespace SmartTimetableApi.Models;

public partial class TeacherType
{
    public int TeacherTypeId { get; set; }

    public string TypeName { get; set; } = null!;

    public virtual ICollection<Teacher> Teachers { get; set; } = new List<Teacher>();
}
