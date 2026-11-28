using System.ComponentModel.DataAnnotations;

namespace Semana13CodeFirst.DTOs;

// ---------- Requests ----------
public record GradeRequest(
    [Required, MaxLength(45)] string Name,
    [MaxLength(45)] string? Description);

public record CourseRequest(
    [Required, MaxLength(45)] string Name,
    [Range(0, 100)] int Credit);

// ---------- Responses ----------
public record GradeDto(int GradeId, string Name, string? Description, bool IsActive);

public record CourseDto(int CourseId, string Name, int Credit, bool IsActive);

public record StudentDto(int StudentId, string FirstName, string LastName, string? Phone, string? Email, int GradeId);

public record StudentWithGradeDto(int StudentId, string FirstName, string LastName, string? Phone, string? Email, GradeDto Grade);

public record EnrollmentDetailDto(int EnrollmentId, DateTime Date, StudentDto Student, string GradeName, CourseDto Course);
