# Semana 13 - Code First (ASP.NET Core + EF Core)

API Web en **ASP.NET Core 10** con **Entity Framework Core (Code First)** y **SQL Server** (autenticación de Windows).

## Modelo

| Tabla | Campos |
|---|---|
| Grade | idGrade, Name, Description, IsActive |
| Course | idCourse, Name, Credit, IsActive |
| Student | idStudent, Grade_idGrade (FK), FirstName, LastName, Phone, Email |
| Enrollment | idEnrollment, Student_idStudent (FK), Course_idCourse (FK), Date |

`IsActive` se usa para la **eliminación lógica** de Grade y Course.

## Estructura

```
Semana13CodeFirst/
├── Controllers/   GradesController, CoursesController, StudentsController, EnrollmentsController
├── Data/          SchoolContext (DbContext, Fluent API, datos semilla)
├── DTOs/          Records de request/response
├── Migrations/    Migración InitialCreate
└── Models/        Grade, Course, Student, Enrollment
evidencias/        Capturas de cada punto del laboratorio
```

## Cómo ejecutar

```powershell
cd Semana13CodeFirst
dotnet ef database update
dotnet run --launch-profile http
```

Swagger: http://localhost:5262/swagger

Cadena de conexión (`appsettings.json`):

```
Server=.\SQLEXPRESS;Database=Semana13CodeFirstDB;Trusted_Connection=True;TrustServerCertificate=True
```

## Endpoints

| # | Método | Ruta | Descripción |
|---|---|---|---|
| 6 | GET/POST/PUT/DELETE | `/api/Grades` | CRUD de Grade con eliminación lógica |
| 7 | GET/POST/PUT/DELETE | `/api/Courses` | CRUD de Course con eliminación lógica |
| 8 | GET | `/api/Students/search?firstName=&lastName=&email=` | Estudiantes por nombre, apellido y email, orden descendente por apellido |
| 9 | GET | `/api/Students/by-grade?firstName=&gradeName=` | Estudiantes por nombre y grado con datos del grado, orden descendente por grado |
| 10 | GET | `/api/Enrollments/by-course?courseName=` | Matriculados por curso, orden por curso y apellido |
| 11 | GET | `/api/Enrollments/by-grade?gradeName=` | Matriculados por grado, orden por curso y apellido |
