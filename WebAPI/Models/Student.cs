namespace WebAPI.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Major { get; set; } = string.Empty;
        public double GPA { get; set; }
        public int CourseId { get; set; }
    }
}
