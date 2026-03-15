using EmployeeManagement.Domain.Entities;

namespace EmployeeManagement.Test.Common;

public static class TestDataFixture
{
    public static List<Department> GetDepartments() => new()
    {
        new Department { Id = 1, DepartmentName = "IT" },
        new Department { Id = 2, DepartmentName = "HR" },
        new Department { Id = 3, DepartmentName = "Finance" }
    };

    public static List<Employee> GetEmployees() => new()
    {
        new Employee 
        { 
            Id = 1, 
            EmployeeName = "John Doe", 
            DayOfBirth = new DateTime(1990, 1, 1), 
            DepartmentId = 1, 
            Status = "Active" 
        },
        new Employee 
        { 
            Id = 2, 
            EmployeeName = "Jane Smith", 
            DayOfBirth = new DateTime(1992, 2, 2), 
            DepartmentId = 2, 
            Status = "Active" 
        },
        new Employee 
        { 
            Id = 3, 
            EmployeeName = "Bob Wilson", 
            DayOfBirth = new DateTime(1988, 3, 3), 
            DepartmentId = 2, 
            Status = "On Leave" 
        }
    };
}
