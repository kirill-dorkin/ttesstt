using System.ComponentModel.DataAnnotations;
using Sibers.ProjectManager.Data.Entities;

namespace Sibers.ProjectManager.Web.Models.Tasks;

public sealed class ProjectTaskEditViewModel
{
    [Required]
    [Display(Name = "Project")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a project.")]
    public int ProjectId { get; set; }

    [Required]
    [MaxLength(200)]
    [Display(Name = "Task Name")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Author")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select an author.")]
    public int AuthorEmployeeId { get; set; }

    [Display(Name = "Executor")]
    public int? ExecutorEmployeeId { get; set; }

    [Display(Name = "Status")]
    public ProjectTaskStatus Status { get; set; } = ProjectTaskStatus.ToDo;

    [MaxLength(2000)]
    [Display(Name = "Comment")]
    public string? Comment { get; set; }

    [Display(Name = "Priority")]
    public int Priority { get; set; }
}
