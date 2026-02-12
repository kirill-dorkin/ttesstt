using System.ComponentModel.DataAnnotations;
using Sibers.ProjectManager.Logic.Projects;

namespace Sibers.ProjectManager.Web.Models.Projects;

public sealed class ProjectIndexViewModel
{
    public string? Search { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Start From")]
    public DateTime? StartDateFrom { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Start To")]
    public DateTime? StartDateTo { get; set; }

    [Display(Name = "Priority From")]
    public int? PriorityFrom { get; set; }

    [Display(Name = "Priority To")]
    public int? PriorityTo { get; set; }

    [Display(Name = "Sort By")]
    public ProjectSortBy SortBy { get; set; } = ProjectSortBy.StartDate;

    [Display(Name = "Descending")]
    public bool SortDesc { get; set; }

    public IReadOnlyList<ProjectListItem> Items { get; set; } = Array.Empty<ProjectListItem>();
}

