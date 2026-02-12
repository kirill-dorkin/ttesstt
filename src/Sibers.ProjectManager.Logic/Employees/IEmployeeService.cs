using Sibers.ProjectManager.Data.Entities;
using Sibers.ProjectManager.Logic.Common;

namespace Sibers.ProjectManager.Logic.Employees;

public interface IEmployeeService
{
    Task<IReadOnlyList<Employee>> ListAsync(EmployeeListQuery query, CancellationToken cancellationToken);
    Task<IReadOnlyList<EmployeeLookupItem>> SearchAsync(string? term, int limit, CancellationToken cancellationToken);
    Task<Employee?> GetByIdAsync(int employeeId, CancellationToken cancellationToken);

    Task<Result<Employee>> CreateAsync(EmployeeCreateModel model, CancellationToken cancellationToken);
    Task<Result> UpdateAsync(int employeeId, EmployeeUpdateModel model, CancellationToken cancellationToken);
    Task<Result> DeleteAsync(int employeeId, CancellationToken cancellationToken);
}

