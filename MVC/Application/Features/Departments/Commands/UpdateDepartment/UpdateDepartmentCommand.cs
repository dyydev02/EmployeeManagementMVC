using MediatR;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Infrastructure.Persistence;
using EmployeeManagement.Application.Common;
using EmployeeManagement.Application.Features.Departments.Commands.UpdateDepartment;

namespace EmployeeManagement.Application.Features.Departments.Commands;

public class UpdateDepartmentCommand : IRequest<BasicResponce>
{
    public int Id { get; set; }
    public string DepartmentName { get; set; } = string.Empty;

    public class Handler
        : IRequestHandler<UpdateDepartmentCommand, BasicResponce>
    {
        private readonly IDepartmentRepository _repository;
        public Handler(IDepartmentRepository repository)
        {
            _repository = repository;
      
        }

        public async Task<BasicResponce> Handle(
            UpdateDepartmentCommand request,
            CancellationToken cancellationToken)
        {

            var validation = new UpdateDepartmentCommandValidator(_repository);
            var validationResult = await validation.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                return new BasicResponce
                {
                    Status = "Error",
                    MessageText = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage))
                };
            }

            var department = await _repository.GetByIdAsync(request.Id);
            
            if (department == null)
            {
                return new BasicResponce
                {
                    Status = "Error",
                    MessageText = $"Department with Id {request.Id} not found"
                };
            }

            department.DepartmentName = request.DepartmentName;
            var result = await _repository.UpdateAsync(department, cancellationToken);

            if (result > 0)
                return new BasicResponce
                {
                    Status = "Success",
                    MessageText = $"Department with Id {request.Id} updated successfully"
                };
            return new BasicResponce
            {
                Status = "Error",
                MessageText = "Failed to update department"
            };
        }
    }
}