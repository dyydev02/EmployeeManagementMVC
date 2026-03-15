using EmployeeManagement.Domain.Entities;
using System;
using System.Linq;

namespace EmployeeManagement.Infrastructure.Persistence
{
    public static class DbInitializer
    {
        public static void Initialize(AppDbContext context)
        {
            context.Database.EnsureCreated();

            if (context.Departments.Any())
            {
                return; // DB has been seeded
            }

            var departments = new Department[]
            {
                new Department { DepartmentName = "Human Resources" },
                new Department { DepartmentName = "Development" },
                new Department { DepartmentName = "Marketing" },
                new Department { DepartmentName = "Sales" },
                new Department { DepartmentName = "Finance" },
                new Department { DepartmentName = "Legal" },
                new Department { DepartmentName = "IT Support" },
                new Department { DepartmentName = "Customer Service" },
                new Department { DepartmentName = "R&D" },
                new Department { DepartmentName = "Operations" }
            };

            foreach (var d in departments)
            {
                context.Departments.Add(d);
            }
            context.SaveChanges();

            var random = new Random();
            var statusOptions = new[] { "Active", "On Leave", "Resigned" };
            var names = new[] { "John Doe", "Jane Smith", "Michael Johnson", "Emma Brown", "William Davis", "Olivia Garcia", "James Miller", "Sophia Martinez", "Robert Wilson", "Isabella Anderson", "David Thomas", "Mia Taylor", "Joseph Moore", "Charlotte Moore", "Christopher Jackson", "Amelia Martin", "Andrew Lee", "Evelyn Perez", "Daniel White", "Abigail Thompson" };

            var depIds = context.Departments.Select(d => d.Id).ToList();

            foreach (var name in names)
            {
                context.Employees.Add(new Employee
                {
                    EmployeeName = name,
                    DayOfBirth = DateTime.Now.AddYears(-random.Next(20, 50)).AddDays(-random.Next(0, 365)),
                    DepartmentId = depIds[random.Next(depIds.Count)],
                    Status = statusOptions[random.Next(statusOptions.Length)]
                });
            }
            context.SaveChanges();
        }
    }
}
