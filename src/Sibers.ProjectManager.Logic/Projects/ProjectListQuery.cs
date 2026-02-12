namespace Sibers.ProjectManager.Logic.Projects;

public sealed record ProjectListQuery(
    string? Search,
    DateTime? StartDateFrom,
    DateTime? StartDateTo,
    int? PriorityFrom,
    int? PriorityTo,
    ProjectSortBy SortBy,
    bool SortDesc
);

