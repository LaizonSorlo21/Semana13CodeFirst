using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Semana13CodeFirst.Data;
using Semana13CodeFirst.DTOs;
using Semana13CodeFirst.Models;

namespace Semana13CodeFirst.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EnrollmentsController : ControllerBase
{
    private readonly SchoolContext _context;

    public EnrollmentsController(SchoolContext context)
    {
        _context = context;
    }

    // 10. Estudiantes matriculados buscando por nombre del curso; retorna datos del
    //     estudiante, curso y matrícula ordenados por curso y luego por apellido.
    // GET: api/Enrollments/by-course?courseName=..
    [HttpGet("by-course")]
    public async Task<ActionResult<IEnumerable<EnrollmentDetailDto>>> ByCourse([FromQuery] string? courseName)
    {
        var query = BaseQuery();

        if (!string.IsNullOrWhiteSpace(courseName))
            query = query.Where(e => e.Course!.Name.Contains(courseName));

        return await Project(query);
    }

    // 11. Estudiantes matriculados buscando por grado; retorna datos del estudiante,
    //     curso y matrícula ordenados por curso y luego por apellido.
    // GET: api/Enrollments/by-grade?gradeName=..
    [HttpGet("by-grade")]
    public async Task<ActionResult<IEnumerable<EnrollmentDetailDto>>> ByGrade([FromQuery] string? gradeName)
    {
        var query = BaseQuery();

        if (!string.IsNullOrWhiteSpace(gradeName))
            query = query.Where(e => e.Student!.Grade!.Name.Contains(gradeName));

        return await Project(query);
    }

    private IQueryable<Enrollment> BaseQuery() =>
        _context.Enrollments.AsNoTracking()
            .Include(e => e.Student).ThenInclude(s => s!.Grade)
            .Include(e => e.Course)
            .Where(e => e.Course!.IsActive);

    private static async Task<List<EnrollmentDetailDto>> Project(IQueryable<Enrollment> query) =>
        await query
            .OrderBy(e => e.Course!.Name)
            .ThenBy(e => e.Student!.LastName)
            .Select(e => new EnrollmentDetailDto(
                e.EnrollmentId,
                e.Date,
                new StudentDto(e.Student!.StudentId, e.Student.FirstName, e.Student.LastName,
                               e.Student.Phone, e.Student.Email, e.Student.GradeId),
                e.Student.Grade!.Name,
                new CourseDto(e.Course!.CourseId, e.Course.Name, e.Course.Credit, e.Course.IsActive)))
            .ToListAsync();
}
