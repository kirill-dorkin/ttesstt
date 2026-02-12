using Sibers.ProjectManager.Data.Entities;

namespace Sibers.ProjectManager.Web.Models.Projects.Wizard;

public sealed class ProjectWizardStep5ViewModel
{
    public int ProjectId { get; set; }
    public IReadOnlyList<ProjectDocument> Documents { get; set; } = Array.Empty<ProjectDocument>();
}

