using Sibers.ProjectManager.Data.Entities;
using Sibers.ProjectManager.Logic.Common;

namespace Sibers.ProjectManager.Logic.Tasks;

public interface IProjectTaskService
{
    Task<IReadOnlyList<ProjectTask>> ListAsync(ProjectTaskListQuery query, UserContext user, CancellationToken cancellationToken);
    Task<ProjectTask?> GetByIdAsync(int taskId, CancellationToken cancellationToken);

    Task<Result<ProjectTask>> CreateAsync(ProjectTaskCreateModel model, CancellationToken cancellationToken);
    Task<Result> UpdateAsync(int taskId, ProjectTaskUpdateModel model, CancellationToken cancellationToken);
    Task<Result> DeleteAsync(int taskId, CancellationToken cancellationToken);
}

