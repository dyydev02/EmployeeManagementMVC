using MediatR;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Dtos;
using EmployeeManagement.Application.Common;

namespace EmployeeManagement.Application.Features.Employees.Queries;

public class GetEmployeeByIdQuery : IRequest<QueryResultResponce<EmployeeDto>>
{
    public int Id { get; set; }

    public class Handler : IRequestHandler<GetEmployeeByIdQuery, QueryResultResponce<EmployeeDto>>
    {
        private readonly IEmployeeRepository _employeeRepository;

        public Handler(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public async Task<QueryResultResponce<EmployeeDto>> Handle(
            GetEmployeeByIdQuery request,
            CancellationToken cancellationToken)
        {
            var employee = await _employeeRepository.GetByIdAsync(request.Id);

            if (employee == null)
            {
                return QueryResultResponce<EmployeeDto>.NotFound(
                    $"Employee with Id {request.Id} not found");
            }

            return QueryResultResponce<EmployeeDto>.Success(new EmployeeDto
            {
                Id = employee.Id,
                EmployeeName = employee.EmployeeName,
                DayOfBirth = employee.DayOfBirth,
                DepartmentId = employee.DepartmentId,
                DepartmentName = employee.Department.DepartmentName,
                Status = employee.Status
            });
        }
    }
}