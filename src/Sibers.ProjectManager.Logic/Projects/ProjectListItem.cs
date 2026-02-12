namespace Sibers.ProjectManager.Logic.Projects;

public sealed record ProjectListItem(
    int Id,
    string Name,
    string? CustomerCompanyName,
    string? ExecutorCompanyName,
    DateTime StartDate,
    DateTime? EndDate,
    int Priority,
    string? ProjectManagerFullName,
    int ExecutorsCount
);

