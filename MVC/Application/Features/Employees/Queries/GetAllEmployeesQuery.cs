using MediatR;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Dtos;

namespace EmployeeManagement.Application.Features.Employees.Queries;

public class GetAllEmployeesQuery : IRequest<List<EmployeeDto>>
{
    public class Handler : IRequestHandler<GetAllEmployeesQuery, List<EmployeeDto>>
    {
        private readonly IEmployeeRepository _employeeRepository;

        public Handler(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public async Task<List<EmployeeDto>> Handle(
            GetAllEmployeesQuery request,
            CancellationToken cancellationToken)
        {
            var employees = await _employeeRepository.GetAllAsync();

            return employees.Select(e => new EmployeeDto
            {
                Id = e.Id,
                EmployeeName = e.EmployeeName,
                DayOfBirth = e.DayOfBirth,
                DepartmentId = e.DepartmentId,
                DepartmentName = e.Department?.DepartmentName,
                Status = e.Status
            }).ToList();
        }
    }
}