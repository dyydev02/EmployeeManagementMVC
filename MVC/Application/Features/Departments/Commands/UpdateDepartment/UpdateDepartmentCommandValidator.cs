using EmployeeManagement.Application.Interfaces;
using FluentValidation;

namespace EmployeeManagement.Application.Features.Departments.Commands.UpdateDepartment;

public class UpdateDepartmentCommandValidator
    : AbstractValidator<UpdateDepartmentCommand>
{
    private readonly IDepartmentRepository _departmentRepository;

    public UpdateDepartmentCommandValidator(IDepartmentRepository departmentRepository)
    {
        _departmentRepository = departmentRepository;

        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Id is required.");
        RuleFor(x => x.DepartmentName)
            .NotEmpty()
            .WithMessage("Department name is required.")
            .MaximumLength(100)
            .WithMessage("Department name must not exceed 100 characters.")
            .MustAsync(BeUniqueName)
            .WithMessage("Department name already exists.");
    }

    private async Task<bool> BeUniqueName(
        UpdateDepartmentCommand command,
        string departmentName,
        CancellationToken cancellationToken)
    {
        var department = await _departmentRepository.GetByNameAsync(departmentName);
        if (department == null)
            return true;
        return department.Id == command.Id;
    }
}