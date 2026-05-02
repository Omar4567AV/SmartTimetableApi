using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using SmartTimetableApi.Models;

namespace SmartTimetableApi.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AlgorithmLog> AlgorithmLogs { get; set; }

    public virtual DbSet<Class> Classes { get; set; }

    public virtual DbSet<ConstraintViolation> ConstraintViolations { get; set; }

    public virtual DbSet<Day> Days { get; set; }

    public virtual DbSet<Grade> Grades { get; set; }

    public virtual DbSet<LockedTimetableEntry> LockedTimetableEntries { get; set; }

    public virtual DbSet<Period> Periods { get; set; }

    public virtual DbSet<Room> Rooms { get; set; }

    public virtual DbSet<RoomType> RoomTypes { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    public virtual DbSet<StudentEnrollment> StudentEnrollments { get; set; }

    public virtual DbSet<Subject> Subjects { get; set; }

    public virtual DbSet<SubjectDifficultyLevel> SubjectDifficultyLevels { get; set; }

    public virtual DbSet<SubjectPriorityLevel> SubjectPriorityLevels { get; set; }

    public virtual DbSet<SubjectType> SubjectTypes { get; set; }

    public virtual DbSet<Teacher> Teachers { get; set; }

    public virtual DbSet<TeacherAvailability> TeacherAvailabilities { get; set; }

    public virtual DbSet<TeacherType> TeacherTypes { get; set; }

    public virtual DbSet<TeacherWorkloadLimit> TeacherWorkloadLimits { get; set; }

    public virtual DbSet<TimeSlot> TimeSlots { get; set; }

    public virtual DbSet<Timetable> Timetables { get; set; }

    public virtual DbSet<TimetableEntry> TimetableEntries { get; set; }

    public virtual DbSet<TimetableGenerationRequest> TimetableGenerationRequests { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=OHM\\SQLEXPRESS;Database=SmartTimetableDB;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AlgorithmLog>(entity =>
        {
            entity.HasKey(e => e.LogId).HasName("PK__Algorith__5E5499A85C81E5F0");

            entity.Property(e => e.LogId).HasColumnName("LogID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.RequestId).HasColumnName("RequestID");

            entity.HasOne(d => d.Request).WithMany(p => p.AlgorithmLogs)
                .HasForeignKey(d => d.RequestId)
                .HasConstraintName("FK_AlgorithmLogs_Requests");
        });

        modelBuilder.Entity<Class>(entity =>
        {
            entity.HasKey(e => e.ClassId).HasName("PK__Classes__CB1927A0A8BCF3E7");

            entity.HasIndex(e => new { e.GradeId, e.ClassName }, "UQ_Class_Grade_Name").IsUnique();

            entity.Property(e => e.ClassId).HasColumnName("ClassID");
            entity.Property(e => e.ClassName).HasMaxLength(50);
            entity.Property(e => e.GradeId).HasColumnName("GradeID");

            entity.HasOne(d => d.Grade).WithMany(p => p.Classes)
                .HasForeignKey(d => d.GradeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Classes_Grades");
        });

        modelBuilder.Entity<ConstraintViolation>(entity =>
        {
            entity.HasKey(e => e.ViolationId).HasName("PK__Constrai__18B6DC28DE0199A6");

            entity.Property(e => e.ViolationId).HasColumnName("ViolationID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.RequestId).HasColumnName("RequestID");

            entity.HasOne(d => d.Request).WithMany(p => p.ConstraintViolations)
                .HasForeignKey(d => d.RequestId)
                .HasConstraintName("FK_ConstraintViolations_Requests");
        });

        modelBuilder.Entity<Day>(entity =>
        {
            entity.HasKey(e => e.DayId).HasName("PK__Days__BF3DD82595758BC5");

            entity.HasIndex(e => e.DayName, "UQ__Days__04F2C90BF74BD796").IsUnique();

            entity.HasIndex(e => e.DayOrder, "UQ__Days__C644ABB0CD2F2362").IsUnique();

            entity.Property(e => e.DayId).HasColumnName("DayID");
            entity.Property(e => e.DayName).HasMaxLength(20);
        });

        modelBuilder.Entity<Grade>(entity =>
        {
            entity.HasKey(e => e.GradeId).HasName("PK__Grades__54F87A37F9C6AF2F");

            entity.HasIndex(e => e.GradeName, "UQ__Grades__4AA309AA27855121").IsUnique();

            entity.Property(e => e.GradeId).HasColumnName("GradeID");
            entity.Property(e => e.GradeName).HasMaxLength(50);
        });

        modelBuilder.Entity<LockedTimetableEntry>(entity =>
        {
            entity.HasKey(e => e.LockedId).HasName("PK__LockedTi__7D9A4632354E555B");

            entity.Property(e => e.LockedId).HasColumnName("LockedID");
            entity.Property(e => e.LockedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TimetableEntryId).HasColumnName("TimetableEntryID");

            entity.HasOne(d => d.TimetableEntry).WithMany(p => p.LockedTimetableEntries)
                .HasForeignKey(d => d.TimetableEntryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LockedEntries_TimetableEntries");
        });

        modelBuilder.Entity<Period>(entity =>
        {
            entity.HasKey(e => e.PeriodId).HasName("PK__Periods__E521BB36CAABD3C1");

            entity.HasIndex(e => e.PeriodNumber, "UQ__Periods__9DE212926B532B69").IsUnique();

            entity.Property(e => e.PeriodId).HasColumnName("PeriodID");
        });

        modelBuilder.Entity<Room>(entity =>
        {
            entity.HasKey(e => e.RoomId).HasName("PK__Rooms__328639190608909A");

            entity.HasIndex(e => e.RoomName, "UQ__Rooms__6B500B55649E21F5").IsUnique();

            entity.Property(e => e.RoomId).HasColumnName("RoomID");
            entity.Property(e => e.RoomName).HasMaxLength(50);
            entity.Property(e => e.RoomTypeId).HasColumnName("RoomTypeID");

            entity.HasOne(d => d.RoomType).WithMany(p => p.Rooms)
                .HasForeignKey(d => d.RoomTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Rooms_RoomTypes");
        });

        modelBuilder.Entity<RoomType>(entity =>
        {
            entity.HasKey(e => e.RoomTypeId).HasName("PK__RoomType__BCC896112BA2F933");

            entity.HasIndex(e => e.TypeName, "UQ__RoomType__D4E7DFA8B20854DD").IsUnique();

            entity.Property(e => e.RoomTypeId).HasColumnName("RoomTypeID");
            entity.Property(e => e.TypeName).HasMaxLength(50);
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.StudentId).HasName("PK__Students__32C52A79D048F733");

            entity.Property(e => e.StudentId).HasColumnName("StudentID");
            entity.Property(e => e.FirstName).HasMaxLength(80);
            entity.Property(e => e.LastName).HasMaxLength(80);
        });

        modelBuilder.Entity<StudentEnrollment>(entity =>
        {
            entity.HasKey(e => e.EnrollmentId).HasName("PK__StudentE__7F6877FB456AEF48");

            entity.ToTable("StudentEnrollment");

            entity.HasIndex(e => new { e.StudentId, e.ClassId }, "UQ_Student_Class").IsUnique();

            entity.Property(e => e.EnrollmentId).HasColumnName("EnrollmentID");
            entity.Property(e => e.ClassId).HasColumnName("ClassID");
            entity.Property(e => e.StudentId).HasColumnName("StudentID");

            entity.HasOne(d => d.Class).WithMany(p => p.StudentEnrollments)
                .HasForeignKey(d => d.ClassId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentEnrollment_Classes");

            entity.HasOne(d => d.Student).WithMany(p => p.StudentEnrollments)
                .HasForeignKey(d => d.StudentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentEnrollment_Students");
        });

        modelBuilder.Entity<Subject>(entity =>
        {
            entity.HasKey(e => e.SubjectId).HasName("PK__Subjects__AC1BA388E5EDBE12");

            entity.HasIndex(e => e.SubjectCode, "UQ__Subjects__9F7CE1A955F6828E").IsUnique();

            entity.Property(e => e.SubjectId).HasColumnName("SubjectID");
            entity.Property(e => e.DifficultyId).HasColumnName("DifficultyID");
            entity.Property(e => e.PriorityId).HasColumnName("PriorityID");
            entity.Property(e => e.SubjectCode).HasMaxLength(20);
            entity.Property(e => e.SubjectName).HasMaxLength(100);
            entity.Property(e => e.SubjectTypeId).HasColumnName("SubjectTypeID");

            entity.HasOne(d => d.Difficulty).WithMany(p => p.Subjects)
                .HasForeignKey(d => d.DifficultyId)
                .HasConstraintName("FK_Subjects_Difficulty");

            entity.HasOne(d => d.Priority).WithMany(p => p.Subjects)
                .HasForeignKey(d => d.PriorityId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Subjects_Priority");

            entity.HasOne(d => d.SubjectType).WithMany(p => p.Subjects)
                .HasForeignKey(d => d.SubjectTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Subjects_SubjectTypes");
        });

        modelBuilder.Entity<SubjectDifficultyLevel>(entity =>
        {
            entity.HasKey(e => e.DifficultyId).HasName("PK__SubjectD__161A3207EADA8517");

            entity.HasIndex(e => e.DifficultyName, "UQ__SubjectD__760CA2C14176F49D").IsUnique();

            entity.Property(e => e.DifficultyId).HasColumnName("DifficultyID");
            entity.Property(e => e.DifficultyName).HasMaxLength(50);
        });

        modelBuilder.Entity<SubjectPriorityLevel>(entity =>
        {
            entity.HasKey(e => e.PriorityId).HasName("PK__SubjectP__D0A3D0DE443B725A");

            entity.HasIndex(e => e.PriorityName, "UQ__SubjectP__346EBED69CFF7DF8").IsUnique();

            entity.Property(e => e.PriorityId).HasColumnName("PriorityID");
            entity.Property(e => e.PriorityName).HasMaxLength(50);
        });

        modelBuilder.Entity<SubjectType>(entity =>
        {
            entity.HasKey(e => e.SubjectTypeId).HasName("PK__SubjectT__AE50BCF27F7F1559");

            entity.HasIndex(e => e.TypeName, "UQ__SubjectT__D4E7DFA8677315AD").IsUnique();

            entity.Property(e => e.SubjectTypeId).HasColumnName("SubjectTypeID");
            entity.Property(e => e.TypeName).HasMaxLength(50);
        });

        modelBuilder.Entity<Teacher>(entity =>
        {
            entity.HasKey(e => e.TeacherId).HasName("PK__Teachers__EDF25944B7C096CD");

            entity.HasIndex(e => e.Email, "UQ__Teachers__A9D105340414B7AB").IsUnique();

            entity.Property(e => e.TeacherId).HasColumnName("TeacherID");
            entity.Property(e => e.Email).HasMaxLength(120);
            entity.Property(e => e.FirstName).HasMaxLength(80);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.LastName).HasMaxLength(80);
            entity.Property(e => e.Phone).HasMaxLength(30);
            entity.Property(e => e.TeacherTypeId).HasColumnName("TeacherTypeID");

            entity.HasOne(d => d.TeacherType).WithMany(p => p.Teachers)
                .HasForeignKey(d => d.TeacherTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Teachers_TeacherTypes");

            entity.HasMany(d => d.Grades).WithMany(p => p.Teachers)
                .UsingEntity<Dictionary<string, object>>(
                    "TeacherGradeQualification",
                    r => r.HasOne<Grade>().WithMany()
                        .HasForeignKey("GradeId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_TGQ_Grades"),
                    l => l.HasOne<Teacher>().WithMany()
                        .HasForeignKey("TeacherId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_TGQ_Teachers"),
                    j =>
                    {
                        j.HasKey("TeacherId", "GradeId").HasName("PK__TeacherG__88BDDEE70E4955DF");
                        j.ToTable("TeacherGradeQualifications");
                        j.IndexerProperty<int>("TeacherId").HasColumnName("TeacherID");
                        j.IndexerProperty<int>("GradeId").HasColumnName("GradeID");
                    });

            entity.HasMany(d => d.Subjects).WithMany(p => p.Teachers)
                .UsingEntity<Dictionary<string, object>>(
                    "TeacherSubjectQualification",
                    r => r.HasOne<Subject>().WithMany()
                        .HasForeignKey("SubjectId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_TSQ_Subjects"),
                    l => l.HasOne<Teacher>().WithMany()
                        .HasForeignKey("TeacherId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_TSQ_Teachers"),
                    j =>
                    {
                        j.HasKey("TeacherId", "SubjectId").HasName("PK__TeacherS__7733E37C0ED6CB1C");
                        j.ToTable("TeacherSubjectQualifications");
                        j.IndexerProperty<int>("TeacherId").HasColumnName("TeacherID");
                        j.IndexerProperty<int>("SubjectId").HasColumnName("SubjectID");
                    });
        });

        modelBuilder.Entity<TeacherAvailability>(entity =>
        {
            entity.HasKey(e => e.TeacherAvailabilityId).HasName("PK__TeacherA__A845A598F2C47FD0");

            entity.ToTable("TeacherAvailability");

            entity.HasIndex(e => new { e.TeacherId, e.TimeSlotId }, "UQ_TeacherAvailability").IsUnique();

            entity.Property(e => e.TeacherAvailabilityId).HasColumnName("TeacherAvailabilityID");
            entity.Property(e => e.IsAvailable).HasDefaultValue(true);
            entity.Property(e => e.TeacherId).HasColumnName("TeacherID");
            entity.Property(e => e.TimeSlotId).HasColumnName("TimeSlotID");

            entity.HasOne(d => d.Teacher).WithMany(p => p.TeacherAvailabilities)
                .HasForeignKey(d => d.TeacherId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TeacherAvailability_Teachers");

            entity.HasOne(d => d.TimeSlot).WithMany(p => p.TeacherAvailabilities)
                .HasForeignKey(d => d.TimeSlotId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TeacherAvailability_TimeSlots");
        });

        modelBuilder.Entity<TeacherType>(entity =>
        {
            entity.HasKey(e => e.TeacherTypeId).HasName("PK__TeacherT__9EF52687C80AC3B2");

            entity.HasIndex(e => e.TypeName, "UQ__TeacherT__D4E7DFA8630C0289").IsUnique();

            entity.Property(e => e.TeacherTypeId).HasColumnName("TeacherTypeID");
            entity.Property(e => e.TypeName).HasMaxLength(50);
        });

        modelBuilder.Entity<TeacherWorkloadLimit>(entity =>
        {
            entity.HasKey(e => e.TeacherId).HasName("PK__TeacherW__EDF259440FF66D9B");

            entity.Property(e => e.TeacherId)
                .ValueGeneratedNever()
                .HasColumnName("TeacherID");
            entity.Property(e => e.MaxHoursPerDay).HasDefaultValue(6);
            entity.Property(e => e.MaxHoursPerWeek).HasDefaultValue(25);

            entity.HasOne(d => d.Teacher).WithOne(p => p.TeacherWorkloadLimit)
                .HasForeignKey<TeacherWorkloadLimit>(d => d.TeacherId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TeacherWorkload_Teachers");
        });

        modelBuilder.Entity<TimeSlot>(entity =>
        {
            entity.HasKey(e => e.TimeSlotId).HasName("PK__TimeSlot__41CC1F5228DB2213");

            entity.HasIndex(e => new { e.DayId, e.PeriodId }, "UQ_TimeSlot").IsUnique();

            entity.Property(e => e.TimeSlotId).HasColumnName("TimeSlotID");
            entity.Property(e => e.DayId).HasColumnName("DayID");
            entity.Property(e => e.PeriodId).HasColumnName("PeriodID");

            entity.HasOne(d => d.Day).WithMany(p => p.TimeSlots)
                .HasForeignKey(d => d.DayId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TimeSlots_Days");

            entity.HasOne(d => d.Period).WithMany(p => p.TimeSlots)
                .HasForeignKey(d => d.PeriodId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TimeSlots_Periods");
        });

        modelBuilder.Entity<Timetable>(entity =>
        {
            entity.HasKey(e => e.TimetableId).HasName("PK__Timetabl__68413F40248EBCF7");

            entity.Property(e => e.TimetableId).HasColumnName("TimetableID");
            entity.Property(e => e.GeneratedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.TimetableName).HasMaxLength(100);
        });

        modelBuilder.Entity<TimetableEntry>(entity =>
        {
            entity.HasKey(e => e.TimetableEntryId).HasName("PK__Timetabl__DC2684F741F230F8");

            entity.HasIndex(e => e.ClassId, "IX_TimetableEntries_Class");

            entity.HasIndex(e => e.RoomId, "IX_TimetableEntries_Room");

            entity.HasIndex(e => e.TeacherId, "IX_TimetableEntries_Teacher");

            entity.HasIndex(e => e.TimeSlotId, "IX_TimetableEntries_TimeSlot");

            entity.HasIndex(e => new { e.ClassId, e.TimeSlotId }, "UQ_Class_Time").IsUnique();

            entity.HasIndex(e => new { e.RoomId, e.TimeSlotId }, "UQ_Room_Time").IsUnique();

            entity.HasIndex(e => new { e.TeacherId, e.TimeSlotId }, "UQ_Teacher_Time").IsUnique();

            entity.Property(e => e.TimetableEntryId).HasColumnName("TimetableEntryID");
            entity.Property(e => e.ClassId).HasColumnName("ClassID");
            entity.Property(e => e.IsLocked).HasDefaultValue(false);
            entity.Property(e => e.RoomId).HasColumnName("RoomID");
            entity.Property(e => e.SubjectId).HasColumnName("SubjectID");
            entity.Property(e => e.TeacherId).HasColumnName("TeacherID");
            entity.Property(e => e.TimeSlotId).HasColumnName("TimeSlotID");
            entity.Property(e => e.TimetableId).HasColumnName("TimetableID");

            entity.HasOne(d => d.Class).WithMany(p => p.TimetableEntries)
                .HasForeignKey(d => d.ClassId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TimetableEntries_Classes");

            entity.HasOne(d => d.Room).WithMany(p => p.TimetableEntries)
                .HasForeignKey(d => d.RoomId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TimetableEntries_Rooms");

            entity.HasOne(d => d.Subject).WithMany(p => p.TimetableEntries)
                .HasForeignKey(d => d.SubjectId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TimetableEntries_Subjects");

            entity.HasOne(d => d.Teacher).WithMany(p => p.TimetableEntries)
                .HasForeignKey(d => d.TeacherId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TimetableEntries_Teachers");

            entity.HasOne(d => d.TimeSlot).WithMany(p => p.TimetableEntries)
                .HasForeignKey(d => d.TimeSlotId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TimetableEntries_TimeSlots");

            entity.HasOne(d => d.Timetable).WithMany(p => p.TimetableEntries)
                .HasForeignKey(d => d.TimetableId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TimetableEntries_Timetables");
        });

        modelBuilder.Entity<TimetableGenerationRequest>(entity =>
        {
            entity.HasKey(e => e.RequestId).HasName("PK__Timetabl__33A8519A288C70C3");

            entity.Property(e => e.RequestId).HasColumnName("RequestID");
            entity.Property(e => e.RequestedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Pending");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
