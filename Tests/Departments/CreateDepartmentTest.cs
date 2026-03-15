using EmployeeManagement.Application.Features.Departments.Commands.CreateDepartment;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Test.Common;
using FluentAssertions;
using Moq;
using Xunit;

namespace EmployeeManagement.Test.Departments;

public class CreateDepartmentTests
{
    private readonly Mock<IDepartmentRepository> _repoMock;
    private readonly List<Department> _departments;

    // tao 1 name dai 101 ky tu de test
    private const string LongDepartmentName = "A0123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789X"; // 101 characters
    
    public CreateDepartmentTests()
    {
        _repoMock = new Mock<IDepartmentRepository>();
        _departments = TestDataFixture.GetDepartments();
    }

    [Theory]
    [InlineData("Operations")]
    [InlineData("Human Resources")]
    [InlineData("HR")]
    [InlineData("")]
    [InlineData(LongDepartmentName)]
    public async Task CreateDepartment_ShouldReturnSuccess_WhenDepartmentNameIsValid(string departmentName)
    {
        // Arrange
        //var departmentName = "Operations";
        var initialCount = _departments.Count;
        var addedDepartment = (Department?)null;

        _repoMock.Setup(x => x.GetByNameAsync(It.IsAny<string>()))
            .ReturnsAsync((string name) =>
            {
                return _departments.FirstOrDefault(d => d.DepartmentName == name);
            });

        _repoMock.Setup(x => x.CreateAsync(It.IsAny<Department>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Department dept, CancellationToken ct) =>
            {
                _departments.Add(dept);
                addedDepartment = dept;
                bool isAdded = _departments.Contains(dept);
                return isAdded ? 1 : 0;
            });

        var handler = new CreateDepartmentCommand.Handler(_repoMock.Object);
        var command = new CreateDepartmentCommand { DepartmentName = departmentName };

        // Act
        var response = await handler.Handle(command, CancellationToken.None);

        switch (departmentName)
        {
            case "Operations":
                response.Status.Should().Be("Success");
                response.MessageText.Should().Be("Department created successfully");
                _departments.Count.Should().Be(initialCount + 1);
                break;
            case "Human Resources":
                response.Status.Should().Be("Success");
                response.MessageText.Should().Be("Department created successfully");
                _departments.Count.Should().Be(initialCount + 1);
                break;
            case "HR":
                response.Status.Should().Be("Error");
                response.MessageText.Should().Be("Department name already exists.");
                break;
            case "":
                response.Status.Should().Be("Error");
                response.MessageText.Should().Be("Department name is required.");
                break;
            case LongDepartmentName:
                response.Status.Should().Be("Error");
                response.MessageText.Should().Be("Department name must not exceed 100 characters.");
                break;
        }

    }


    //[Fact]
    //public async Task CreateDepartment_ShouldReturnError_WhenNameAlreadyExists()
    //{
    //    // Arrange
    //    var departmentName = "IT";

    //    _repoMock.Setup(x => x.GetByNameAsync(departmentName))
    //        .ReturnsAsync(_departments.FirstOrDefault(d => d.DepartmentName == departmentName));

    //    var handler = new CreateDepartmentCommand.Handler(_repoMock.Object);
    //    var command = new CreateDepartmentCommand { DepartmentName = departmentName };

    //    // Act
    //    var response = await handler.Handle(command, CancellationToken.None);

    //    // Assert
    //    response.Status.Should().Be("Error");
    //    response.MessageText.Should().Contain("Department name already exists");
    //}

    //[Fact]
    //public async Task CreateDepartment_ShouldReturnError_WhenNameIsEmpty()
    //{
    //    var departmentName = "";
    //    // Arrange

    //    //_repoMock.Setup(x => x.GetByNameAsync(departmentName))
    //    //    .ReturnsAsync(_departments.FirstOrDefault(d => d.DepartmentName == departmentName));
    //    var handler = new CreateDepartmentCommand.Handler(_repoMock.Object);
    //    var command = new CreateDepartmentCommand { DepartmentName = departmentName };

    //    // Act
    //    var response = await handler.Handle(command, CancellationToken.None);

    //    // Assert
    //    response.Status.Should().Be("Error");
    //    response.MessageText.Should().Be("Department name is required.");
    //}

    //[Fact]
    //public async Task CreateDepartment_ShouldReturnError_WhenNameExceeds100Characters()
    //{
    //    // Arrange
    //    var handler = new CreateDepartmentCommand.Handler(_repoMock.Object);
    //    var command = new CreateDepartmentCommand { DepartmentName = new string('A', 101) };

    //    // Act
    //    var response = await handler.Handle(command, CancellationToken.None);

    //    // Assert
    //    response.Status.Should().Be("Error");
    //    response.MessageText.Should().Be("Department name must not exceed 100 characters.");
    //}


}

