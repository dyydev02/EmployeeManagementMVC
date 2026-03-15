using FluentValidation;
using EmployeeManagement.Application.Interfaces;

namespace EmployeeManagement.Application.Features.Departments.Commands.CreateDepartment;

public class CreateDepartmentCommandValidator : AbstractValidator<CreateDepartmentCommand>
{
    private readonly IDepartmentRepository _departmentRepository;

    public CreateDepartmentCommandValidator(IDepartmentRepository departmentRepository)
    {
        _departmentRepository = departmentRepository;

        RuleFor(x => x.DepartmentName)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Department name is required.")
            .MaximumLength(100).WithMessage("Department name must not exceed 100 characters.")
            .MustAsync(BeUniqueName).WithMessage("Department name already exists.");
    }

    private async Task<bool> BeUniqueName(string departmentName, CancellationToken cancellationToken)
    {
        var department = await _departmentRepository.GetByNameAsync(departmentName);
        return department == null;
    }
}