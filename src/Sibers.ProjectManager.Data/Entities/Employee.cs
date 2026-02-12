using System.ComponentModel.DataAnnotations;

namespace Sibers.ProjectManager.Data.Entities;

public sealed class Employee
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? MiddleName { get; set; }

    [Required]
    [MaxLength(320)]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    public ICollection<ProjectEmployee> ProjectEmployees { get; set; } = new List<ProjectEmployee>();
    public ICollection<Project> ManagedProjects { get; set; } = new List<Project>();
    public ICollection<ProjectTask> AuthoredTasks { get; set; } = new List<ProjectTask>();
    public ICollection<ProjectTask> ExecutingTasks { get; set; } = new List<ProjectTask>();
}

