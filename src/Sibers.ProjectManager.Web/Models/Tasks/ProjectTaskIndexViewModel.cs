using System.ComponentModel.DataAnnotations;
using Sibers.ProjectManager.Data.Entities;
using Sibers.ProjectManager.Logic.Tasks;

namespace Sibers.ProjectManager.Web.Models.Tasks;

public sealed class ProjectTaskIndexViewModel
{
    public int? ProjectId { get; set; }

    [Display(Name = "Status")]
    public ProjectTaskStatus? Status { get; set; }

    public string? Search { get; set; }

    [Display(Name = "Priority From")]
    public int? PriorityFrom { get; set; }

    [Display(Name = "Priority To")]
    public int? PriorityTo { get; set; }

    [Display(Name = "Sort By")]
    public ProjectTaskSortBy SortBy { get; set; } = ProjectTaskSortBy.CreatedAt;

    [Display(Name = "Descending")]
    public bool SortDesc { get; set; } = true;

    public IReadOnlyList<ProjectTask> Items { get; set; } = Array.Empty<ProjectTask>();
}
