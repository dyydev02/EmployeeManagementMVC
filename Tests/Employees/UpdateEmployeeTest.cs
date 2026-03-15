using EmployeeManagement.Application.Features.Employees.Commands;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Test.Common;
using FluentAssertions;
using Moq;
using Xunit;

namespace EmployeeManagement.Test.Employees
{
    public class UpdateEmployeeTests
    {
        private readonly Mock<IEmployeeRepository> _employeeRepoMock;
        private readonly Mock<IDepartmentRepository> _departmentRepoMock;
        private readonly List<Employee> _employees;
        private readonly List<Department> _departments;

        public UpdateEmployeeTests()
        {
            _employeeRepoMock = new Mock<IEmployeeRepository>();
            _departmentRepoMock = new Mock<IDepartmentRepository>();
            _employees = TestDataFixture.GetEmployees();
            _departments = TestDataFixture.GetDepartments();
        }

        [Theory]
        [InlineData(1, "Jane Doe Updated", "1992-03-20", 2, "On Leave")]
        [InlineData(2, "", "1985-07-15", 1, "Active")]
        [InlineData(3, "Bob Wilson", "2000-01-01", 99, "Active")]
        [InlineData(99, "Iron Man", "1990-01-01", 1, "Active")]
        [InlineData(1, "A very long name that exceeds the maximum allowed length of 100 characters for employee name field validation", "1990-01-01", 1, "Active")]
        [InlineData(1, "Future Employee", "2030-12-31", 1, "Active")]
        [InlineData(1, "Jane Doe", "1992-03-20", 1, "")]
        public async Task UpdateEmployee_ShouldHandleMultipleScenarios(int employeeId, string employeeName, string dayOfBirthString, int departmentId, string status)
        {
            var dayOfBirth = DateTime.Parse(dayOfBirthString);

            // Clone lists to avoid shared state
            var testEmployees = new List<Employee>(_employees);

            _employeeRepoMock.Setup(x => x.GetByIdAsync(It.IsAny<int>()))
                .ReturnsAsync((int empId) =>
                {
                    return testEmployees.FirstOrDefault(e => e.Id == empId);
                });

            _departmentRepoMock.Setup(x => x.GetByIdAsync(It.IsAny<int>()))
                .ReturnsAsync((int depId) =>
                {
                    return _departments.FirstOrDefault(d => d.Id == depId);
                });

            _employeeRepoMock.Setup(x => x.UpdateAsync(It.IsAny<Employee>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Employee emp, CancellationToken ct) =>
                {
                    var existing = testEmployees.FirstOrDefault(e => e.Id == emp.Id);
                    if (existing != null)
                    {
                        existing.EmployeeName = emp.EmployeeName;
                        existing.DayOfBirth = emp.DayOfBirth;
                        existing.DepartmentId = emp.DepartmentId;
                        existing.Status = emp.Status;
                        return 1;
                    }
                    return 0;
                });

            var handler = new UpdateEmployeeCommand.Handler(_employeeRepoMock.Object, _departmentRepoMock.Object);
            var command = new UpdateEmployeeCommand
            {
                Id = employeeId,
                EmployeeName = employeeName,
                DayOfBirth = dayOfBirth,
                DepartmentId = departmentId,
                Status = status
            };

            // Act
            var response = await handler.Handle(command, CancellationToken.None);

            // Assert
            switch (employeeId, employeeName, dayOfBirthString, departmentId, status)
            {
                case (1, "Jane Doe Updated", "1992-03-20", 2, "On Leave"):
                    response.Status.Should().Be("Success");
                    response.MessageText.Should().Contain("Employee updated successfully");
                    var updated = testEmployees.FirstOrDefault(e => e.Id == employeeId);
                    updated.Should().NotBeNull();
                    updated!.EmployeeName.Should().Be(employeeName);
                    updated.Status.Should().Be(status);
                    break;
                    
                case (2, "", "1985-07-15", 1, "Active"):
                    response.Status.Should().Be("Error");
                    response.MessageText.Should().Contain("Employee name is required");
                    break;
                    
                case (3, "Bob Wilson", "2000-01-01", 99, "Active"):
                    response.Status.Should().Be("Error");
                    response.MessageText.Should().Contain("Department does not exist");
                    break;
                    
                case (99, "Iron Man", "1990-01-01", 1, "Active"):
                    response.Status.Should().Be("Error");
                    response.MessageText.Should().Contain("Employee does not exist");
                    break;
                    
                case (1, "A very long name that exceeds the maximum allowed length of 100 characters for employee name field validation", "1990-01-01", 1, "Active"):
                    response.Status.Should().Be("Error");
                    response.MessageText.Should().Contain("Employee name must not exceed 100 characters");
                    break;
                    
                case (1, "Future Employee", "2030-12-31", 1, "Active"):
                    response.Status.Should().Be("Error");
                    response.MessageText.Should().Contain("Day of birth must be in the past");
                    break;   
                case (1, "Jane Doe", "1992-03-20", 1, ""):
                    response.Status.Should().Be("Error");
                    response.MessageText.Should().Contain("Status is required");
                    break;
            }
        }
    }
}
