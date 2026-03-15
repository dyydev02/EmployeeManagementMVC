using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Dtos;

namespace EmployeeManagement.Application.Interfaces;

public interface IDepartmentRepository
{


    // Command methods - For write operations (return Entity for business logic)
    Task<List<Department>> GetAllAsync();
    Task<Department?> GetByIdAsync(int id);
    Task<Department?> GetByNameAsync(string departmentName);
    Task<List<Employee>> GetByDepartmentIdAsync(int departmentId);

    Task<int> CreateAsync(Department department, CancellationToken cancellationToken = default);
    Task<int> UpdateAsync(Department department, CancellationToken cancellationToken = default);
    Task<int> DeleteAsync(Department department, CancellationToken cancellationToken = default);
}