namespace Sibers.ProjectManager.Data.Entities;

public sealed class ProjectEmployee
{
    public int ProjectId { get; set; }
    public Project Project { get; set; } = null!;

    public int EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;
}

