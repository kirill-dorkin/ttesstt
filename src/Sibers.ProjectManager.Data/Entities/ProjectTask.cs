using System.ComponentModel.DataAnnotations;

namespace Sibers.ProjectManager.Data.Entities;

public sealed class ProjectTask
{
    public int Id { get; set; }

    public int ProjectId { get; set; }
    public Project Project { get; set; } = null!;

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    public int AuthorEmployeeId { get; set; }
    public Employee AuthorEmployee { get; set; } = null!;

    public int? ExecutorEmployeeId { get; set; }
    public Employee? ExecutorEmployee { get; set; }

    public ProjectTaskStatus Status { get; set; } = ProjectTaskStatus.ToDo;

    [MaxLength(2000)]
    public string? Comment { get; set; }

    public int Priority { get; set; }

    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
}
