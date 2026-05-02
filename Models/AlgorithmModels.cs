namespace SmartTimetableApi.Services;

public class Teacher
{
    public string Name { get; set; } = "";
    public List<string> Subjects { get; set; } = new();
    public List<int> Grades { get; set; } = new();
    public int MaxHoursPerDay { get; set; }
    public int MaxHoursPerWeek { get; set; }
    public int AssignedHours { get; set; }
}

public class SchoolClass
{
    public string Name { get; set; } = "";
    public int Grade { get; set; }
}

public class Subject
{
    public string Name { get; set; } = "";
    public int HoursPerWeek { get; set; }
    public int Priority { get; set; }
}

public class LessonRequirement
{
    public string ClassName { get; set; } = "";
    public int Grade { get; set; }
    public string SubjectName { get; set; } = "";
    public int Priority { get; set; }
}

public class TimetableSlot
{
    public string ClassName { get; set; } = "";
    public int Grade { get; set; }
    public string SubjectName { get; set; } = "";
    public string TeacherName { get; set; } = "";
    public int Day { get; set; }
    public int Period { get; set; }
    public int Priority { get; set; }
}