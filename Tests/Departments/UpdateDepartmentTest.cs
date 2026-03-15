using EmployeeManagement.Application.Features.Departments.Commands;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Test.Common;
using FluentAssertions;
using Moq;
using Xunit;

namespace EmployeeManagement.Test.Departments;

public class UpdateDepartmentTests
{
    private readonly Mock<IDepartmentRepository> _repoMock;
    private readonly List<Department> _departments;

    public UpdateDepartmentTests()
    {
        _repoMock = new Mock<IDepartmentRepository>();
        _departments = TestDataFixture.GetDepartments();
    }

    [Theory]
    [InlineData(1, "Information Technology")]
    [InlineData(2, "Human Resources")]
    [InlineData(3, "IT")]
    [InlineData(99, "Boston")]
    [InlineData(1, "")]
    public async Task UpdateDepartment_ShouldReturnSuccess_WhenDataIsValid(int departmentId, string newDepartmentName)
    {
        // Arrange
        //var departmentId = 1;
        //var newDepartmentName = "Information Technology";

        _repoMock.Setup(x => x.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync((int id) =>
            {
                return _departments.FirstOrDefault(d => d.Id == id);
            });

        _repoMock.Setup(x => x.GetByNameAsync(It.IsAny<string>()))
            .ReturnsAsync((string name) =>
            {
                return _departments.FirstOrDefault(d => d.DepartmentName == name);
            });

        _repoMock.Setup(x => x.UpdateAsync(It.IsAny<Department>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Department dept, CancellationToken ct) =>
            {
                var existing = _departments.FirstOrDefault(d => d.Id == dept.Id);
                if (existing != null)
                {
                    existing.DepartmentName = dept.DepartmentName;
                    return 1;
                }
                return 0;
            });

        var handler = new UpdateDepartmentCommand.Handler(_repoMock.Object);
        var command = new UpdateDepartmentCommand { Id = departmentId, DepartmentName = newDepartmentName };

        // Act
        var response = await handler.Handle(command, CancellationToken.None);

        switch( departmentId, newDepartmentName)
        {
            case (1, "Information Technology"):
                response.Status.Should().Be("Success");
                response.MessageText.Should().Contain("updated successfully");
                break;
            case (2, "Human Resources"):
                response.Status.Should().Be("Success");
                response.MessageText.Should().Contain("updated successfully");
                break;
            case (3, "IT"):
                response.Status.Should().Be("Error");
                response.MessageText.Should().Contain("Department name already exists");
                break;
            case (99, "Boston"):
                response.Status.Should().Be("Error");
                response.MessageText.Should().Contain("not found");
                break;
            case (1, ""):
                response.Status.Should().Be("Error");
                response.MessageText.Should().Contain("Department name is required");
                break;
        }

        // Assert
        //response.Status.Should().Be("Success");
        //response.MessageText.Should().Contain("updated successfully");
    }

    //[Fact]
    //public async Task UpdateDepartment_ShouldReturnError_WhenNameIsEmpty()
    //{
    //    // Arrange
    //    var departmentId = 1;
    //    var departmentName = "";

    //    var handler = new UpdateDepartmentCommand.Handler(_repoMock.Object);
    //    var command = new UpdateDepartmentCommand { Id = departmentId, DepartmentName = departmentName };

    //    // Act
    //    var response = await handler.Handle(command, CancellationToken.None);

    //    // Assert
    //    response.Status.Should().Be("Error");
    //    response.MessageText.Should().Contain("Department name is required");
    //}

    //[Fact]
    //public async Task UpdateDepartment_ShouldReturnError_WhenNameAlreadyExists()
    //{
    //    // Arrange
    //    var departmentId = 1;
    //    var departmentName = "Finance"; // Finance  Id=3

    //    _repoMock.Setup(x => x.GetByNameAsync(departmentName))
    //        .ReturnsAsync(_departments.FirstOrDefault(d => d.DepartmentName == departmentName));

    //    var handler = new UpdateDepartmentCommand.Handler(_repoMock.Object);
    //    var command = new UpdateDepartmentCommand { Id = departmentId, DepartmentName = departmentName };

    //    // Act
    //    var response = await handler.Handle(command, CancellationToken.None);

    //    // Assert
    //    response.Status.Should().Be("Error");
    //    response.MessageText.Should().Contain("Department name already exists");
    //}

    //[Fact]
    //public async Task UpdateDepartment_ShouldReturnSuccess_WhenUpdateSameName()
    //{
    //    // Arrange
    //    var departmentId = 1;
    //    var departmentName = "IT";

    //    _repoMock.Setup(x => x.GetByIdAsync(departmentId))
    //        .ReturnsAsync(_departments.FirstOrDefault(d => d.Id == departmentId));

    //    _repoMock.Setup(x => x.GetByNameAsync(departmentName))
    //        .ReturnsAsync(_departments.FirstOrDefault(d => d.DepartmentName == departmentName));

    //    _repoMock.Setup(x => x.UpdateAsync(It.IsAny<Department>(), It.IsAny<CancellationToken>()))
    //        .ReturnsAsync((Department dept, CancellationToken ct) =>
    //        {
    //            var existing = _departments.FirstOrDefault(d => d.Id == dept.Id);
    //            if (existing != null)
    //            {
    //                existing.DepartmentName = dept.DepartmentName;
    //                return 1;
    //            }
    //            return 0;
    //        });

    //    var handler = new UpdateDepartmentCommand.Handler(_repoMock.Object);
    //    var command = new UpdateDepartmentCommand { Id = departmentId, DepartmentName = departmentName };

    //    // Act
    //    var response = await handler.Handle(command, CancellationToken.None);

    //    // Assert
    //    response.Status.Should().Be("Success");
    //    response.MessageText.Should().Contain("updated successfully");
    //}

    //[Fact]
    //public async Task UpdateDepartment_ShouldReturnError_WhenDepartmentNotFound()
    //{
    //    // Arrange
    //    var departmentId = 99;
    //    var departmentName = "New Name";

    //    _repoMock.Setup(x => x.GetByIdAsync(departmentId))
    //        .ReturnsAsync(_departments.FirstOrDefault(d => d.Id == departmentId));

    //    var handler = new UpdateDepartmentCommand.Handler(_repoMock.Object);
    //    var command = new UpdateDepartmentCommand { Id = departmentId, DepartmentName = departmentName };

    //    // Act
    //    var response = await handler.Handle(command, CancellationToken.None);

    //    // Assert
    //    response.Status.Should().Be("Error");
    //    response.MessageText.Should().Contain("not found");
    //}
}
