namespace StudentMangementSystem.Models
{
    public class StudentManagement
    {
        //Student
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Gender { get; set; }
        public string? Semester { get; set; }
        public String? ContactNumber { get; set; }
        public string? Address { get; set; }
        //Department
        public string? Department { get; set; }
        //Course
        public string? Course_name { get; set; }
        public string? Credit_hour { get; set; }
        public string? Teacher_name { get; set; }
        public DateOnly Attendence_date { get; set; }
        public string? Attendence_status { get; set; }
        //Marks
        public decimal Quiz_marks { get; set; }
        public decimal Midterm_marks { get; set; }
        public decimal Final_marks { get; set; }
        public decimal Total_marks { get; set; }
        public decimal Percentage { get; set; }
      
        public string? Grade { get; set; }

        public string? ResultStatus { get; set; }


    }
}
