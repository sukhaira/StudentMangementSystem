using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentMangementSystem.DTOs;
using StudentMangementSystem.Models;

namespace StudentMangementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class StudentController : ControllerBase
    {
        private readonly AppDbcontext _context;
        public StudentController(AppDbcontext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> GetStudents()
        {
            var students = await _context.Students.ToListAsync();
            return Ok(students);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                return NotFound();
            }
            return Ok(student);
        }
        [HttpPost]
        public async Task<IActionResult> AddStudent(CreateStudentDto dto)
        {
            var student = new StudentManagement
            {
                Name = dto.Name,
                Gender = dto.Gender,
                Semester = dto.Semester,
                ContactNumber = dto.ContactNumber,
                Address = dto.Address,
                Department = dto.Department,
                Course_name = dto.Course_name,
                Credit_hour = dto.Credit_hour,
                Teacher_name = dto.Teacher_name,
                Attendence_date = dto.Attendence_date,
                Attendence_status = dto.Attendence_status,
                Quiz_marks = dto.Quiz_marks,
                Midterm_marks = dto.Midterm_marks,
                Final_marks = dto.Final_marks,
                Total_marks = dto.Total_marks,
                Percentage = dto.Percentage,
                Grade = dto.Grade,
                ResultStatus = dto.ResultStatus
            };
            if (student.Quiz_marks > 15)
            {  
                return BadRequest(" total Quiz marks 15.");
            }
            if(student.Midterm_marks > 25)
            {
                return BadRequest(" total Midterm marks 20.");
            }
            if(student.Final_marks > 45)
            {
                return BadRequest(" total Final marks 45.");
            }
            // Total marks calculation
            student.Total_marks = student.Quiz_marks + student.Midterm_marks + student.Final_marks;
            // Percentage calculation
            student.Percentage = Math.Round((student.Total_marks / 85) * 100, 2);
            // Grade
            if (student.Percentage >= 90)
                {
                student.Grade = "A+";
            }
            else if (student.Percentage >= 80)
            {
                student.Grade = "A";
            }
            else if (student.Percentage >= 70)
            {
                student.Grade = "B";
            }
            else if (student.Percentage >= 60)
            {
                student.Grade = "C";
            }
            else if (student.Percentage >= 50)
            {
                student.Grade = "D";
            }
            else
            {
                student.Grade = "F";
            }
            if(student.Percentage >= 50)
            {
                student.ResultStatus = "Pass";
            }
            else
            {
                student.ResultStatus = "Fail";
            }
            _context.Students.Add(student);
            await _context.SaveChangesAsync();
            return Ok(student);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudent(int id, UpdatedStudentDto dto)
        {
            var student = await _context.Students.FirstOrDefaultAsync(s => s.Id == id);
            if (student == null)
            {
                return BadRequest();
            }
            student.Name = dto.Name;
            student.Gender = dto.Gender;
            student.Semester = dto.Semester;
            student.ContactNumber = dto.ContactNumber;
            student.Address = dto.Address;
            student.Department = dto.Department;
            student.Course_name = dto.Course_name;
            student.Credit_hour = dto.Credit_hour;
            student.Teacher_name = dto.Teacher_name;
            student.Attendence_date = dto.Attendence_date;
            student.Attendence_status = dto.Attendence_status;
            student.Quiz_marks = dto.Quiz_marks;
            student.Midterm_marks = dto.Midterm_marks;
            student.Final_marks = dto.Final_marks;
            student.Total_marks = dto.Total_marks;
            student.Percentage = dto.Percentage;
            student.Grade = dto.Grade;
            student.ResultStatus = dto.ResultStatus;
            _context.Entry(student).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok(new
            {
                message= "Student updated successfully",
            });
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                return NotFound();
            }
            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            return Ok(new
            {
                message = "Student deleted successfully",
            });
        }

        [HttpGet("Pass")]
        public async Task<IActionResult> GetPassStudents()
        {
            var passStudents = await _context.Students.Where(s => s.Percentage >= 50)
                .Select(s => new { s.Id, s.Name,s.Semester,s.Department, s.ResultStatus }).ToListAsync();
            return Ok(passStudents);
        }
        [HttpGet("fail")]
        public async Task<IActionResult> GetFailStudents()
        {
            var failStudents = await _context.Students.Where(s => s.Percentage < 50)
                .Select(s => new { s.Id, s.Name, s.Semester, s.Department, s.ResultStatus }).ToListAsync();
            return Ok(failStudents);
        }
        [HttpGet("search")]
        public async Task<IActionResult> SearchStudents(string name)
        {
            var students = await _context.Students
                .Where(s => s.Name != null && s.Name.Contains(name))
                .Select(s => new { s.Id, s.Name, s.Semester, s.Department, s.ResultStatus })
                .ToListAsync();
            return Ok(students);
        }
        [HttpGet("result_summary")]
        public async Task<IActionResult> GetResultSummary()
        {
            var totalStudents = await _context.Students.CountAsync();
            var passStudents = await _context.Students.CountAsync(s => s.Percentage >= 50);
            var failStudents = await _context.Students.CountAsync(s => s.Percentage < 50);
            var passPercentage = Math.Round((decimal)passStudents / totalStudents * 100);
            var failPercentage = Math.Round((decimal)failStudents / totalStudents * 100);
            var highestPercentage = await _context.Students.MaxAsync(s => s.Percentage);
            var lowestPercentage = await _context.Students.MinAsync(s => s.Percentage);
            var summary = new
            {
                TotalStudents = totalStudents,
                PassStudents = passStudents,
                FailStudents = failStudents,
                PassPercentage = passPercentage,
                FailPercentage = failPercentage,
                HighestPercentage = highestPercentage,
                LowestPercentage = lowestPercentage
            };
            return Ok(summary);
        }   
           
        
    }
}
