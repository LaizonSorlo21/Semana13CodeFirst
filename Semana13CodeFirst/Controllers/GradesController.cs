using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Semana13CodeFirst.Data;
using Semana13CodeFirst.DTOs;
using Semana13CodeFirst.Models;

namespace Semana13CodeFirst.Controllers;

[Route("api/[controller]")]
[ApiController]
public class GradesController : ControllerBase
{
    private readonly SchoolContext _context;

    public GradesController(SchoolContext context)
    {
        _context = context;
    }

    // GET: api/Grades  -> solo registros activos
    [HttpGet]
    public async Task<ActionResult<IEnumerable<GradeDto>>> GetGrades()
    {
        return await _context.Grades
            .Where(g => g.IsActive)
            .Select(g => new GradeDto(g.GradeId, g.Name, g.Description, g.IsActive))
            .ToListAsync();
    }

    // GET: api/Grades/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<GradeDto>> GetGrade(int id)
    {
        var grade = await _context.Grades.FirstOrDefaultAsync(g => g.GradeId == id && g.IsActive);
        if (grade == null) return NotFound();

        return new GradeDto(grade.GradeId, grade.Name, grade.Description, grade.IsActive);
    }

    // POST: api/Grades
    [HttpPost]
    public async Task<ActionResult<GradeDto>> PostGrade(GradeRequest request)
    {
        var grade = new Grade
        {
            Name = request.Name,
            Description = request.Description,
            IsActive = true
        };

        _context.Grades.Add(grade);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetGrade), new { id = grade.GradeId },
            new GradeDto(grade.GradeId, grade.Name, grade.Description, grade.IsActive));
    }

    // PUT: api/Grades/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> PutGrade(int id, GradeRequest request)
    {
        var grade = await _context.Grades.FirstOrDefaultAsync(g => g.GradeId == id && g.IsActive);
        if (grade == null) return NotFound();

        grade.Name = request.Name;
        grade.Description = request.Description;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/Grades/5  -> eliminación lógica (IsActive = false)
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteGrade(int id)
    {
        var grade = await _context.Grades.FirstOrDefaultAsync(g => g.GradeId == id && g.IsActive);
        if (grade == null) return NotFound();

        grade.IsActive = false;
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
