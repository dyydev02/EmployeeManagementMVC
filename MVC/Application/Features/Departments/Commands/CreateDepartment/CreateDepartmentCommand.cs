using MediatR;
using FluentValidation;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Dtos;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Infrastructure.Persistence;
using EmployeeManagement.Application.Features.Employees.Commands;
using EmployeeManagement.Application.Common;

namespace EmployeeManagement.Application.Features.Departments.Commands.CreateDepartment;

public class CreateDepartmentCommand : IRequest<BasicResponce>
{
    public string DepartmentName { get; set; } = string.Empty;

    // ===== Handler nằm trong Command =====
    public class Handler : IRequestHandler<CreateDepartmentCommand, BasicResponce>
    {
        private readonly IDepartmentRepository _repository;

        public Handler(IDepartmentRepository repository)
        {
            _repository = repository;
        }

        public async Task<BasicResponce> Handle(
            CreateDepartmentCommand request,
            CancellationToken cancellationToken)
        {
            // check validation result
            var validation = new CreateDepartmentCommandValidator(_repository);
            var validationResult = await validation.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                return new BasicResponce
                {
                    Status = "Error",
                    MessageText = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage))
                };

            }
            var department = new Department
            {
                DepartmentName = request.DepartmentName
            };

            var result = await _repository.CreateAsync(department, cancellationToken);

            if (result > 0)
            {
                return new BasicResponce
                {
                    Status = "Success",
                    MessageText = "Department created successfully"
                    
                };
            }
            return new BasicResponce
            {
                Status = "Error",
                MessageText = "Failed to create department"
            };
        }
       
    }
}