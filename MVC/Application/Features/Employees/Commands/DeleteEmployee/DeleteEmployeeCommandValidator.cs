using EmployeeManagement.Application.Interfaces;
using FluentValidation;

namespace EmployeeManagement.Application.Features.Employees.Commands;

public class DeleteEmployeeCommandValidator
    : AbstractValidator<DeleteEmployeeCommand>
{
    public readonly IEmployeeRepository _employeeRepository;

    public DeleteEmployeeCommandValidator( IEmployeeRepository employeeRepository)
    { 
        _employeeRepository = employeeRepository;
    
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("Id must be greater than 0.")
             .NotEmpty()
            .WithMessage("Id is required.")
             .MustAsync(EmployeeExists)
            .WithMessage("Employee does not exist.");
    }

    //check if employee exists
    private async Task<bool> EmployeeExists(int employeeId, CancellationToken cancellationToken)
    {
        var employee = await _employeeRepository.GetByIdAsync(employeeId);
        return employee != null;
    }
}