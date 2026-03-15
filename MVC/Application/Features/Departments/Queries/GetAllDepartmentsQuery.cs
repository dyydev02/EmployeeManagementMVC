using EmployeeManagement.Application.Features.Employees.Queries;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Dtos;
using EmployeeManagement.Infrastructure.Persistence;
using EmployeeManagement.Infrastructure.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Application.Features.Departments.Queries;

public class GetAllDepartmentsQuery
    : IRequest<List<DepartmentDto>>
{
    public class Handler
        : IRequestHandler<GetAllDepartmentsQuery, List<DepartmentDto>>
    {
        public readonly IDepartmentRepository _repository;

        public Handler(IDepartmentRepository repository)
        {
            _repository = repository;
        }
        public async Task<List<DepartmentDto>> Handle(
            GetAllDepartmentsQuery request,
            CancellationToken cancellationToken)
        {
            var departments = await _repository.GetAllAsync();


            return departments.Select(d => new DepartmentDto
            {
                Id = d.Id,
                DepartmentName = d.DepartmentName
            }).ToList();
        }
    }
}