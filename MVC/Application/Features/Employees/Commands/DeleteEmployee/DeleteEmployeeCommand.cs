using MediatR;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Application.Common;

namespace EmployeeManagement.Application.Features.Employees.Commands;

public class DeleteEmployeeCommand : IRequest<BasicResponce>
{
    public int Id { get; set; }

    public DeleteEmployeeCommand(int id)
    {
        Id = id;
    }

    public class Handler : IRequestHandler<DeleteEmployeeCommand, BasicResponce>
    {
        private readonly IEmployeeRepository _employeeRepository;

        public Handler(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
           
        }

        public async Task<BasicResponce> Handle(
            DeleteEmployeeCommand request,
            CancellationToken cancellationToken)
        {
            var validation = new DeleteEmployeeCommandValidator(_employeeRepository);
            var validationResult = await validation.ValidateAsync(request, cancellationToken);

            if(!validationResult.IsValid)
            {
                return new BasicResponce
                {
                    Status = "Error",
                    MessageText = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage))
                };
            }

            var employee = await _employeeRepository.GetByIdAsync(request.Id);
            var result = await _employeeRepository.DeleteAsync(employee, cancellationToken);

            if (result > 0)
                return new BasicResponce
                {
                    Status = "Success",
                    MessageText = "Employee deleted successfully"
                };

            return new BasicResponce
            {
                Status = "Error",
                MessageText = "Failed to delete employee"
            };
        }
    }
}