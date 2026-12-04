using Microsoft.EntityFrameworkCore;
using StudentManagementEF.API.Entities;

namespace StudentManagementEF.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Each DbSet becomes a table
    public DbSet<User> Users => Set<User>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<Subject> Subjects => Set<Subject>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ---- Users ----
        modelBuilder.Entity<User>(e =>
        {
            e.HasIndex(u => u.Email).IsUnique();                       // no duplicate emails
            e.Property(u => u.DOB).HasColumnType("date");
            e.ToTable(t => t.HasCheckConstraint(
                "CK_Users_Role", "[Role] IN ('Student','Teacher')"));
        });

        // ---- Student: 1 User -> 1 Student ----
        modelBuilder.Entity<Student>(e =>
        {
            e.HasIndex(s => s.UserId).IsUnique();
            e.HasIndex(s => s.RegisterNumber).IsUnique();
            e.HasOne(s => s.User)
             .WithOne(u => u.Student)
             .HasForeignKey<Student>(s => s.UserId)
             .OnDelete(DeleteBehavior.Cascade);                        // delete user -> delete student row
            e.ToTable(t => t.HasCheckConstraint("CK_Students_Year", "[Year] BETWEEN 1 AND 5"));
        });

        // ---- Teacher: 1 User -> 1 Teacher ----
        modelBuilder.Entity<Teacher>(e =>
        {
            e.HasIndex(t => t.UserId).IsUnique();
            e.HasIndex(t => t.EmployeeNumber).IsUnique();
            e.HasOne(t => t.User)
             .WithOne(u => u.Teacher)
             .HasForeignKey<Teacher>(t => t.UserId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // ---- Subject: 1 Teacher -> many Subjects ----
        modelBuilder.Entity<Subject>(e =>
        {
            e.HasIndex(s => s.SubjectCode).IsUnique();
            e.HasOne(s => s.Teacher)
             .WithMany(t => t.Subjects)
             .HasForeignKey(s => s.TeacherId)
             .OnDelete(DeleteBehavior.SetNull);                        // delete teacher -> subject stays
            e.ToTable(t => t.HasCheckConstraint("CK_Subjects_Sem", "[Semester] BETWEEN 1 AND 8"));
        });

        // ---- Seed data (inserted by the migration) ----
        modelBuilder.Entity<Subject>().HasData(
            new Subject { SubjectId = 1, SubjectCode = "CS101", SubjectName = "Programming in C#", Department = "Computer Science", Semester = 1 },
            new Subject { SubjectId = 2, SubjectCode = "CS102", SubjectName = "Database Systems", Department = "Computer Science", Semester = 2 },
            new Subject { SubjectId = 3, SubjectCode = "CS103", SubjectName = "Web Technologies", Department = "Computer Science", Semester = 3 }
        );
    }
}