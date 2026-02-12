using Sibers.ProjectManager.Data.Entities;
using Sibers.ProjectManager.Logic.Common;

namespace Sibers.ProjectManager.Logic.Documents;

public interface IProjectDocumentService
{
    Task<IReadOnlyList<ProjectDocument>> ListByProjectAsync(int projectId, CancellationToken cancellationToken);
    Task<ProjectDocument?> GetByIdAsync(int documentId, CancellationToken cancellationToken);
    Task<Result<ProjectDocument>> AddAsync(ProjectDocumentCreateModel model, CancellationToken cancellationToken);
    Task<Result<ProjectDocument>> DeleteAsync(int documentId, CancellationToken cancellationToken);
}
