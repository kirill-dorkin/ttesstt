namespace Sibers.ProjectManager.Logic.Documents;

public sealed record ProjectDocumentCreateModel(
    int ProjectId,
    string OriginalFileName,
    string StoredFileName,
    string? ContentType,
    long SizeBytes
);

