using Sibers.ProjectManager.Data.Entities;

namespace Sibers.ProjectManager.Logic.Tasks;

public sealed record ProjectTaskCreateModel(
    int ProjectId,
    string Name,
    int AuthorEmployeeId,
    int? ExecutorEmployeeId,
    ProjectTaskStatus Status,
    string? Comment,
    int Priority
);
