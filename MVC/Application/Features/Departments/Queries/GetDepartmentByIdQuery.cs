using MediatR;
using Microsoft.EntityFrameworkCore;
using EmployeeManagement.Domain.Dtos;
using EmployeeManagement.Infrastructure.Persistence;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Application.Common;

namespace EmployeeManagement.Application.Features.Departments.Queries;

public class GetDepartmentByIdQuery
    : IRequest<QueryResultResponce<DepartmentDto>>
{
    public int Id { get; set; }

    public GetDepartmentByIdQuery(int id)
    {
        Id = id;
    }

    public class Handler
        : IRequestHandler<GetDepartmentByIdQuery, QueryResultResponce<DepartmentDto>>
    {
        public readonly IDepartmentRepository _repository;

        public Handler(IDepartmentRepository repository)
        {
            _repository = repository;
        }

        public async Task<QueryResultResponce<DepartmentDto>> Handle(
            GetDepartmentByIdQuery request,
            CancellationToken cancellationToken)
        {
            var department = await _repository.GetByIdAsync(request.Id);

            if (department == null)
            {
                return QueryResultResponce<DepartmentDto>.NotFound(
                    $"Department with Id {request.Id} not found");
            }

            return QueryResultResponce<DepartmentDto>.Success(new DepartmentDto
            {
                Id = department.Id,
                DepartmentName = department.DepartmentName
            });
        }
    }
}