using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Sibers.ProjectManager.Data.Entities;
using Sibers.ProjectManager.Logic.Common;
using Sibers.ProjectManager.Logic.Documents;
using Sibers.ProjectManager.Logic.Projects;
using Sibers.ProjectManager.Web.Models.Projects.Wizard;

namespace Sibers.ProjectManager.Web.Controllers;

[Authorize]
public sealed class ProjectWizardController : BaseController
{
    private readonly IProjectService _projects;
    private readonly IProjectDocumentService _documents;
    private readonly UserManager<ApplicationUser> _userManager;

    public ProjectWizardController(
        IProjectService projects,
        IProjectDocumentService documents,
        UserManager<ApplicationUser> userManager)
    {
        _projects = projects;
        _documents = documents;
        _userManager = userManager;
    }

    [HttpGet]
    [Authorize(Roles = Roles.Admin)]
    public IActionResult Step1()
    {
        return View(new ProjectWizardStep1ViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Step1(ProjectWizardStep1ViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _projects.CreateAsync(new ProjectCreateModel(
            model.Name,
            model.StartDate,
            model.EndDate,
            model.Priority
        ), cancellationToken);

        if (!result.IsSuccess || result.Value is null)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Unable to create project.");
            return View(model);
        }

        return RedirectToAction(nameof(Step2), new { id = result.Value.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Step2(int id, CancellationToken cancellationToken)
    {
        var user = await GetUserContextAsync(_userManager);
        var project = await _projects.GetForDetailsAsync(id, cancellationToken);
        if (project is null) return NotFound();

        if (!user.IsAdmin && project.ProjectManagerId != user.EmployeeId) return Forbid();

        ViewBag.ProjectName = project.Name;

        return View(new ProjectWizardStep2ViewModel
        {
            CustomerCompanyName = project.CustomerCompanyName,
            ExecutorCompanyName = project.ExecutorCompanyName,
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Step2(int id, ProjectWizardStep2ViewModel model, CancellationToken cancellationToken)
    {
        var user = await GetUserContextAsync(_userManager);
        var project = await _projects.GetForDetailsAsync(id, cancellationToken);
        if (project is null) return NotFound();

        if (!user.IsAdmin && project.ProjectManagerId != user.EmployeeId) return Forbid();

        if (!ModelState.IsValid)
        {
            ViewBag.ProjectName = project.Name;
            return View(model);
        }

        var result = await _projects.UpdateCompaniesAsync(id, new ProjectCompaniesUpdateModel(
            model.CustomerCompanyName ?? string.Empty,
            model.ExecutorCompanyName ?? string.Empty
        ), cancellationToken);

        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Unable to update project.");
            ViewBag.ProjectName = project.Name;
            return View(model);
        }

        return RedirectToAction(nameof(Step3), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Step3(int id, CancellationToken cancellationToken)
    {
        var user = await GetUserContextAsync(_userManager);
        var project = await _projects.GetForDetailsAsync(id, cancellationToken);
        if (project is null) return NotFound();

        // Step 3 is where PM is assigned. If not assigned yet, only Admin can do it.
        // If assigned, PM can also access it? Usually yes, to re-assign or just continue.
        if (!user.IsAdmin && project.ProjectManagerId != user.EmployeeId) return Forbid();

        ViewBag.ProjectName = project.Name;

        return View(new ProjectWizardStep3ViewModel
        {
            ProjectManagerEmployeeId = project.ProjectManagerId ?? 0,
            ProjectManagerLabel = project.ProjectManager != null
                ? $"{project.ProjectManager.LastName} {project.ProjectManager.FirstName}{(string.IsNullOrWhiteSpace(project.ProjectManager.MiddleName) ? string.Empty : $" {project.ProjectManager.MiddleName}")} ({project.ProjectManager.Email})"
                : null,
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Step3(int id, ProjectWizardStep3ViewModel model, CancellationToken cancellationToken)
    {
        var user = await GetUserContextAsync(_userManager);
        var project = await _projects.GetForDetailsAsync(id, cancellationToken);
        if (project is null) return NotFound();

        if (!user.IsAdmin && project.ProjectManagerId != user.EmployeeId) return Forbid();

        if (!ModelState.IsValid)
        {
            ViewBag.ProjectName = project.Name;
            return View(model);
        }

        var result = await _projects.SetProjectManagerAsync(id, model.ProjectManagerEmployeeId, cancellationToken);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Unable to set project manager.");
            ViewBag.ProjectName = project.Name;
            return View(model);
        }

        return RedirectToAction(nameof(Step4), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Step4(int id, CancellationToken cancellationToken)
    {
        var user = await GetUserContextAsync(_userManager);
        var project = await _projects.GetForDetailsAsync(id, cancellationToken);
        if (project is null) return NotFound();

        if (!user.IsAdmin && project.ProjectManagerId != user.EmployeeId) return Forbid();

        ViewBag.ProjectName = project.Name;
        ViewBag.SelectedExecutors = project.ProjectEmployees
            .Select(pe => pe.Employee)
            .OrderBy(e => e.LastName)
            .ThenBy(e => e.FirstName)
            .ToList();

        return View(new ProjectWizardStep4ViewModel
        {
            ExecutorEmployeeIds = project.ProjectEmployees.Select(pe => pe.EmployeeId).ToList(),
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Step4(int id, ProjectWizardStep4ViewModel model, CancellationToken cancellationToken)
    {
        var user = await GetUserContextAsync(_userManager);
        var project = await _projects.GetForDetailsAsync(id, cancellationToken);
        if (project is null) return NotFound();

        if (!user.IsAdmin && project.ProjectManagerId != user.EmployeeId) return Forbid();

        var result = await _projects.SetExecutorsAsync(id, model.ExecutorEmployeeIds, cancellationToken);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Unable to set executors.");
            ViewBag.ProjectName = project.Name;
            ViewBag.SelectedExecutors = project.ProjectEmployees.Select(pe => pe.Employee).ToList();

            return View(model);
        }

        return RedirectToAction(nameof(Step5), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Step5(int id, CancellationToken cancellationToken)
    {
        var user = await GetUserContextAsync(_userManager);
        var project = await _projects.GetForDetailsAsync(id, cancellationToken);
        if (project is null) return NotFound();

        if (!user.IsAdmin && project.ProjectManagerId != user.EmployeeId) return Forbid();

        ViewBag.ProjectName = project.Name;

        var docs = await _documents.ListByProjectAsync(id, cancellationToken);
        return View(new ProjectWizardStep5ViewModel
        {
            ProjectId = id,
            Documents = docs,
        });
    }
}
