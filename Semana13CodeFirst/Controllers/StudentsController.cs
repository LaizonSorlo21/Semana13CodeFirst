using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Semana13CodeFirst.Data;
using Semana13CodeFirst.DTOs;

namespace Semana13CodeFirst.Controllers;

[Route("api/[controller]")]
[ApiController]
public class StudentsController : ControllerBase
{
    private readonly SchoolContext _context;

    public StudentsController(SchoolContext context)
    {
        _context = context;
    }

    // 8. Lista de estudiantes filtrando por nombre, apellido y email,
    //    ordenado de forma descendente por apellido.
    // GET: api/Students/search?firstName=..&lastName=..&email=..
    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<StudentDto>>> Search(
        [FromQuery] string? firstName, [FromQuery] string? lastName, [FromQuery] string? email)
    {
        var query = _context.Students.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(firstName))
            query = query.Where(s => s.FirstName.Contains(firstName));
        if (!string.IsNullOrWhiteSpace(lastName))
            query = query.Where(s => s.LastName.Contains(lastName));
        if (!string.IsNullOrWhiteSpace(email))
            query = query.Where(s => s.Email != null && s.Email.Contains(email));

        return await query
            .OrderByDescending(s => s.LastName)
            .Select(s => new StudentDto(s.StudentId, s.FirstName, s.LastName, s.Phone, s.Email, s.GradeId))
            .ToListAsync();
    }

    // 9. Lista de estudiantes filtrando por nombre y grado; retorna los datos del
    //    estudiante y de su grado, ordenado de forma descendente por nombre del grado.
    // GET: api/Students/by-grade?firstName=..&gradeName=..
    [HttpGet("by-grade")]
    public async Task<ActionResult<IEnumerable<StudentWithGradeDto>>> SearchByNameAndGrade(
        [FromQuery] string? firstName, [FromQuery] string? gradeName)
    {
        var query = _context.Students.AsNoTracking()
            .Include(s => s.Grade)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(firstName))
            query = query.Where(s => s.FirstName.Contains(firstName));
        if (!string.IsNullOrWhiteSpace(gradeName))
            query = query.Where(s => s.Grade!.Name.Contains(gradeName));

        return await query
            .OrderByDescending(s => s.Grade!.Name)
            .ThenByDescending(s => s.LastName)
            .Select(s => new StudentWithGradeDto(
                s.StudentId, s.FirstName, s.LastName, s.Phone, s.Email,
                new GradeDto(s.Grade!.GradeId, s.Grade.Name, s.Grade.Description, s.Grade.IsActive)))
            .ToListAsync();
    }
}
