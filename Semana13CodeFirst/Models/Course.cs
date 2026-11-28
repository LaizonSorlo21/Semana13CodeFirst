namespace Semana13CodeFirst.Models;

public class Course
{
    public int CourseId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Credit { get; set; }

    // Eliminación lógica
    public bool IsActive { get; set; } = true;

    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
