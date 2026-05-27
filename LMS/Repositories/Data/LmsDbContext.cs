using Microsoft.EntityFrameworkCore;
using PRN232.LMS.Repositories.Data;
using Repositories.Entities;

namespace PRN232.LMS.Repositories.Data;

public class LmsDbContext : DbContext
{
    public LmsDbContext(DbContextOptions<LmsDbContext> options) : base(options)
    {
    }

    public DbSet<Semester> Semesters { get; set; }

    public DbSet<Subject> Subjects { get; set; }

    public DbSet<Course> Courses { get; set; }

    public DbSet<Student> Students { get; set; }

    public DbSet<Enrollment> Enrollments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Semester>(entity =>
        {
            entity.HasKey(x => x.SemesterId);

            entity.Property(x => x.SemesterName)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.StartDate)
                .IsRequired();

            entity.Property(x => x.EndDate)
                .IsRequired();
        });

        modelBuilder.Entity<Subject>(entity =>
        {
            entity.HasKey(x => x.SubjectId);

            entity.Property(x => x.SubjectCode)
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(x => x.SubjectName)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.Credit)
                .IsRequired();
        });

        modelBuilder.Entity<Course>(entity =>
        {
            entity.HasKey(x => x.CourseId);

            entity.Property(x => x.CourseName)
                .HasMaxLength(100)
                .IsRequired();

            entity.HasOne(x => x.Semester)
                .WithMany(x => x.Courses)
                .HasForeignKey(x => x.SemesterId);

            entity.HasOne(x => x.Subject)
                .WithMany(x => x.Courses)
                .HasForeignKey(x => x.SubjectId);
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(x => x.StudentId);

            entity.Property(x => x.FullName)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.Email)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.DateOfBirth)
                .IsRequired();
        });

        modelBuilder.Entity<Enrollment>(entity =>
        {
            entity.HasKey(x => x.EnrollmentId);

            entity.Property(x => x.EnrollDate)
                .IsRequired();

            entity.Property(x => x.Status)
                .HasMaxLength(20)
                .IsRequired();

            entity.HasOne(x => x.Student)
                .WithMany(x => x.Enrollments)
                .HasForeignKey(x => x.StudentId);

            entity.HasOne(x => x.Course)
                .WithMany(x => x.Enrollments)
                .HasForeignKey(x => x.CourseId);
        });

        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        var semesters = new List<Semester>
    {
        new Semester { SemesterId = 1, SemesterName = "Spring 2024", StartDate = new DateTime(2024, 1, 1), EndDate = new DateTime(2024, 4, 30) },
        new Semester { SemesterId = 2, SemesterName = "Summer 2024", StartDate = new DateTime(2024, 5, 1), EndDate = new DateTime(2024, 8, 31) },
        new Semester { SemesterId = 3, SemesterName = "Fall 2024", StartDate = new DateTime(2024, 9, 1), EndDate = new DateTime(2024, 12, 31) },
        new Semester { SemesterId = 4, SemesterName = "Spring 2025", StartDate = new DateTime(2025, 1, 1), EndDate = new DateTime(2025, 4, 30) },
        new Semester { SemesterId = 5, SemesterName = "Summer 2025", StartDate = new DateTime(2025, 5, 1), EndDate = new DateTime(2025, 8, 31) }
    };

        modelBuilder.Entity<Semester>().HasData(semesters);

        var subjects = new List<Subject>
    {
        new Subject { SubjectId = 1, SubjectCode = "PRN232", SubjectName = "Advanced Cross-Platform Application Programming With .NET", Credit = 3 },
        new Subject { SubjectId = 2, SubjectCode = "PRO192", SubjectName = "Object-Oriented Programming", Credit = 3 },
        new Subject { SubjectId = 3, SubjectCode = "DBI202", SubjectName = "Database Systems", Credit = 3 },
        new Subject { SubjectId = 4, SubjectCode = "SWT301", SubjectName = "Software Testing", Credit = 3 },
        new Subject { SubjectId = 5, SubjectCode = "SWP391", SubjectName = "Application Development Project", Credit = 3 },
        new Subject { SubjectId = 6, SubjectCode = "EXE101", SubjectName = "Experiential Entrepreneurship", Credit = 3 },
        new Subject { SubjectId = 7, SubjectCode = "PRM392", SubjectName = "Mobile Programming", Credit = 3 },
        new Subject { SubjectId = 8, SubjectCode = "FER202", SubjectName = "Front-End Web Development", Credit = 3 },
        new Subject { SubjectId = 9, SubjectCode = "JPD113", SubjectName = "Elementary Japanese", Credit = 3 },
        new Subject { SubjectId = 10, SubjectCode = "ITE302", SubjectName = "Ethics in IT", Credit = 3 }
    };

        modelBuilder.Entity<Subject>().HasData(subjects);

        var courses = new List<Course>();

        for (int i = 1; i <= 20; i++)
        {
            courses.Add(new Course
            {
                CourseId = i,
                CourseName = $"Course {i}",
                SemesterId = ((i - 1) % 5) + 1,
                SubjectId = ((i - 1) % 10) + 1
            });
        }

        modelBuilder.Entity<Course>().HasData(courses);

        var students = new List<Student>();

        for (int i = 1; i <= 50; i++)
        {
            students.Add(new Student
            {
                StudentId = i,
                FullName = $"Student {i}",
                Email = $"student{i}@fpt.edu.vn",
                DateOfBirth = new DateTime(2000 + (i % 5), ((i - 1) % 12) + 1, ((i - 1) % 28) + 1)
            });
        }

        modelBuilder.Entity<Student>().HasData(students);

        var enrollments = new List<Enrollment>();
        var statuses = new[] { "Active", "Completed", "Dropped", "Pending" };

        for (int i = 1; i <= 500; i++)
        {
            enrollments.Add(new Enrollment
            {
                EnrollmentId = i,
                StudentId = ((i - 1) % 50) + 1,
                CourseId = ((i - 1) % 20) + 1,
                EnrollDate = new DateTime(2024, ((i - 1) % 12) + 1, ((i - 1) % 28) + 1),
                Status = statuses[(i - 1) % statuses.Length]
            });
        }

        modelBuilder.Entity<Enrollment>().HasData(enrollments);
    }
}