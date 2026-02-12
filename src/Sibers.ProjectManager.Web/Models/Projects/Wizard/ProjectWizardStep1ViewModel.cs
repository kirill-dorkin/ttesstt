using System.ComponentModel.DataAnnotations;

namespace Sibers.ProjectManager.Web.Models.Projects.Wizard;

public sealed class ProjectWizardStep1ViewModel
{
    [Required]
    [MaxLength(200)]
    [Display(Name = "Project Name")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Start Date")]
    public DateTime StartDate { get; set; } = DateTime.Today;

    [DataType(DataType.Date)]
    [Display(Name = "End Date")]
    public DateTime? EndDate { get; set; }

    [Display(Name = "Priority")]
    public int Priority { get; set; }
}

