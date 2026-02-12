using System.ComponentModel.DataAnnotations;

namespace Sibers.ProjectManager.Web.Models.Projects;

public sealed class ProjectEditViewModel
{
    [Required]
    [MaxLength(200)]
    [Display(Name = "Project Name")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Customer Company")]
    [MaxLength(200)]
    public string? CustomerCompanyName { get; set; }

    [Display(Name = "Executor Company")]
    [MaxLength(200)]
    public string? ExecutorCompanyName { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Start Date")]
    public DateTime StartDate { get; set; } = DateTime.Today;

    [DataType(DataType.Date)]
    [Display(Name = "End Date")]
    public DateTime? EndDate { get; set; }

    [Display(Name = "Priority")]
    public int Priority { get; set; }

    [Display(Name = "Project Manager")]
    public int? ProjectManagerEmployeeId { get; set; }

    [Display(Name = "Executors")]
    public List<int> ExecutorEmployeeIds { get; set; } = new();
}

