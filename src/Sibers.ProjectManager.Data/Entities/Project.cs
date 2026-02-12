using System.ComponentModel.DataAnnotations;

namespace Sibers.ProjectManager.Data.Entities;

public sealed class Project
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? CustomerCompanyName { get; set; }

    [MaxLength(200)]
    public string? ExecutorCompanyName { get; set; }

    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }

    public int Priority { get; set; }

    public int? ProjectManagerId { get; set; }
    public Employee? ProjectManager { get; set; }

    public ICollection<ProjectEmployee> ProjectEmployees { get; set; } = new List<ProjectEmployee>();
    public ICollection<ProjectDocument> Documents { get; set; } = new List<ProjectDocument>();
    public ICollection<ProjectTask> Tasks { get; set; } = new List<ProjectTask>();
}

