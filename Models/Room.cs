using System;
using System.Collections.Generic;

namespace SmartTimetableApi.Models;

public partial class Room
{
    public int RoomId { get; set; }

    public string RoomName { get; set; } = null!;

    public int RoomTypeId { get; set; }

    public virtual RoomType RoomType { get; set; } = null!;

    public virtual ICollection<TimetableEntry> TimetableEntries { get; set; } = new List<TimetableEntry>();
}
