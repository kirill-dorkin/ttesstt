using Sibers.ProjectManager.Data.Entities;

namespace Sibers.ProjectManager.Web.Models.Employees;

public sealed class EmployeeIndexViewModel
{
    public string? Search { get; set; }
    public IReadOnlyList<Employee> Employees { get; set; } = Array.Empty<Employee>();
}

