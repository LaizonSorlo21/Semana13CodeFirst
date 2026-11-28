namespace Semana13CodeFirst.Models;

public class Student
{
    public int StudentId { get; set; }

    // Llave foránea hacia Grade
    public int GradeId { get; set; }
    public Grade? Grade { get; set; }

    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }

    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
