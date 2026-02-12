namespace Sibers.ProjectManager.Logic.Employees;

public sealed record EmployeeCreateModel(
    string FirstName,
    string LastName,
    string? MiddleName,
    string Email
);

