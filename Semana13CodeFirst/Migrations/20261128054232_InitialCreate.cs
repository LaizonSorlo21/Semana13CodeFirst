using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Semana13CodeFirst.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Course",
                columns: table => new
                {
                    idCourse = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: false),
                    Credit = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Course", x => x.idCourse);
                });

            migrationBuilder.CreateTable(
                name: "Grade",
                columns: table => new
                {
                    idGrade = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Grade", x => x.idGrade);
                });

            migrationBuilder.CreateTable(
                name: "Student",
                columns: table => new
                {
                    idStudent = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Grade_idGrade = table.Column<int>(type: "int", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Student", x => x.idStudent);
                    table.ForeignKey(
                        name: "FK_Student_Grade_Grade_idGrade",
                        column: x => x.Grade_idGrade,
                        principalTable: "Grade",
                        principalColumn: "idGrade",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Enrollment",
                columns: table => new
                {
                    idEnrollment = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Student_idStudent = table.Column<int>(type: "int", nullable: false),
                    Course_idCourse = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Enrollment", x => x.idEnrollment);
                    table.ForeignKey(
                        name: "FK_Enrollment_Course_Course_idCourse",
                        column: x => x.Course_idCourse,
                        principalTable: "Course",
                        principalColumn: "idCourse",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Enrollment_Student_Student_idStudent",
                        column: x => x.Student_idStudent,
                        principalTable: "Student",
                        principalColumn: "idStudent",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Course",
                columns: new[] { "idCourse", "Credit", "IsActive", "Name" },
                values: new object[,]
                {
                    { 1, 4, true, "Matematica" },
                    { 2, 5, true, "Programacion" },
                    { 3, 4, true, "Base de Datos" }
                });

            migrationBuilder.InsertData(
                table: "Grade",
                columns: new[] { "idGrade", "Description", "IsActive", "Name" },
                values: new object[,]
                {
                    { 1, "Primer grado", true, "Primero" },
                    { 2, "Segundo grado", true, "Segundo" },
                    { 3, "Tercer grado", true, "Tercero" }
                });

            migrationBuilder.InsertData(
                table: "Student",
                columns: new[] { "idStudent", "Email", "FirstName", "Grade_idGrade", "LastName", "Phone" },
                values: new object[,]
                {
                    { 1, "kevin.torrico@tecsup.edu.pe", "Kevin", 1, "Torrico", "987654321" },
                    { 2, "ana.lopez@tecsup.edu.pe", "Ana", 1, "Lopez", "912345678" },
                    { 3, "luis.ramirez@tecsup.edu.pe", "Luis", 2, "Ramirez", "923456789" },
                    { 4, "maria.quispe@tecsup.edu.pe", "Maria", 2, "Quispe", "934567890" },
                    { 5, "carlos.mendoza@tecsup.edu.pe", "Carlos", 3, "Mendoza", "945678901" }
                });

            migrationBuilder.InsertData(
                table: "Enrollment",
                columns: new[] { "idEnrollment", "Course_idCourse", "Date", "Student_idStudent" },
                values: new object[,]
                {
                    { 1, 2, new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 2, 2, new DateTime(2026, 3, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 2 },
                    { 3, 1, new DateTime(2026, 3, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 3 },
                    { 4, 3, new DateTime(2026, 3, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 5, 3, new DateTime(2026, 3, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 5 },
                    { 6, 3, new DateTime(2026, 3, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Enrollment_Course_idCourse",
                table: "Enrollment",
                column: "Course_idCourse");

            migrationBuilder.CreateIndex(
                name: "IX_Enrollment_Student_idStudent",
                table: "Enrollment",
                column: "Student_idStudent");

            migrationBuilder.CreateIndex(
                name: "IX_Student_Grade_idGrade",
                table: "Student",
                column: "Grade_idGrade");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Enrollment");

            migrationBuilder.DropTable(
                name: "Course");

            migrationBuilder.DropTable(
                name: "Student");

            migrationBuilder.DropTable(
                name: "Grade");
        }
    }
}
