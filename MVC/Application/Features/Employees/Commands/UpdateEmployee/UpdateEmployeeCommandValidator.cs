using EmployeeManagement.Application.Interfaces;
using FluentValidation;

namespace EmployeeManagement.Application.Features.Employees.Commands;

public class UpdateEmployeeCommandValidator
    : AbstractValidator<UpdateEmployeeCommand>
{
    private readonly IDepartmentRepository _departmentRepository;
    private readonly IEmployeeRepository _employeeRepository;
    public UpdateEmployeeCommandValidator(IDepartmentRepository departmentRepository, IEmployeeRepository employeeRepository) 
    {

        _departmentRepository = departmentRepository;
        _employeeRepository = employeeRepository;
        RuleFor(x => x.Id)
               .NotEmpty()
               .WithMessage("Id is required.")
               .MustAsync(EmployeeExists)
               .WithMessage("Employee does not exist.");
        RuleFor(x => x.EmployeeName)
            .NotEmpty().WithMessage("Employee name is required.")
            .MaximumLength(100).WithMessage("Employee name must not exceed 100 characters.");

            RuleFor(x => x.DayOfBirth)
                .NotEmpty().WithMessage("Day of birth is required.")
                .LessThan(DateTime.Today).WithMessage("Day of birth must be in the past.")
                .GreaterThan(new DateTime(1900, 1, 1))
                .WithMessage("Day of birth is not valid.");

            RuleFor(x => x.DepartmentId)
                .MustAsync(DepartmentExists)
                .WithMessage("Department does not exist.");

            RuleFor(x => x.Status)
                .NotEmpty()
                .WithMessage("Status is required.");
           
    }

    private async Task<bool> DepartmentExists(int departmentId, CancellationToken cancellationToken)
    {
        var department = await _departmentRepository.GetByIdAsync(departmentId);
        return department != null;
    }

    private async Task<bool> EmployeeExists(int employeeId, CancellationToken cancellationToken)
    {
        var employee = await _employeeRepository.GetByIdAsync(employeeId);
        return employee != null;
    }

}