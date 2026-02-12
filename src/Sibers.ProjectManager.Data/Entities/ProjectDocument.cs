using System.ComponentModel.DataAnnotations;

namespace Sibers.ProjectManager.Data.Entities;

public sealed class ProjectDocument
{
    public int Id { get; set; }

    public int ProjectId { get; set; }
    public Project Project { get; set; } = null!;

    [Required]
    [MaxLength(255)]
    public string OriginalFileName { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    public string StoredFileName { get; set; } = string.Empty;

    [MaxLength(127)]
    public string? ContentType { get; set; }

    public long SizeBytes { get; set; }
    public DateTime UploadedAtUtc { get; set; }
}

