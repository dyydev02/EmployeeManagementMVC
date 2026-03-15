using EmployeeManagement.Application.Features.Employees.Commands;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Test.Common;
using FluentAssertions;
using Moq;
using Xunit;

namespace EmployeeManagement.Test.Employees;

public class CreateEmployeeTests
{
    private readonly Mock<IEmployeeRepository> _employeeRepoMock;
    private readonly Mock<IDepartmentRepository> _departmentRepoMock;
    private readonly List<Employee> _employees;
    private readonly List<Department> _departments;

    //convert string to datetime

    public CreateEmployeeTests()
    {
        _employeeRepoMock = new Mock<IEmployeeRepository>();
        _departmentRepoMock = new Mock<IDepartmentRepository>();
        _employees = TestDataFixture.GetEmployees();
        _departments = TestDataFixture.GetDepartments();
    }

   
   
    [Theory]
    [InlineData("Alice Johnson", "1995-05-15", 1, "Active")]
    [InlineData("", "1992-08-20", 2, "On Leave")]
    [InlineData("Diana Prince", "1998-12-25", 3, "")]
    [InlineData("Bob Wilson", "1988-03-10", 99, "Active")]
    public async Task CreateEmployee_ShouldHandleMultipleScenarios(string name, string dob, int deptId, string status)
    {
        // Parse string to DateTime
        var dayOfBirth = DateTime.Parse(dob);

        // Clone the list to avoid shared state between test cases
        var testEmployees = new List<Employee>(_employees);
        var initialCount = testEmployees.Count;
        var addedEmployee = (Employee?)null;

        _departmentRepoMock.Setup(x => x.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync((int departmentId) =>
            {
                return _departments.FirstOrDefault(d => d.Id == departmentId);
            });

        _employeeRepoMock.Setup(x => x.CreateAsync(It.IsAny<Employee>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Employee emp, CancellationToken ct) =>
            {
                testEmployees.Add(emp);
                addedEmployee = emp;
                bool isAdded = testEmployees.Contains(emp);
                return isAdded ? 1 : 0;
            });

        var handler = new CreateEmployeeCommand.Handler(_employeeRepoMock.Object, _departmentRepoMock.Object);
        var command = new CreateEmployeeCommand
        {
            EmployeeName = name,
            DayOfBirth = dayOfBirth,
            DepartmentId = deptId,
            Status = status,
        };

        // Act
        var response = await handler.Handle(command, CancellationToken.None);

        // Assert
        switch (name, dob, deptId, status) {
            case ("Alice Johnson", "1995-05-15", 1, "Active"):
                response.Status.Should().Be("Success");
                response.MessageText.Should().Contain("Employee created successfully");
                testEmployees.Count.Should().Be(initialCount + 1);
                break;
            case ("", "1992-08-20", 2, "On Leave"):
                response.Status.Should().Be("Error");
                response.MessageText.Should().Contain("Employee name is required");
                testEmployees.Count.Should().Be(initialCount);
                break;
            case ("Diana Prince", "1998-12-25", 3, ""):
                response.Status.Should().Be("Error");
                response.MessageText.Should().Contain("Status is required");
                testEmployees.Count.Should().Be(initialCount);
                break;
            case ("Bob Wilson", "1988-03-10", 99, "Active"):
                response.Status.Should().Be("Error");
                response.MessageText.Should().Contain("Department does not exist");
                testEmployees.Count.Should().Be(initialCount);
                break;
        }
    }

    [Fact]
    public async Task CreateEmployee_ShouldReturnError_WhenNameIsEmpty()
    {
        // Arrange
        var employeeName = "";
        var dayOfBirth = new DateTime(1990, 1, 1);
        var departmentId = 1;
        var status = "Active";

        var handler = new CreateEmployeeCommand.Handler(_employeeRepoMock.Object, _departmentRepoMock.Object);
        var command = new CreateEmployeeCommand
        {
            EmployeeName = employeeName,
            DayOfBirth = dayOfBirth,
            DepartmentId = departmentId,
            Status = status
        };

        // Act
        var response = await handler.Handle(command, CancellationToken.None);

        // Assert
        response.Status.Should().Be("Error");
        response.MessageText.Should().Contain("Employee name is required");
    }

    [Fact]
    public async Task CreateEmployee_ShouldReturnError_WhenStatusIsEmpty()
    {
        // Arrange
        var employeeName = "John Doe";
        var dayOfBirth = new DateTime(1990, 1, 1);
        var departmentId = 1;
        var status = "";

        var handler = new CreateEmployeeCommand.Handler(_employeeRepoMock.Object, _departmentRepoMock.Object);
        var command = new CreateEmployeeCommand
        {
            EmployeeName = employeeName,
            DayOfBirth = dayOfBirth,
            DepartmentId = departmentId,
            Status = status
        };

        // Act
        var response = await handler.Handle(command, CancellationToken.None);

        // Assert
        response.Status.Should().Be("Error");
        response.MessageText.Should().Contain("Status is required");
    }

    [Fact]
    public async Task CreateEmployee_ShouldReturnError_WhenDepartmentNotFound()
    {
        // Arrange
        var employeeName = "Bob Wilson";
        var dayOfBirth = new DateTime(1988, 3, 10);
        var departmentId = 99;
        var status = "Active";

        _departmentRepoMock.Setup(x => x.GetByIdAsync(departmentId))
            .ReturnsAsync(_departments.FirstOrDefault(d => d.Id == departmentId));

        var handler = new CreateEmployeeCommand.Handler(_employeeRepoMock.Object, _departmentRepoMock.Object);
        var command = new CreateEmployeeCommand
        {
            EmployeeName = employeeName,
            DayOfBirth = dayOfBirth,
            DepartmentId = departmentId,
            Status = status
        };

        // Act
        var response = await handler.Handle(command, CancellationToken.None);

        // Assert
        response.Status.Should().Be("Error");
        response.MessageText.Should().Contain("Department does not exist");
    }
}
