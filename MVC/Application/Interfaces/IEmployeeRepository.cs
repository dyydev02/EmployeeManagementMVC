using EmployeeManagement.Domain.Entities;

namespace EmployeeManagement.Application.Interfaces;

public interface IEmployeeRepository
{
    Task<List<Employee>> GetAllAsync();

    Task<Employee?> GetByIdAsync(int id);

    Task<List<Employee>> GetByDepartmentIdAsync(int departmentId);

    Task<int> CreateAsync(Employee employee, CancellationToken cancellationToken = default);

    Task<int> UpdateAsync(Employee employee, CancellationToken cancellationToken = default);

    Task<int> DeleteAsync(Employee employee, CancellationToken cancellationToken = default);
}