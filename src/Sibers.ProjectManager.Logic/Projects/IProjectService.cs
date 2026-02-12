using Sibers.ProjectManager.Data.Entities;
using Sibers.ProjectManager.Logic.Common;

namespace Sibers.ProjectManager.Logic.Projects;

public interface IProjectService
{
    Task<IReadOnlyList<ProjectListItem>> ListAsync(ProjectListQuery query, UserContext user, CancellationToken cancellationToken);
    Task<Project?> GetForDetailsAsync(int projectId, CancellationToken cancellationToken);
    Task<Project?> GetForEditAsync(int projectId, CancellationToken cancellationToken);

    Task<Result<Project>> CreateAsync(ProjectCreateModel model, CancellationToken cancellationToken);
    Task<Result> UpdateCompaniesAsync(int projectId, ProjectCompaniesUpdateModel model, CancellationToken cancellationToken);
    Task<Result> SetProjectManagerAsync(int projectId, int projectManagerEmployeeId, CancellationToken cancellationToken);
    Task<Result> SetExecutorsAsync(int projectId, IReadOnlyCollection<int> executorEmployeeIds, CancellationToken cancellationToken);

    Task<Result> UpdateAsync(int projectId, ProjectUpdateModel model, CancellationToken cancellationToken);
    Task<Result> DeleteAsync(int projectId, CancellationToken cancellationToken);
}

