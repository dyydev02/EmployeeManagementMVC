using MediatR;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Infrastructure.Persistence;
using EmployeeManagement.Application.Common;
using EmployeeManagement.Application.Features.Departments.Commands.DeleteDepartment;

namespace EmployeeManagement.Application.Features.Departments.Commands;

public class DeleteDepartmentCommand : IRequest<BasicResponce>
{
    public int Id { get; set; }

    public DeleteDepartmentCommand(int id)
    {
        Id = id;
    }
    public class Handler
        : IRequestHandler<DeleteDepartmentCommand, BasicResponce>
    {
        private readonly IDepartmentRepository _repository;

        public Handler(IDepartmentRepository repository)
        {
            _repository = repository;
        }

        public async Task<BasicResponce> Handle(
            DeleteDepartmentCommand request,
            CancellationToken cancellationToken)
        {
            var validation = new DeleteDepartmentCommandValidator(_repository);
            var validationResult = await validation.ValidateAsync(request, cancellationToken);

            if(!validationResult.IsValid)
            {
                return new BasicResponce
                {
                    Status = "Error",
                    MessageText = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage))
                };
            }
            var department = await _repository.GetByIdAsync(request.Id);
            var result = await _repository.DeleteAsync(department, cancellationToken);
            if (result > 0)
                return new BasicResponce
                {
                    Status = "Success",
                    MessageText = "Department deleted successfully"
                };

            return new BasicResponce
            {
                Status = "Error",
                MessageText = "Failed to delete department"
            };
        }
    }
}