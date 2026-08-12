
using System.ComponentModel.DataAnnotations;

namespace StudentMangementSystem.DTOs
{
    public class CreateStudentDto
    {
        [Required]
        [StringLength(20)]
        public string? Name { get; set; }
        [Required]
        [StringLength(20)]
        public string? Gender { get; set; }
        [Required]
        [StringLength(20)]
        public string? Semester { get; set; }
        [Required]
        [StringLength(20)]
        public string? ContactNumber { get; set; }
        [Required]
        [StringLength(30)]
        public string? Address { get; set; }
        [Required]
        [StringLength(20)]
        public string? Department { get; set; }
        [Required]
        [StringLength(20)]
        public string? Course_name { get; set; }
        [Required]
        [StringLength(20)]
        public string? Credit_hour { get; set; }
        [Required]
        [StringLength(20)]
        public string? Teacher_name { get; set; }
        [Required]
        public DateOnly Attendence_date { get; set; }
        [Required]
        [StringLength(20)]
        public string? Attendence_status { get; set; }
        //Marks
        [Required]
        public decimal Quiz_marks { get; set; }
        public decimal Midterm_marks { get; set; }
        public decimal Final_marks { get; set; }
        public decimal Total_marks { get; set; }
        public decimal Percentage { get; set; }

        public string? Grade { get; set; }
        public string? ResultStatus { get; set; }
    }
}
