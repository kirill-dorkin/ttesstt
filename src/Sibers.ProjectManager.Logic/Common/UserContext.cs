namespace Sibers.ProjectManager.Logic.Common;

public sealed record UserContext(
    string UserId,
    int? EmployeeId,
    bool IsAdmin,
    bool IsProjectManager,
    bool IsEmployee);
