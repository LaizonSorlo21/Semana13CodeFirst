using Microsoft.EntityFrameworkCore;
using Semana13CodeFirst.Models;

namespace Semana13CodeFirst.Data;

public class SchoolContext : DbContext
{
    public SchoolContext(DbContextOptions<SchoolContext> options) : base(options) { }

    public DbSet<Grade> Grades => Set<Grade>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ---------- Grade ----------
        modelBuilder.Entity<Grade>(e =>
        {
            e.ToTable("Grade");
            e.HasKey(g => g.GradeId);
            e.Property(g => g.GradeId).HasColumnName("idGrade");
            e.Property(g => g.Name).HasMaxLength(45).IsRequired();
            e.Property(g => g.Description).HasMaxLength(45);
            e.Property(g => g.IsActive).HasDefaultValue(true);
        });

        // ---------- Course ----------
        modelBuilder.Entity<Course>(e =>
        {
            e.ToTable("Course");
            e.HasKey(c => c.CourseId);
            e.Property(c => c.CourseId).HasColumnName("idCourse");
            e.Property(c => c.Name).HasMaxLength(45).IsRequired();
            e.Property(c => c.IsActive).HasDefaultValue(true);
        });

        // ---------- Student ----------
        modelBuilder.Entity<Student>(e =>
        {
            e.ToTable("Student");
            e.HasKey(s => s.StudentId);
            e.Property(s => s.StudentId).HasColumnName("idStudent");
            e.Property(s => s.GradeId).HasColumnName("Grade_idGrade");
            e.Property(s => s.FirstName).HasMaxLength(45).IsRequired();
            e.Property(s => s.LastName).HasMaxLength(45).IsRequired();
            e.Property(s => s.Phone).HasMaxLength(45);
            e.Property(s => s.Email).HasMaxLength(45);

            // FK Student -> Grade (1 Grade : N Students)
            e.HasOne(s => s.Grade)
             .WithMany(g => g.Students)
             .HasForeignKey(s => s.GradeId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // ---------- Enrollment ----------
        modelBuilder.Entity<Enrollment>(e =>
        {
            e.ToTable("Enrollment");
            e.HasKey(en => en.EnrollmentId);
            e.Property(en => en.EnrollmentId).HasColumnName("idEnrollment");
            e.Property(en => en.StudentId).HasColumnName("Student_idStudent");
            e.Property(en => en.CourseId).HasColumnName("Course_idCourse");
            e.Property(en => en.Date).HasColumnType("datetime");

            // FK Enrollment -> Student
            e.HasOne(en => en.Student)
             .WithMany(s => s.Enrollments)
             .HasForeignKey(en => en.StudentId)
             .OnDelete(DeleteBehavior.Restrict);

            // FK Enrollment -> Course
            e.HasOne(en => en.Course)
             .WithMany(c => c.Enrollments)
             .HasForeignKey(en => en.CourseId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        SeedData(modelBuilder);
    }

    // Datos de prueba para poder probar los endpoints
    private static void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Grade>().HasData(
            new Grade { GradeId = 1, Name = "Primero", Description = "Primer grado", IsActive = true },
            new Grade { GradeId = 2, Name = "Segundo", Description = "Segundo grado", IsActive = true },
            new Grade { GradeId = 3, Name = "Tercero", Description = "Tercer grado", IsActive = true });

        modelBuilder.Entity<Course>().HasData(
            new Course { CourseId = 1, Name = "Matematica", Credit = 4, IsActive = true },
            new Course { CourseId = 2, Name = "Programacion", Credit = 5, IsActive = true },
            new Course { CourseId = 3, Name = "Base de Datos", Credit = 4, IsActive = true });

        modelBuilder.Entity<Student>().HasData(
            new Student { StudentId = 1, GradeId = 1, FirstName = "Kevin", LastName = "Torrico", Phone = "987654321", Email = "kevin.torrico@tecsup.edu.pe" },
            new Student { StudentId = 2, GradeId = 1, FirstName = "Ana", LastName = "Lopez", Phone = "912345678", Email = "ana.lopez@tecsup.edu.pe" },
            new Student { StudentId = 3, GradeId = 2, FirstName = "Luis", LastName = "Ramirez", Phone = "923456789", Email = "luis.ramirez@tecsup.edu.pe" },
            new Student { StudentId = 4, GradeId = 2, FirstName = "Maria", LastName = "Quispe", Phone = "934567890", Email = "maria.quispe@tecsup.edu.pe" },
            new Student { StudentId = 5, GradeId = 3, FirstName = "Carlos", LastName = "Mendoza", Phone = "945678901", Email = "carlos.mendoza@tecsup.edu.pe" });

        modelBuilder.Entity<Enrollment>().HasData(
            new Enrollment { EnrollmentId = 1, StudentId = 1, CourseId = 2, Date = new DateTime(2026, 3, 2) },
            new Enrollment { EnrollmentId = 2, StudentId = 2, CourseId = 2, Date = new DateTime(2026, 3, 2) },
            new Enrollment { EnrollmentId = 3, StudentId = 3, CourseId = 1, Date = new DateTime(2026, 3, 3) },
            new Enrollment { EnrollmentId = 4, StudentId = 4, CourseId = 3, Date = new DateTime(2026, 3, 3) },
            new Enrollment { EnrollmentId = 5, StudentId = 5, CourseId = 3, Date = new DateTime(2026, 3, 4) },
            new Enrollment { EnrollmentId = 6, StudentId = 1, CourseId = 3, Date = new DateTime(2026, 3, 4) });
    }
}
