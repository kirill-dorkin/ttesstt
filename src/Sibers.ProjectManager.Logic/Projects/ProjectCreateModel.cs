namespace Sibers.ProjectManager.Logic.Projects;

public sealed record ProjectCreateModel(
    string Name,
    DateTime StartDate,
    DateTime? EndDate,
    int Priority
);

