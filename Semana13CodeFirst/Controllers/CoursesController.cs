using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Semana13CodeFirst.Data;
using Semana13CodeFirst.DTOs;
using Semana13CodeFirst.Models;

namespace Semana13CodeFirst.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CoursesController : ControllerBase
{
    private readonly SchoolContext _context;

    public CoursesController(SchoolContext context)
    {
        _context = context;
    }

    // GET: api/Courses  -> solo registros activos
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CourseDto>>> GetCourses()
    {
        return await _context.Courses
            .Where(c => c.IsActive)
            .Select(c => new CourseDto(c.CourseId, c.Name, c.Credit, c.IsActive))
            .ToListAsync();
    }

    // GET: api/Courses/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<CourseDto>> GetCourse(int id)
    {
        var course = await _context.Courses.FirstOrDefaultAsync(c => c.CourseId == id && c.IsActive);
        if (course == null) return NotFound();

        return new CourseDto(course.CourseId, course.Name, course.Credit, course.IsActive);
    }

    // POST: api/Courses
    [HttpPost]
    public async Task<ActionResult<CourseDto>> PostCourse(CourseRequest request)
    {
        var course = new Course
        {
            Name = request.Name,
            Credit = request.Credit,
            IsActive = true
        };

        _context.Courses.Add(course);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetCourse), new { id = course.CourseId },
            new CourseDto(course.CourseId, course.Name, course.Credit, course.IsActive));
    }

    // PUT: api/Courses/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> PutCourse(int id, CourseRequest request)
    {
        var course = await _context.Courses.FirstOrDefaultAsync(c => c.CourseId == id && c.IsActive);
        if (course == null) return NotFound();

        course.Name = request.Name;
        course.Credit = request.Credit;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/Courses/5  -> eliminación lógica (IsActive = false)
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteCourse(int id)
    {
        var course = await _context.Courses.FirstOrDefaultAsync(c => c.CourseId == id && c.IsActive);
        if (course == null) return NotFound();

        course.IsActive = false;
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
