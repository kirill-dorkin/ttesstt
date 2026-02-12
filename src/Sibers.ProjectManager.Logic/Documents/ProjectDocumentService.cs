using Microsoft.EntityFrameworkCore;
using Sibers.ProjectManager.Data.Entities;
using Sibers.ProjectManager.Data.Persistence;
using Sibers.ProjectManager.Logic.Common;

namespace Sibers.ProjectManager.Logic.Documents;

public sealed class ProjectDocumentService : IProjectDocumentService
{
    private readonly AppDbContext _db;

    public ProjectDocumentService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<ProjectDocument>> ListByProjectAsync(int projectId, CancellationToken cancellationToken)
    {
        return await _db.ProjectDocuments
            .Where(d => d.ProjectId == projectId)
            .OrderByDescending(d => d.UploadedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public Task<ProjectDocument?> GetByIdAsync(int documentId, CancellationToken cancellationToken)
    {
        return _db.ProjectDocuments.AsNoTracking().FirstOrDefaultAsync(d => d.Id == documentId, cancellationToken);
    }

    public async Task<Result<ProjectDocument>> AddAsync(ProjectDocumentCreateModel model, CancellationToken cancellationToken)
    {
        var projectExists = await _db.Projects.AnyAsync(p => p.Id == model.ProjectId, cancellationToken);
        if (!projectExists)
        {
            return Result<ProjectDocument>.Failure("Project not found.");
        }

        var originalFileName = StringUtils.TrimToEmpty(model.OriginalFileName);
        var storedFileName = StringUtils.TrimToEmpty(model.StoredFileName);
        if (string.IsNullOrWhiteSpace(originalFileName) || string.IsNullOrWhiteSpace(storedFileName))
        {
            return Result<ProjectDocument>.Failure("Invalid file name.");
        }

        var doc = new ProjectDocument
        {
            ProjectId = model.ProjectId,
            OriginalFileName = originalFileName,
            StoredFileName = storedFileName,
            ContentType = StringUtils.TrimToNull(model.ContentType),
            SizeBytes = model.SizeBytes,
            UploadedAtUtc = DateTime.UtcNow,
        };

        _db.ProjectDocuments.Add(doc);
        await _db.SaveChangesAsync(cancellationToken);

        return Result<ProjectDocument>.Success(doc);
    }

    public async Task<Result<ProjectDocument>> DeleteAsync(int documentId, CancellationToken cancellationToken)
    {
        var doc = await _db.ProjectDocuments.FirstOrDefaultAsync(d => d.Id == documentId, cancellationToken);
        if (doc is null)
        {
            return Result<ProjectDocument>.Failure("Document not found.");
        }

        _db.ProjectDocuments.Remove(doc);
        await _db.SaveChangesAsync(cancellationToken);
        return Result<ProjectDocument>.Success(doc);
    }
}
