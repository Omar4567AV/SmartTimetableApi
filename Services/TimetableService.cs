using SmartTimetableApi.Models;

namespace SmartTimetableApi.Services;

public class TimetableService : ITimetableService
{
    private const int Days = 5;
    private const int PeriodsPerDay = 6;
    private const int MaxSameSubjectPerDay = 2;

    public object GenerateTimetable()
    {
        var teachers = GetTeachers();
        var classes = GetClasses();
        var subjects = GetSubjects();

        var timetable = new List<TimetableSlot>();

        var requirements = GenerateRequirements(classes, subjects);

        // Greedy sorting: high priority first
        requirements = requirements
            .OrderByDescending(r => r.Priority)
            .ToList();

        foreach (var requirement in requirements)
        {
            bool placed = TryPlaceRequirement(requirement, timetable, teachers);

            if (!placed)
            {
                return new
                {
                    Success = false,
                    Message = "Could not generate perfect timetable",
                    FailedRequirement = requirement
                };
            }
        }

        return new
        {
            Success = true,
            Message = "Timetable generated successfully",
            TotalLessons = timetable.Count,
            Timetable = timetable
                .OrderBy(t => t.ClassName)
                .ThenBy(t => t.Day)
                .ThenBy(t => t.Period)
        };
    }

    private bool TryPlaceRequirement(
        LessonRequirement requirement,
        List<TimetableSlot> timetable,
        List<Teacher> teachers)
    {
        var qualifiedTeachers = teachers
            .Where(t =>
                t.Subjects.Contains(requirement.SubjectName) &&
                t.Grades.Contains(requirement.Grade))
            .OrderBy(t => t.AssignedHours)
            .ToList();

        foreach (var teacher in qualifiedTeachers)
        {
            var possibleSlots = GetAllSlots()
                .OrderBy(slot => ScoreSlot(slot.Day, slot.Period, teacher, requirement, timetable))
                .ToList();

            foreach (var slot in possibleSlots)
            {
                if (CanPlace(requirement, teacher, slot.Day, slot.Period, timetable))
                {
                    timetable.Add(new TimetableSlot
                    {
                        ClassName = requirement.ClassName,
                        Grade = requirement.Grade,
                        SubjectName = requirement.SubjectName,
                        TeacherName = teacher.Name,
                        Day = slot.Day,
                        Period = slot.Period,
                        Priority = requirement.Priority
                    });

                    teacher.AssignedHours++;
                    return true;
                }
            }
        }

        return false;
    }

    private bool CanPlace(
        LessonRequirement requirement,
        Teacher teacher,
        int day,
        int period,
        List<TimetableSlot> timetable)
    {
        // 1. Same class cannot have two lessons at same time
        bool classBusy = timetable.Any(t =>
            t.ClassName == requirement.ClassName &&
            t.Day == day &&
            t.Period == period);

        if (classBusy)
            return false;

        // 2. Teacher cannot teach two classes at same time
        bool teacherBusy = timetable.Any(t =>
            t.TeacherName == teacher.Name &&
            t.Day == day &&
            t.Period == period);

        if (teacherBusy)
            return false;

        // 3. Max 2 same subjects per day for same class
        int sameSubjectToday = timetable.Count(t =>
            t.ClassName == requirement.ClassName &&
            t.SubjectName == requirement.SubjectName &&
            t.Day == day);

        if (sameSubjectToday >= MaxSameSubjectPerDay)
            return false;

        // 4. Teacher max hours per day
        int teacherHoursToday = timetable.Count(t =>
            t.TeacherName == teacher.Name &&
            t.Day == day);

        if (teacherHoursToday >= teacher.MaxHoursPerDay)
            return false;

        // 5. Teacher max hours per week
        int teacherHoursWeek = timetable.Count(t =>
            t.TeacherName == teacher.Name);

        if (teacherHoursWeek >= teacher.MaxHoursPerWeek)
            return false;

        // 6. Teacher should have at least one break per day
        // Means teacher should not teach all 6 periods in one day
        if (teacherHoursToday >= PeriodsPerDay - 1)
            return false;

        return true;
    }

    private int ScoreSlot(
        int day,
        int period,
        Teacher teacher,
        LessonRequirement requirement,
        List<TimetableSlot> timetable)
    {
        int score = 0;

        // Prefer less loaded teacher
        score += teacher.AssignedHours * 10;

        // Prefer morning for high priority subjects
        if (requirement.Priority >= 3 && period <= 3)
            score -= 10;

        // Avoid putting same subject many times in same day
        int sameSubjectToday = timetable.Count(t =>
            t.ClassName == requirement.ClassName &&
            t.SubjectName == requirement.SubjectName &&
            t.Day == day);

        score += sameSubjectToday * 20;

        // Balance teacher days
        int teacherHoursToday = timetable.Count(t =>
            t.TeacherName == teacher.Name &&
            t.Day == day);

        score += teacherHoursToday * 5;

        return score;
    }

    private List<(int Day, int Period)> GetAllSlots()
    {
        var slots = new List<(int Day, int Period)>();

        for (int day = 1; day <= Days; day++)
        {
            for (int period = 1; period <= PeriodsPerDay; period++)
            {
                slots.Add((day, period));
            }
        }

        return slots;
    }

    private List<LessonRequirement> GenerateRequirements(
        List<SchoolClass> classes,
        List<Subject> subjects)
    {
        var requirements = new List<LessonRequirement>();

        foreach (var schoolClass in classes)
        {
            foreach (var subject in subjects)
            {
                for (int i = 0; i < subject.HoursPerWeek; i++)
                {
                    requirements.Add(new LessonRequirement
                    {
                        ClassName = schoolClass.Name,
                        Grade = schoolClass.Grade,
                        SubjectName = subject.Name,
                        Priority = subject.Priority
                    });
                }
            }
        }

        return requirements;
    }

    private List<Teacher> GetTeachers()
    {
        return new List<Teacher>
        {
            new Teacher
            {
                Name = "Mr Ahmad",
                Subjects = new List<string> { "Math" },
                Grades = new List<int> { 1, 2, 3 },
                MaxHoursPerDay = 5,
                MaxHoursPerWeek = 25
            },
            new Teacher
            {
                Name = "Ms Sara",
                Subjects = new List<string> { "English" },
                Grades = new List<int> { 1, 2, 3 },
                MaxHoursPerDay = 5,
                MaxHoursPerWeek = 25
            },
            new Teacher
            {
                Name = "Mr Ali",
                Subjects = new List<string> { "Science" },
                Grades = new List<int> { 1, 2, 3 },
                MaxHoursPerDay = 5,
                MaxHoursPerWeek = 25
            }
        };
    }

    private List<SchoolClass> GetClasses()
    {
        return new List<SchoolClass>
        {
            new SchoolClass { Name = "Grade 1 A", Grade = 1 },
            new SchoolClass { Name = "Grade 2 A", Grade = 2 }
        };
    }

    private List<Subject> GetSubjects()
    {
        return new List<Subject>
        {
            new Subject { Name = "Math", HoursPerWeek = 5, Priority = 3 },
            new Subject { Name = "English", HoursPerWeek = 4, Priority = 2 },
            new Subject { Name = "Science", HoursPerWeek = 3, Priority = 2 }
        };
    }
}