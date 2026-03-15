using EmployeeManagement.Application.Interfaces;
using FluentValidation;
namespace EmployeeManagement.Application.Features.Departments.Commands.DeleteDepartment;

public class DeleteDepartmentCommandValidator
    : AbstractValidator<DeleteDepartmentCommand>
{
    private readonly IDepartmentRepository _departmentRepository;
    public DeleteDepartmentCommandValidator(
        IDepartmentRepository 
        departmentRepository
        )
    {
        _departmentRepository = departmentRepository;
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Department Id is required.")
            .GreaterThan(0)
            .WithMessage("Department Id must be greater than 0.");
        
            RuleFor(x => x.Id)
                .MustAsync(DepartmentExists)
                .WithMessage("Department does not exist.");
            RuleFor(x => x.Id)
                .MustAsync(DepartmentHasNoEmployees)
                .WithMessage("Department cannot be deleted because it has employees.");

    }

    // check if the department exists before deleting
        private async Task<bool> DepartmentExists(int departmentId, CancellationToken cancellationToken)
        {
            var department = await _departmentRepository.GetByIdAsync(departmentId);
            return department != null;
    }
    // check if the department has employees before deleting
        private async Task<bool> DepartmentHasNoEmployees(int departmentId, CancellationToken cancellationToken)
        {
            var employees = await _departmentRepository.GetByDepartmentIdAsync(departmentId);
            return employees == null || !employees.Any();
    }
}