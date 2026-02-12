using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Sibers.ProjectManager.Data.Entities;
using Sibers.ProjectManager.Logic.Common;
using Sibers.ProjectManager.Logic.Employees;
using Sibers.ProjectManager.Logic.Projects;
using Sibers.ProjectManager.Web.Models.Projects;

namespace Sibers.ProjectManager.Web.Controllers;

[Authorize]
public sealed class ProjectsController : BaseController
{
    private readonly IProjectService _projects;
    private readonly IEmployeeService _employees;
    private readonly IWebHostEnvironment _env;
    private readonly UserManager<ApplicationUser> _userManager;

    public ProjectsController(
        IProjectService projects,
        IEmployeeService employees,
        IWebHostEnvironment env,
        UserManager<ApplicationUser> userManager)
    {
        _projects = projects;
        _employees = employees;
        _env = env;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index(ProjectIndexViewModel model, CancellationToken cancellationToken)
    {
        var user = await GetUserContextAsync(_userManager);
        var items = await _projects.ListAsync(new ProjectListQuery(
            model.Search,
            model.StartDateFrom,
            model.StartDateTo,
            model.PriorityFrom,
            model.PriorityTo,
            model.SortBy,
            model.SortDesc
        ), user, cancellationToken);

        model.Items = items;
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var user = await GetUserContextAsync(_userManager);
        var project = await _projects.GetForDetailsAsync(id, cancellationToken);
        if (project is null)
        {
            return NotFound();
        }

        if (!user.IsAdmin)
        {
            if (user.IsProjectManager && project.ProjectManagerId != user.EmployeeId) return Forbid();
            if (user.IsEmployee && !project.ProjectEmployees.Any(pe => pe.EmployeeId == user.EmployeeId)) return Forbid();
        }

        return View(project);
    }

    [HttpGet]
    [Authorize(Roles = Roles.Admin + "," + Roles.ProjectManager)]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var user = await GetUserContextAsync(_userManager);
        var project = await _projects.GetForEditAsync(id, cancellationToken);
        if (project is null)
        {
            return NotFound();
        }

        if (!user.IsAdmin && project.ProjectManagerId != user.EmployeeId)
        {
            return Forbid();
        }

        await PopulateEmployeeSelectListsAsync(cancellationToken);

        return View(new ProjectEditViewModel
        {
            Name = project.Name,
            CustomerCompanyName = project.CustomerCompanyName,
            ExecutorCompanyName = project.ExecutorCompanyName,
            StartDate = project.StartDate,
            EndDate = project.EndDate,
            Priority = project.Priority,
            ProjectManagerEmployeeId = project.ProjectManagerId,
            ExecutorEmployeeIds = project.ProjectEmployees.Select(pe => pe.EmployeeId).ToList(),
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Admin + "," + Roles.ProjectManager)]
    public async Task<IActionResult> Edit(int id, ProjectEditViewModel model, CancellationToken cancellationToken)
    {
        var user = await GetUserContextAsync(_userManager);
        var project = await _projects.GetForEditAsync(id, cancellationToken);
        if (project is null) return NotFound();

        if (!user.IsAdmin && project.ProjectManagerId != user.EmployeeId)
        {
            return Forbid();
        }

        if (!ModelState.IsValid)
        {
            await PopulateEmployeeSelectListsAsync(cancellationToken);
            return View(model);
        }

        var result = await _projects.UpdateAsync(id, new ProjectUpdateModel(
            model.Name,
            model.StartDate,
            model.EndDate,
            model.Priority,
            model.CustomerCompanyName ?? string.Empty,
            model.ExecutorCompanyName ?? string.Empty,
            model.ProjectManagerEmployeeId,
            model.ExecutorEmployeeIds
        ), cancellationToken);

        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Unable to update project.");
            await PopulateEmployeeSelectListsAsync(cancellationToken);
            return View(model);
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var project = await _projects.GetForDetailsAsync(id, cancellationToken);
        if (project is null)
        {
            return NotFound();
        }

        return View(project);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        var result = await _projects.DeleteAsync(id, cancellationToken);
        if (!result.IsSuccess)
        {
            var project = await _projects.GetForDetailsAsync(id, cancellationToken);
            if (project is null)
            {
                return NotFound();
            }

            ModelState.AddModelError(string.Empty, result.Error ?? "Unable to delete project.");
            return View("Delete", project);
        }

        var uploadsDir = Path.Combine(_env.ContentRootPath, "App_Data", "uploads", id.ToString());
        if (Directory.Exists(uploadsDir))
        {
            Directory.Delete(uploadsDir, recursive: true);
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateEmployeeSelectListsAsync(CancellationToken cancellationToken)
    {
        var employees = await _employees.ListAsync(new EmployeeListQuery(null), cancellationToken);
        ViewBag.Employees = employees
            .Select(e => new SelectListItem
            {
                Value = e.Id.ToString(),
                Text = $"{e.LastName} {e.FirstName}{(string.IsNullOrWhiteSpace(e.MiddleName) ? string.Empty : $" {e.MiddleName}")} ({e.Email})",
            })
            .ToList();
    }
}

