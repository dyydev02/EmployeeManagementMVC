using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Entities;
using FluentValidation;

namespace EmployeeManagement.Application.Features.Employees.Commands;

public class CreateEmployeeCommandValidator
    : AbstractValidator<CreateEmployeeCommand>
{
    private readonly IDepartmentRepository _departmentRepository;

    public CreateEmployeeCommandValidator(IDepartmentRepository departmentRepository)
    {
        _departmentRepository = departmentRepository;

        RuleFor(x => x.EmployeeName)
            .NotEmpty().WithMessage("Employee name is required.")
            .MaximumLength(100).WithMessage("Employee name must not exceed 100 characters.");

        RuleFor(x => x.DayOfBirth)
            .NotEmpty().WithMessage("Day of birth is required.")
            .LessThan(DateTime.Today).WithMessage("Day of birth must be in the past.")
            .GreaterThan(new DateTime(1900, 1, 1))
            .WithMessage("Day of birth is not valid.");

        RuleFor(x => x.DepartmentId)
            .GreaterThan(0)
            .WithMessage("DepartmentId must be greater than 0.")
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
}