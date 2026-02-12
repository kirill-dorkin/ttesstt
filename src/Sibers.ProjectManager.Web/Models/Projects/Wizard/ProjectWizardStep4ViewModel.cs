using System.ComponentModel.DataAnnotations;

namespace Sibers.ProjectManager.Web.Models.Projects.Wizard;

public sealed class ProjectWizardStep4ViewModel
{
    [Display(Name = "Executors")]
    public List<int> ExecutorEmployeeIds { get; set; } = new();
}

