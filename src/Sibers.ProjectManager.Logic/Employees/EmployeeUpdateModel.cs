namespace Sibers.ProjectManager.Logic.Employees;

public sealed record EmployeeUpdateModel(
    string FirstName,
    string LastName,
    string? MiddleName,
    string Email
);

