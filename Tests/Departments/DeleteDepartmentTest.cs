using EmployeeManagement.Application.Features.Departments.Commands;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Test.Common;
using FluentAssertions;
using Moq;
using System.Text.Json.Serialization;
using Xunit;

namespace EmployeeManagement.Test.Departments;

public class DeleteDepartmentTests
{
    private readonly Mock<IDepartmentRepository> _repoMock;
    private readonly List<Department> _departments;

    public DeleteDepartmentTests()
    {
        _repoMock = new Mock<IDepartmentRepository>();
        _departments = TestDataFixture.GetDepartments();
    }
    [Theory]
    [InlineData(3)]
    [InlineData(2)]
    [InlineData(4)]
    public async Task DeleteDepartment_ShouldReturnSuccess_WhenDepartmentHasNoEmployees(int departmentId)
    {
        // Arrange
        var initialCount = _departments.Count;

        _repoMock.Setup(x => x.GetByIdAsync(It.IsAny<int>()))
           .ReturnsAsync((int id) =>
           {
               return _departments.FirstOrDefault(d => d.Id == id);
           });

        _repoMock.Setup(x => x.GetByDepartmentIdAsync(It.IsAny<int>()))
            .ReturnsAsync((int id) =>
            {
                return TestDataFixture.GetEmployees().Where(e => e.DepartmentId == id).ToList();
            });

        _repoMock.Setup(x => x.DeleteAsync(It.IsAny<Department>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Department dept, CancellationToken ct) =>
            {
                bool isRemoved = _departments.Remove(dept);
                return isRemoved ? 1 : 0;
            });

        var handler = new DeleteDepartmentCommand.Handler(_repoMock.Object);

        // Act
        var response = await handler.Handle(new DeleteDepartmentCommand(departmentId), CancellationToken.None);

        switch (departmentId)
        {
            case 3:
                response.Status.Should().Be("Success");
                response.MessageText.Should().Contain("deleted successfully");
                _departments.Count.Should().Be(initialCount - 1);
                _departments.Should().NotContain(d => d.Id == departmentId);
                break;
            case 2:
                response.Status.Should().Be("Error");
                response.MessageText.Should().Contain("Department cannot be deleted because it has employees");
                _departments.Count.Should().Be(initialCount);
                break;
            case 4:
                response.Status.Should().Be("Error");
                response.MessageText.Should().Contain("Department does not exist");
                _departments.Count.Should().Be(initialCount);
                break;
        }
    }


    //[Fact]
    //public async Task DeleteDepartment_ShouldReturnError_WhenDepartmentNotFound()
    //{
    //    // Arrange
    //    var departmentId = 99;

    //    _repoMock.Setup(x => x.GetByIdAsync(departmentId))
    //        .ReturnsAsync(_departments.FirstOrDefault(d => d.Id == departmentId));

    //    var handler = new DeleteDepartmentCommand.Handler(_repoMock.Object);

    //    // Act
    //    var response = await handler.Handle(new DeleteDepartmentCommand(departmentId), CancellationToken.None);

    //    // Assert
    //    response.Status.Should().Be("Error");
    //    response.MessageText.Should().Contain("Department does not exist");
    //}

    //[Fact]
    //public async Task DeleteDepartment_ShouldReturnError_WhenDepartmentHasEmployees()
    //{
    //    // Arrange
    //    var departmentId = 1;

    //    _repoMock.Setup(x => x.GetByIdAsync(departmentId))
    //        .ReturnsAsync(_departments.FirstOrDefault(d => d.Id == departmentId));

    //    _repoMock.Setup(x => x.GetByDepartmentIdAsync(departmentId))
    //        .ReturnsAsync(TestDataFixture.GetEmployees().Where(e => e.DepartmentId == departmentId).ToList());

    //    var handler = new DeleteDepartmentCommand.Handler(_repoMock.Object);

    //    // Act
    //    var response = await handler.Handle(new DeleteDepartmentCommand(departmentId), CancellationToken.None);

    //    // Assert
    //    response.Status.Should().Be("Error");
    //    response.MessageText.Should().Contain("Department cannot be deleted because it has employees");
    //}
}

           
    