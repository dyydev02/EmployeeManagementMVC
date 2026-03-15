using EmployeeManagement.Application.Features.Employees.Commands;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Test.Common;
using FluentAssertions;
using Moq;
using Xunit;

namespace EmployeeManagement.Test.Employees
{
    public class DeleteEmployeeTests
    {
        private readonly Mock<IEmployeeRepository> _employeeRepoMock;
        private readonly List<Employee> _employees;

        public DeleteEmployeeTests()
        {
            _employeeRepoMock = new Mock<IEmployeeRepository>();
            _employees = TestDataFixture.GetEmployees();
        }

        [Theory]
        [InlineData(1)]
        [InlineData(-1)]
        [InlineData(99)]
        public async Task DeleteEmployee_ShouldHandleMultipleScenarios(int employeeId)
        {
            // Clone list to avoid shared state
            var testEmployees = new List<Employee>(_employees);
            var initialCount = testEmployees.Count;

            _employeeRepoMock.Setup(x => x.GetByIdAsync(It.IsAny<int>()))
                .ReturnsAsync((int empId) =>
                {
                    return testEmployees.FirstOrDefault(e => e.Id == empId);
                });

            _employeeRepoMock.Setup(x => x.DeleteAsync(It.IsAny<Employee>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Employee emp, CancellationToken ct) =>
                {
                    bool removed = testEmployees.Remove(emp);
                    return removed ? 1 : 0;
                });

            var handler = new DeleteEmployeeCommand.Handler(_employeeRepoMock.Object);
            var command = new DeleteEmployeeCommand(employeeId);

            // Act
            var response = await handler.Handle(command, CancellationToken.None);

            // Assert
            switch (employeeId)
            {
                case 1:
                    response.Status.Should().Be("Success");
                    response.MessageText.Should().Contain("deleted successfully");
                    testEmployees.Count.Should().Be(initialCount - 1);
                    testEmployees.Should().NotContain(e => e.Id == employeeId);
                    break;
                case -1:
                    response.Status.Should().Be("Error");
                    response.MessageText.Should().Contain("Id must be greater than 0.");
                    testEmployees.Count.Should().Be(initialCount);
                    break;
                case 99:
                    response.Status.Should().Be("Error");
                    response.MessageText.Should().Contain("Employee does not exist");
                    testEmployees.Count.Should().Be(initialCount);
                    break;
            }
        }
    }
}
