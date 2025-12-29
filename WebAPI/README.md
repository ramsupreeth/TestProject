# WebAPI - LINQ Examples

A comprehensive ASP.NET Core Web API demonstrating various LINQ query examples with multiple controllers and models.

## Features

### Models
- **Student** - Student information with GPA, major, courses
- **Course** - Course details
- **Employee** - Employee data with salary, department, city
- **Order & OrderItem** - Order and customer transaction data
- **Customer** - Customer information

### Controllers & LINQ Examples

#### 1. StudentsController (`/api/students`)
Demonstrates basic to intermediate LINQ operations:
- `GET /api/students/high-achievers` - Where clause filtering
- `GET /api/students/names-and-majors` - Select projections
- `GET /api/students/sorted-by-gpa` - OrderBy/OrderByDescending
- `GET /api/students/by-major` - GroupBy with aggregations
- `GET /api/students/with-courses` - Join operations
- `GET /api/students/by-name/{name}` - First/FirstOrDefault
- `GET /api/students/has-perfect-gpa` - Any operations
- `GET /api/students/all-passing` - All operations
- `GET /api/students/paginated` - Take and Skip
- `GET /api/students/statistics` - Count, Average, Max, Min
- `GET /api/students/unique-majors` - Distinct
- `GET /api/students/sorted-multi` - ThenBy multiple sorting

#### 2. EmployeesController (`/api/employees`)
Demonstrates advanced LINQ operations:
- `GET /api/employees/salary-by-department` - GroupBy with complex aggregations
- `GET /api/employees/senior-high-earners` - Multiple Where conditions
- `GET /api/employees/all-name-parts` - SelectMany flattening
- `GET /api/employees/by-department-and-city` - Composite key GroupBy
- `GET /api/employees/total-payroll` - Aggregate operations
- `GET /api/employees/by-city` - Filtering with calculations
- `GET /api/employees/lookup-by-department` - ToLookup
- `GET /api/employees/with-rankings` - Zip operations
- `GET /api/employees/salary-range` - SkipWhile/TakeWhile
- `GET /api/employees/it-or-finance` - Union/Intersect/Except
- `GET /api/employees/department-stats/{department}` - DefaultIfEmpty
- `GET /api/employees/bonus-calculations` - Complex transformations

#### 3. OrdersController (`/api/orders`)
Demonstrates complex real-world scenarios:
- `GET /api/orders/with-customers` - Join operations
- `GET /api/orders/customers-with-orders` - GroupJoin
- `GET /api/orders/all-items` - SelectMany with projections
- `GET /api/orders/product-sales-summary` - Complex GroupBy
- `GET /api/orders/by-month` - Date-based grouping
- `GET /api/orders/top-customers` - Top N queries
- `GET /api/orders/status-distribution` - Distribution analysis
- `GET /api/orders/city-analysis` - Multi-level aggregations
- `GET /api/orders/recent` - Complex filtering
- `GET /api/orders/dashboard-stats` - Dashboard aggregations

#### 4. LinqExamplesController (`/api/linqexamples`)
Demonstrates utility LINQ operations:
- `GET /api/linqexamples/sequences` - Range/Repeat
- `GET /api/linqexamples/sequence-comparison` - SequenceEqual
- `GET /api/linqexamples/word-operations` - Contains operations
- `GET /api/linqexamples/chunked-numbers` - Chunk partitioning
- `GET /api/linqexamples/reversed` - Reverse
- `GET /api/linqexamples/empty-handling` - Empty/DefaultIfEmpty
- `GET /api/linqexamples/math-operations` - Mathematical aggregations
- `GET /api/linqexamples/string-analysis` - String LINQ operations
- `GET /api/linqexamples/conditional-stats` - Conditional aggregations
- `GET /api/linqexamples/transformations` - Complex transformations
- `GET /api/linqexamples/set-operations` - Union/Intersect/Except
- `GET /api/linqexamples/fibonacci` - Fibonacci with LINQ

## Running the Application

### Using Visual Studio
1. Open the solution in Visual Studio
2. Press F5 or click Run
3. Browser will automatically open to Swagger UI at `https://localhost:7039` or `http://localhost:5202`

### Using .NET CLI
```bash
dotnet run --project WebAPI
```

Then navigate to:
- HTTPS: `https://localhost:7039`
- HTTP: `http://localhost:5202`

## Swagger UI

The application is configured with Swagger UI at the root URL. When you run the application:
- Swagger UI will be available at the root path (`/`)
- You can explore all API endpoints interactively
- Try out different endpoints with various query parameters
- View request/response models and schemas

## Technology Stack

- **.NET 10**
- **ASP.NET Core Web API**
- **Swashbuckle.AspNetCore 8.0.0** (Swagger/OpenAPI)
- **LINQ** (Language Integrated Query)

## Learning Objectives

This project demonstrates:
- ? Basic LINQ operations (Where, Select, OrderBy)
- ? Aggregation functions (Sum, Average, Count, Max, Min)
- ? Grouping and joining data
- ? Set operations (Union, Intersect, Except)
- ? Partitioning (Take, Skip, Chunk)
- ? Quantifiers (Any, All, Contains)
- ? Element operations (First, Last, Single)
- ? Generation operations (Range, Repeat, Empty)
- ? Conversion operations (ToList, ToArray, ToLookup)
- ? Complex real-world scenarios

## API Testing

Use Swagger UI for interactive testing, or use tools like:
- **Postman**
- **cURL**
- **HTTPie**
- **Thunder Client** (VS Code extension)

Example cURL:
```bash
curl -X GET "https://localhost:7039/api/students/high-achievers?minGpa=3.7"
```

## License

This is a demonstration project for learning LINQ with ASP.NET Core Web API.
