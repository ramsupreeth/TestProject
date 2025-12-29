using Microsoft.AspNetCore.Mvc;
using WebAPI.Models;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private static readonly List<Employee> Employees = new()
        {
            new Employee { Id = 1, Name = "John Doe", Department = "IT", Salary = 75000, JoinDate = new DateTime(2020, 1, 15), City = "New York" },
            new Employee { Id = 2, Name = "Jane Smith", Department = "HR", Salary = 65000, JoinDate = new DateTime(2019, 3, 20), City = "Los Angeles" },
            new Employee { Id = 3, Name = "Mike Johnson", Department = "IT", Salary = 85000, JoinDate = new DateTime(2018, 7, 10), City = "New York" },
            new Employee { Id = 4, Name = "Sarah Williams", Department = "Finance", Salary = 90000, JoinDate = new DateTime(2017, 5, 8), City = "Chicago" },
            new Employee { Id = 5, Name = "Tom Brown", Department = "IT", Salary = 72000, JoinDate = new DateTime(2021, 2, 14), City = "San Francisco" },
            new Employee { Id = 6, Name = "Emily Davis", Department = "HR", Salary = 68000, JoinDate = new DateTime(2020, 11, 1), City = "Los Angeles" },
            new Employee { Id = 7, Name = "David Wilson", Department = "Finance", Salary = 95000, JoinDate = new DateTime(2016, 9, 22), City = "Chicago" },
            new Employee { Id = 8, Name = "Lisa Anderson", Department = "Marketing", Salary = 70000, JoinDate = new DateTime(2019, 8, 30), City = "New York" },
            new Employee { Id = 9, Name = "Robert Taylor", Department = "IT", Salary = 88000, JoinDate = new DateTime(2018, 4, 17), City = "San Francisco" },
            new Employee { Id = 10, Name = "Maria Garcia", Department = "Marketing", Salary = 73000, JoinDate = new DateTime(2020, 6, 5), City = "Miami" }
        };

        // LINQ Example 1: GroupBy with Aggregation - Average salary by department
        [HttpGet("salary-by-department")]
        public IActionResult GetSalaryByDepartment()
        {
            var salaryStats = Employees
                .GroupBy(e => e.Department)
                .Select(g => new
                {
                    Department = g.Key,
                    EmployeeCount = g.Count(),
                    AverageSalary = Math.Round(g.Average(e => e.Salary), 2),
                    TotalSalary = g.Sum(e => e.Salary),
                    MaxSalary = g.Max(e => e.Salary),
                    MinSalary = g.Min(e => e.Salary)
                })
                .OrderByDescending(x => x.AverageSalary)
                .ToList();
            return Ok(salaryStats);
        }

        // LINQ Example 2: Where with multiple conditions
        [HttpGet("senior-high-earners")]
        public IActionResult GetSeniorHighEarners()
        {
            var seniorDate = DateTime.Now.AddYears(-5);
            var seniorHighEarners = Employees
                .Where(e => e.JoinDate < seniorDate && e.Salary > 80000)
                .OrderByDescending(e => e.Salary)
                .ToList();
            return Ok(seniorHighEarners);
        }

        // LINQ Example 3: SelectMany - Flattening (simulated with name splitting)
        [HttpGet("all-name-parts")]
        public IActionResult GetAllNameParts()
        {
            var nameParts = Employees
                .SelectMany(e => e.Name.Split(' '))
                .Distinct()
                .OrderBy(n => n)
                .ToList();
            return Ok(nameParts);
        }

        // LINQ Example 4: GroupBy with multiple keys - by department and city
        [HttpGet("by-department-and-city")]
        public IActionResult GetByDepartmentAndCity()
        {
            var grouped = Employees
                .GroupBy(e => new { e.Department, e.City })
                .Select(g => new
                {
                    g.Key.Department,
                    g.Key.City,
                    EmployeeCount = g.Count(),
                    Employees = g.Select(e => new { e.Name, e.Salary }).ToList()
                })
                .OrderBy(x => x.Department)
                .ThenBy(x => x.City)
                .ToList();
            return Ok(grouped);
        }

        // LINQ Example 5: Aggregate - Calculate total payroll
        [HttpGet("total-payroll")]
        public IActionResult GetTotalPayroll()
        {
            var totalPayroll = Employees.Aggregate(0m, (total, emp) => total + emp.Salary);
            var formattedPayroll = Employees
                .Select(e => e.Salary)
                .Aggregate((total, salary) => total + salary);
            
            return Ok(new
            {
                TotalPayroll = totalPayroll,
                EmployeeCount = Employees.Count,
                AverageSalary = totalPayroll / Employees.Count
            });
        }

        // LINQ Example 6: OfType and Cast (with object list simulation)
        [HttpGet("by-city")]
        public IActionResult GetByCity([FromQuery] string city = "New York")
        {
            var employeesInCity = Employees
                .Where(e => e.City.Equals(city, StringComparison.OrdinalIgnoreCase))
                .Select(e => new
                {
                    e.Name,
                    e.Department,
                    e.Salary,
                    YearsOfService = (DateTime.Now - e.JoinDate).Days / 365
                })
                .ToList();
            return Ok(employeesInCity);
        }

        // LINQ Example 7: ToLookup - Create lookup table
        [HttpGet("lookup-by-department")]
        public IActionResult GetLookupByDepartment()
        {
            var lookup = Employees.ToLookup(e => e.Department);
            var result = lookup.Select(g => new
            {
                Department = g.Key,
                Employees = g.Select(e => new { e.Name, e.Salary }).ToList()
            }).ToList();
            return Ok(result);
        }

        // LINQ Example 8: Zip - Combine two sequences
        [HttpGet("with-rankings")]
        public IActionResult GetWithRankings()
        {
            var sortedBySalary = Employees.OrderByDescending(e => e.Salary).ToList();
            var rankings = Enumerable.Range(1, sortedBySalary.Count);
            
            var rankedEmployees = sortedBySalary.Zip(rankings, (emp, rank) => new
            {
                Rank = rank,
                emp.Name,
                emp.Department,
                emp.Salary
            }).ToList();
            
            return Ok(rankedEmployees);
        }

        // LINQ Example 9: SkipWhile and TakeWhile
        [HttpGet("salary-range")]
        public IActionResult GetSalaryRange([FromQuery] decimal minSalary = 70000, [FromQuery] decimal maxSalary = 85000)
        {
            var sortedEmployees = Employees
                .OrderBy(e => e.Salary)
                .SkipWhile(e => e.Salary < minSalary)
                .TakeWhile(e => e.Salary <= maxSalary)
                .ToList();
            
            return Ok(sortedEmployees);
        }

        // LINQ Example 10: Set operations - Intersect, Union, Except
        [HttpGet("it-or-finance")]
        public IActionResult GetITOrFinance()
        {
            var itDept = Employees.Where(e => e.Department == "IT");
            var financeDept = Employees.Where(e => e.Department == "Finance");
            var highEarners = Employees.Where(e => e.Salary > 80000);
            
            var itOrFinance = itDept.Union(financeDept).OrderBy(e => e.Name).ToList();
            var itHighEarners = itDept.Intersect(highEarners).ToList();
            
            return Ok(new
            {
                ITOrFinance = itOrFinance.Select(e => new { e.Name, e.Department, e.Salary }),
                ITHighEarners = itHighEarners.Select(e => new { e.Name, e.Salary })
            });
        }

        // LINQ Example 11: DefaultIfEmpty - Handle empty sequences
        [HttpGet("department-stats/{department}")]
        public IActionResult GetDepartmentStats(string department)
        {
            var deptEmployees = Employees.Where(e => e.Department.Equals(department, StringComparison.OrdinalIgnoreCase));
            
            var stats = deptEmployees
                .DefaultIfEmpty()
                .Select(e => e != null ? new
                {
                    Department = department,
                    HasEmployees = true,
                    Count = deptEmployees.Count(),
                    AverageSalary = deptEmployees.Average(x => x.Salary),
                    TotalSalary = deptEmployees.Sum(x => x.Salary)
                } : new
                {
                    Department = department,
                    HasEmployees = false,
                    Count = 0,
                    AverageSalary = 0m,
                    TotalSalary = 0m
                })
                .First();
            
            return Ok(stats);
        }

        // LINQ Example 12: Let clause equivalent - using intermediate results
        [HttpGet("bonus-calculations")]
        public IActionResult GetBonusCalculations()
        {
            var bonusCalculations = Employees
                .Select(e => new
                {
                    e.Name,
                    e.Department,
                    e.Salary,
                    YearsOfService = (DateTime.Now - e.JoinDate).Days / 365.0,
                    BonusPercentage = (DateTime.Now - e.JoinDate).Days / 365 >= 5 ? 0.10m : 0.05m
                })
                .Select(e => new
                {
                    e.Name,
                    e.Department,
                    e.Salary,
                    YearsOfService = Math.Round(e.YearsOfService, 1),
                    e.BonusPercentage,
                    BonusAmount = Math.Round(e.Salary * e.BonusPercentage, 2),
                    TotalCompensation = Math.Round(e.Salary + (e.Salary * e.BonusPercentage), 2)
                })
                .OrderByDescending(e => e.TotalCompensation)
                .ToList();
            
            return Ok(bonusCalculations);
        }
    }
}
