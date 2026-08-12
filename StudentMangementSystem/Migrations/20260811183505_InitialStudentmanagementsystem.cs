using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentMangementSystem.Migrations
{
    /// <inheritdoc />
    public partial class InitialStudentmanagementsystem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Gender = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Semester = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContactNumber = table.Column<int>(type: "int", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Department = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Course_name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Credit_hour = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Teacher_name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Attendence_date = table.Column<DateOnly>(type: "date", nullable: false),
                    Attendence_status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Quiz_marks = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Midterm_marks = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Final_marks = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Total_marks = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Percentage = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SGPA = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Grade = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Students");
        }
    }
}
