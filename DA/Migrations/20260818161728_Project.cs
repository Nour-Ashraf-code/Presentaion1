using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DA.Migrations
{
    /// <inheritdoc />
    public partial class Project : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Trainees",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "VARCHAR(30)", maxLength: 30, nullable: false),
                    Address = table.Column<string>(type: "VARCHAR(120)", maxLength: 120, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Trainees", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Courses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "VARCHAR(30)", maxLength: 30, nullable: false),
                    Degree = table.Column<int>(type: "int", nullable: false),
                    Mindegree = table.Column<int>(type: "int", nullable: false),
                    DepartmentId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Courses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TraineeCourses",
                columns: table => new
                {
                    TraineeId = table.Column<int>(type: "int", nullable: false),
                    CourseId = table.Column<int>(type: "int", nullable: false),
                    Grade = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TraineeCourses", x => new { x.TraineeId, x.CourseId });
                    table.ForeignKey(
                        name: "FK_TraineeCourses_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TraineeCourses_Trainees_TraineeId",
                        column: x => x.TraineeId,
                        principalTable: "Trainees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Department",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "VARCHAR(100)", maxLength: 100, nullable: false),
                    Manager_Name = table.Column<string>(type: "VARCHAR(30)", maxLength: 30, nullable: false),
                    Manager_Id = table.Column<int>(type: "int", nullable: true),
                    HireDate = table.Column<DateTime>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Department", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Instructors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "VARCHAR(35)", maxLength: 35, nullable: false),
                    Address = table.Column<string>(type: "VARCHAR(150)", maxLength: 150, nullable: false),
                    Salary = table.Column<double>(type: "float", nullable: false),
                    mangedDepartmentId = table.Column<int>(type: "int", nullable: true),
                    DepartmentId = table.Column<int>(type: "int", nullable: true),
                    CourseId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Instructors", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Instructors_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Instructors_Department_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "Department",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Instructors_Department_mangedDepartmentId",
                        column: x => x.mangedDepartmentId,
                        principalTable: "Department",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "Department",
                columns: new[] { "Id", "HireDate", "Manager_Id", "Manager_Name", "Name" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 8, 18, 0, 0, 0, 0, DateTimeKind.Local), null, "Nour", "Depa1" },
                    { 2, new DateTime(2026, 8, 18, 0, 0, 0, 0, DateTimeKind.Local), null, "Malek", "Depa2" },
                    { 3, new DateTime(2026, 8, 18, 0, 0, 0, 0, DateTimeKind.Local), null, "Mohamed", "Depa3" }
                });

            migrationBuilder.InsertData(
                table: "Trainees",
                columns: new[] { "Id", "Address", "Name" },
                values: new object[,]
                {
                    { 1, "Address1", "trainee1" },
                    { 2, "Address2", "trainee2" },
                    { 3, "Address3", "trainee3" },
                    { 4, "Address4", "trainee4" },
                    { 5, "Address5", "trainee5" },
                    { 6, "Address6", "trainee6" }
                });

            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "Id", "Degree", "DepartmentId", "Mindegree", "Name" },
                values: new object[,]
                {
                    { 1, 100, 1, 60, "IS" },
                    { 2, 100, 1, 60, "CS" },
                    { 3, 100, 2, 60, "CyS" },
                    { 4, 100, 3, 60, ".Net" }
                });

            migrationBuilder.InsertData(
                table: "Instructors",
                columns: new[] { "Id", "Address", "CourseId", "DepartmentId", "Name", "Salary", "mangedDepartmentId" },
                values: new object[,]
                {
                    { 1, "Kafr Saad", 1, 1, "Nour", 1000000.0, null },
                    { 2, "Kafr Saad", 2, 2, "Malek", 1000000.0, null },
                    { 3, "Kafr Saad", 3, 3, "Mohamed", 1000000.0, null },
                    { 4, "Kafr Saad", 4, 3, "Ahmed", 1000000.0, null },
                    { 5, "Kafr Saad", 1, 2, "Khaled", 1000000.0, null },
                    { 6, "Kafr Saad", 4, 1, "karim", 1000000.0, null },
                    { 7, "Kafr Saad", 3, 1, "Nouran", 1000000.0, null }
                });

            migrationBuilder.InsertData(
                table: "TraineeCourses",
                columns: new[] { "CourseId", "TraineeId", "Grade" },
                values: new object[,]
                {
                    { 1, 1, 65 },
                    { 2, 1, 80 },
                    { 3, 1, 92 },
                    { 1, 2, 88 },
                    { 2, 2, 60 },
                    { 4, 2, 95 },
                    { 2, 3, 85 },
                    { 3, 3, 62 },
                    { 4, 3, 90 },
                    { 1, 4, 98 },
                    { 3, 4, 81 },
                    { 4, 4, 73 },
                    { 1, 5, 77 },
                    { 2, 5, 91 },
                    { 4, 5, 86 },
                    { 2, 6, 79 },
                    { 3, 6, 100 },
                    { 4, 6, 68 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Courses_DepartmentId",
                table: "Courses",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Department_Manager_Id",
                table: "Department",
                column: "Manager_Id",
                unique: true,
                filter: "[Manager_Id] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Instructors_CourseId",
                table: "Instructors",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_Instructors_DepartmentId",
                table: "Instructors",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Instructors_mangedDepartmentId",
                table: "Instructors",
                column: "mangedDepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_TraineeCourses_CourseId",
                table: "TraineeCourses",
                column: "CourseId");

            migrationBuilder.AddForeignKey(
                name: "FK_Courses_Department_DepartmentId",
                table: "Courses",
                column: "DepartmentId",
                principalTable: "Department",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Department_Instructors_Manager_Id",
                table: "Department",
                column: "Manager_Id",
                principalTable: "Instructors",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Courses_Department_DepartmentId",
                table: "Courses");

            migrationBuilder.DropForeignKey(
                name: "FK_Instructors_Department_DepartmentId",
                table: "Instructors");

            migrationBuilder.DropForeignKey(
                name: "FK_Instructors_Department_mangedDepartmentId",
                table: "Instructors");

            migrationBuilder.DropTable(
                name: "TraineeCourses");

            migrationBuilder.DropTable(
                name: "Trainees");

            migrationBuilder.DropTable(
                name: "Department");

            migrationBuilder.DropTable(
                name: "Instructors");

            migrationBuilder.DropTable(
                name: "Courses");
        }
    }
}
