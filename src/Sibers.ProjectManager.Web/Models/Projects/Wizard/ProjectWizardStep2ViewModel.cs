using System.ComponentModel.DataAnnotations;

namespace Sibers.ProjectManager.Web.Models.Projects.Wizard;

public sealed class ProjectWizardStep2ViewModel
{
    [MaxLength(200)]
    [Display(Name = "Customer Company")]
    public string? CustomerCompanyName { get; set; }

    [MaxLength(200)]
    [Display(Name = "Executor Company")]
    public string? ExecutorCompanyName { get; set; }
}

