using System.ComponentModel.DataAnnotations;

namespace Sibers.ProjectManager.Web.Models.Projects.Wizard;

public sealed class ProjectWizardStep3ViewModel
{
    [Required]
    [Display(Name = "Project Manager")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a project manager.")]
    public int ProjectManagerEmployeeId { get; set; }

    // This is used only for display.
    public string? ProjectManagerLabel { get; set; }
}
