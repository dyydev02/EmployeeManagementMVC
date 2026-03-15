using MediatR;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Dtos;
using EmployeeManagement.Application.Common;

namespace EmployeeManagement.Application.Features.Employees.Commands;

public class CreateEmployeeCommand : IRequest<BasicResponce>
{
    public string EmployeeName { get; set; } = string.Empty;
    public DateTime DayOfBirth { get; set; }
    public int DepartmentId { get; set; }
    public string Status { get; set; } = string.Empty;

    public class Handler : IRequestHandler<CreateEmployeeCommand, BasicResponce>
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IDepartmentRepository _departmentRepository;

        public Handler(
            IEmployeeRepository employeeRepository,
            IDepartmentRepository departmentRepository)
        {
            _employeeRepository = employeeRepository;
            _departmentRepository = departmentRepository;
        }

        public async Task<BasicResponce> Handle(
            CreateEmployeeCommand request,
            CancellationToken cancellationToken)
        {

            var validation = new CreateEmployeeCommandValidator(_departmentRepository);
            var validationResult = await validation.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                return new BasicResponce
                {
                    Status = "Error",
                    MessageText = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage))
                };
            }
            // Check business logic
            var department = await _departmentRepository.GetByIdAsync(request.DepartmentId);
            var employee = new Employee
            {
                EmployeeName = request.EmployeeName,
                DayOfBirth = request.DayOfBirth,
                DepartmentId = request.DepartmentId,
                Status = request.Status
            };
            var result = await _employeeRepository.CreateAsync(employee, cancellationToken);

            if (result > 0)
                return new BasicResponce
                {
                    Status = "Success",
                    MessageText = "Employee created successfully"
                };

            return new BasicResponce
            {
                Status = "Error",
                MessageText = "Failed to create employee"
            };
        }
    }
}