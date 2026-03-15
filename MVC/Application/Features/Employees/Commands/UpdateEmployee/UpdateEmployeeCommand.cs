using MediatR;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Infrastructure.Persistence;
using EmployeeManagement.Application.Common;

namespace EmployeeManagement.Application.Features.Employees.Commands;

public class UpdateEmployeeCommand : IRequest<BasicResponce>
{
    public int Id { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public DateTime DayOfBirth { get; set; }
    public int DepartmentId { get; set; }

    public string Status { get; set; } = string.Empty;

    public class Handler : IRequestHandler<UpdateEmployeeCommand, BasicResponce>
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IDepartmentRepository _departmentRepository;

        public Handler(
            IEmployeeRepository employeeRepository,
            IDepartmentRepository departmentRepository
           )
        {
            _employeeRepository = employeeRepository;
            _departmentRepository = departmentRepository;
         
        }

        public async Task<BasicResponce> Handle(
     UpdateEmployeeCommand request,
     CancellationToken cancellationToken)
        {

            var validation = new UpdateEmployeeCommandValidator(_departmentRepository, _employeeRepository);
            var validationResult = await validation.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                return new BasicResponce
                {
                    Status = "Error",
                    MessageText = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage))
                };
            }

            var employee = await _employeeRepository.GetByIdAsync(request.Id);

            employee.EmployeeName = request.EmployeeName;
            employee.DayOfBirth = request.DayOfBirth;
            employee.DepartmentId = request.DepartmentId;
            employee.Status = request.Status;

            var result = await _employeeRepository.UpdateAsync(employee, cancellationToken);

            if (result > 0)
                return new BasicResponce
                {
                    Status = "Success",
                    MessageText = "Employee updated successfully"
                };

            return new BasicResponce
            {
                Status = "Error",
                MessageText = "Failed to update employee"
            };
        }
    }
}