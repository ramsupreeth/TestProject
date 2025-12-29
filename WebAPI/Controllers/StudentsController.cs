using Microsoft.AspNetCore.Mvc;
using WebAPI.Models;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        //List<T>
        private static readonly List<Student> Students = new List<Student>()
        {
            new Student { Id = 1, Name = "Alice Johnson", Age = 20, Major = "Computer Science", GPA = 3.8, CourseId = 1 },
            new Student { Id = 2, Name = "Bob Smith", Age = 22, Major = "Mathematics", GPA = 3.5, CourseId = 2 },
            new Student { Id = 3, Name = "Charlie Brown", Age = 21, Major = "Computer Science", GPA = 3.9, CourseId = 1 },
            new Student { Id = 4, Name = "Diana Prince", Age = 19, Major = "Physics", GPA = 3.7, CourseId = 3 },
            new Student { Id = 5, Name = "Eve Adams", Age = 23, Major = "Mathematics", GPA = 3.6, CourseId = 2 },
            new Student { Id = 6, Name = "Frank Miller", Age = 20, Major = "Computer Science", GPA = 3.4, CourseId = 1 },
            new Student { Id = 7, Name = "Grace Lee", Age = 22, Major = "Physics", GPA = 4.0, CourseId = 3 },
            new Student { Id = 8, Name = "Henry Wilson", Age = 21, Major = "Chemistry", GPA = 3.2, CourseId = 4 }
        };

        private static readonly List<Course> Courses = new()
        {
            new Course { Id = 1, Name = "Data Structures", Department = "Computer Science", Credits = 4 },
            new Course { Id = 2, Name = "Calculus III", Department = "Mathematics", Credits = 3 },
            new Course { Id = 3, Name = "Quantum Mechanics", Department = "Physics", Credits = 4 },
            new Course { Id = 4, Name = "Organic Chemistry", Department = "Chemistry", Credits = 4 }
        };

        // LINQ Example 1: Where - Filter students by GPA
        [HttpGet("high-achievers")]
        public IActionResult GetHighAchievers([FromQuery] double minGpa = 3.7)
        {
            var highAchievers = Students.Where(s => s.GPA >= minGpa).ToList();
            return Ok(highAchievers);
        }

        // LINQ Example 2: Select - Project to anonymous type
        [HttpGet("names-and-majors")]
        public IActionResult GetNamesAndMajors()
        {
            var studentInfo = Students.Select(s => new 
            { 
                s.Name, 
                s.Major, 
                s.GPA 
            }).ToList();
            return Ok(studentInfo);
        }
        [HttpGet("names-and-majors")]
        public IActionResult GetNamesAndMajors1()
        {
            var studentInfo = Students.Select(s => new Product
            {
                Id = s.Id,
                Name = s.Name
            }).ToList();
            return Ok(studentInfo);
        }

        // LINQ Example 3: OrderBy / OrderByDescending
        [HttpGet("sorted-by-gpa")]
        public IActionResult GetStudentsSortedByGPA([FromQuery] bool descending = true)
        {
            var sorted = descending 
                ? Students.OrderByDescending(s => s.GPA).ToList()
                : Students.OrderBy(s => s.GPA).ToList();
            return Ok(sorted);
        }

        // LINQ Example 4: GroupBy - Group students by major
        [HttpGet("by-major")]
        public IActionResult GetStudentsByMajor()
        {
            var grouped = Students
                .GroupBy(s => s.Major)
                .Select(g => new
                {
                    Major = g.Key,
                    Count = g.Count(),
                    AverageGPA = g.Average(s => s.GPA),
                    Students = g.Select(s => s.Name).ToList()
                })
                .ToList();
            return Ok(grouped);
        }

        // LINQ Example 5: Join - Join students with courses
        [HttpGet("with-courses")]
        public IActionResult GetStudentsWithCourses()
        {
            var studentsWithCourses = Students
                .Join(Courses,
                    student => student.CourseId,
                    course => course.Id,
                    (student, course) => new
                    {
                        student.Name,
                        student.Major,
                        student.GPA,
                        CourseName = course.Name,
                        Department = course.Department,
                        Credits = course.Credits
                    })
                .ToList();
            return Ok(studentsWithCourses);
        }

        // LINQ Example 6: First, FirstOrDefault, Single
        [HttpGet("by-name/{name}")]
        public IActionResult GetStudentByName(string name)
        {
            var student = Students.FirstOrDefault(s => s.Name.Contains(name, StringComparison.OrdinalIgnoreCase));
            var student1 = Students.FirstOrDefault();
            if (student == null)
                return NotFound($"No student found with name containing '{name}'");
            return Ok(student);
        }

        // LINQ Example 7: Any - Check if any students meet criteria
        [HttpGet("has-perfect-gpa")]
        public IActionResult HasPerfectGPA()
        {
            var hasPerfectGPA = Students.Any(s => s.GPA == 4.0);
            var hasPerfectGPA1 = Students.Any();
            var hasPerfectGPA2 = Students.Count > 0;
            return Ok(new { HasPerfectGPA = hasPerfectGPA });
        }

        // LINQ Example 8: All - Check if all students meet criteria
        [HttpGet("all-passing")]
        public IActionResult AllPassing([FromQuery] double passingGpa = 2.0)
        {
            var allPassing = Students.All(s => s.GPA >= passingGpa);
            return Ok(new { AllPassing = allPassing, MinimumGPA = passingGpa });
        }

        // LINQ Example 9: Take and Skip - Pagination
        [HttpGet("paginated")]
        public IActionResult GetPaginated([FromQuery] int page = 1, [FromQuery] int pageSize = 3)
        {
            var paginatedStudents = Students
                .OrderBy(s => s.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();
            
            return Ok(new
            {
                Page = page,
                PageSize = pageSize,
                TotalCount = Students.Count,
                Data = paginatedStudents
            });
        }

        // LINQ Example 10: Count - Count students by criteria
        [HttpGet("statistics")]
        public IActionResult GetStatistics()
        {
            var stats = new
            {
                TotalStudents = Students.Count(),
                CSMajors = Students.Count(s => s.Major == "Computer Science"),
                AverageGPA = Students.Average(s => s.GPA),
                HighestGPA = Students.Max(s => s.GPA),
                LowestGPA = Students.Min(s => s.GPA),
                AverageAge = Students.Average(s => s.Age)
            };
            return Ok(stats);
        }

        // LINQ Example 11: Distinct - Get unique majors
        [HttpGet("unique-majors")]
        public IActionResult GetUniqueMajors()
        {
            var majors = Students.Select(s => s.Major).Distinct().OrderBy(m => m).ToList();
            var majors1 = Students.DistinctBy(m => m.Major).OrderBy(m => m).ToList();
            return Ok(majors);
        }

        // LINQ Example 12: ThenBy - Multiple sorting criteria
        [HttpGet("sorted-multi")]
        public IActionResult GetSortedMultipleCriteria()
        {
            var sorted = Students
                .OrderBy(s => s.Major)
                .ThenByDescending(s => s.GPA)
                .ThenBy(s => s.Name)
                .ThenBy(s => s.Age)
                .ToList();
            return Ok(sorted);
        }
    }
}
