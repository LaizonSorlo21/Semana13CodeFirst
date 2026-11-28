namespace Semana13CodeFirst.Models;

public class Grade
{
    public int GradeId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    // Eliminación lógica
    public bool IsActive { get; set; } = true;

    public ICollection<Student> Students { get; set; } = new List<Student>();
}
