using Sibers.ProjectManager.Data.Entities;

namespace Sibers.ProjectManager.Logic.Tasks;

public sealed record ProjectTaskListQuery(
    int? ProjectId,
    ProjectTaskStatus? Status,
    string? Search,
    int? PriorityFrom,
    int? PriorityTo,
    ProjectTaskSortBy SortBy,
    bool SortDesc
);
