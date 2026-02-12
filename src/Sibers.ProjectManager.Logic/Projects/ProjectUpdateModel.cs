namespace Sibers.ProjectManager.Logic.Projects;

public sealed record ProjectUpdateModel(
    string Name,
    DateTime StartDate,
    DateTime? EndDate,
    int Priority,
    string CustomerCompanyName,
    string ExecutorCompanyName,
    int? ProjectManagerEmployeeId,
    IReadOnlyCollection<int> ExecutorEmployeeIds
);

