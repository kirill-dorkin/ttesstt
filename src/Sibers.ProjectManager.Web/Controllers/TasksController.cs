using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Sibers.ProjectManager.Data.Entities;
using Sibers.ProjectManager.Logic.Common;
using Sibers.ProjectManager.Logic.Employees;
using Sibers.ProjectManager.Logic.Projects;
using Sibers.ProjectManager.Logic.Tasks;
using Sibers.ProjectManager.Web.Models.Tasks;

namespace Sibers.ProjectManager.Web.Controllers;

[Authorize]
public sealed class TasksController : BaseController
{
    private readonly IProjectTaskService _tasks;
    private readonly IProjectService _projects;
    private readonly IEmployeeService _employees;
    private readonly UserManager<ApplicationUser> _userManager;

    public TasksController(
        IProjectTaskService tasks,
        IProjectService projects,
        IEmployeeService employees,
        UserManager<ApplicationUser> userManager)
    {
        _tasks = tasks;
        _projects = projects;
        _employees = employees;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index(ProjectTaskIndexViewModel model, CancellationToken cancellationToken)
    {
        var user = await GetUserContextAsync(_userManager);
        var items = await _tasks.ListAsync(new ProjectTaskListQuery(
            model.ProjectId,
            model.Status,
            model.Search,
            model.PriorityFrom,
            model.PriorityTo,
            model.SortBy,
            model.SortDesc
        ), user, cancellationToken);

        model.Items = items;

        await PopulateProjectsAsync(user, cancellationToken);
        return View(model);
    }

    [HttpGet]
    [Authorize(Roles = Roles.Admin + "," + Roles.ProjectManager)]
    public async Task<IActionResult> Create(int? projectId, CancellationToken cancellationToken)
    {
        var user = await GetUserContextAsync(_userManager);
        await PopulateProjectsAsync(user, cancellationToken);
        await PopulateEmployeesAsync(cancellationToken);

        return View(new ProjectTaskEditViewModel
        {
            ProjectId = projectId ?? 0,
            Status = ProjectTaskStatus.ToDo,
            AuthorEmployeeId = user.EmployeeId ?? 0,
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Admin + "," + Roles.ProjectManager)]
    public async Task<IActionResult> Create(ProjectTaskEditViewModel model, CancellationToken cancellationToken)
    {
        var user = await GetUserContextAsync(_userManager);
        
        // If PM, check if they manage this project
        if (!user.IsAdmin && user.IsProjectManager)
        {
            var project = await _projects.GetForDetailsAsync(model.ProjectId, cancellationToken);
            if (project == null || project.ProjectManagerId != user.EmployeeId)
            {
                return Forbid();
            }
        }

        if (!ModelState.IsValid)
        {
            await PopulateProjectsAsync(user, cancellationToken);
            await PopulateEmployeesAsync(cancellationToken);
            return View(model);
        }

        var result = await _tasks.CreateAsync(new ProjectTaskCreateModel(
            model.ProjectId,
            model.Name,
            model.AuthorEmployeeId,
            model.ExecutorEmployeeId,
            model.Status,
            model.Comment,
            model.Priority
        ), cancellationToken);

        if (!result.IsSuccess || result.Value is null)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Unable to create task.");
            await PopulateProjectsAsync(user, cancellationToken);
            await PopulateEmployeesAsync(cancellationToken);
            return View(model);
        }

        return RedirectToAction(nameof(Index), new { projectId = model.ProjectId });
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var user = await GetUserContextAsync(_userManager);
        var task = await _tasks.GetByIdAsync(id, cancellationToken);
        if (task is null)
        {
            return NotFound();
        }

        // Access check
        if (!user.IsAdmin)
        {
            if (user.IsProjectManager && task.Project.ProjectManagerId != user.EmployeeId) return Forbid();
            if (user.IsEmployee && task.ExecutorEmployeeId != user.EmployeeId && task.AuthorEmployeeId != user.EmployeeId) return Forbid();
        }

        return View(task);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var user = await GetUserContextAsync(_userManager);
        var task = await _tasks.GetByIdAsync(id, cancellationToken);
        if (task is null)
        {
            return NotFound();
        }

        // Access check
        if (!user.IsAdmin)
        {
            if (user.IsProjectManager && task.Project.ProjectManagerId != user.EmployeeId) return Forbid();
            if (user.IsEmployee && task.ExecutorEmployeeId != user.EmployeeId) return Forbid();
        }

        await PopulateProjectsAsync(user, cancellationToken);
        await PopulateEmployeesAsync(cancellationToken);

        return View(new ProjectTaskEditViewModel
        {
            ProjectId = task.ProjectId,
            Name = task.Name,
            AuthorEmployeeId = task.AuthorEmployeeId,
            ExecutorEmployeeId = task.ExecutorEmployeeId,
            Status = task.Status,
            Comment = task.Comment,
            Priority = task.Priority,
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProjectTaskEditViewModel model, CancellationToken cancellationToken)
    {
        var user = await GetUserContextAsync(_userManager);
        var task = await _tasks.GetByIdAsync(id, cancellationToken);
        if (task is null) return NotFound();

        // Access check
        if (!user.IsAdmin)
        {
            if (user.IsProjectManager && task.Project.ProjectManagerId != user.EmployeeId) return Forbid();
            if (user.IsEmployee && task.ExecutorEmployeeId != user.EmployeeId) return Forbid();
        }

        if (user.IsEmployee && !user.IsAdmin && !user.IsProjectManager)
        {
            // Employee can only change status
            model.ProjectId = task.ProjectId;
            model.Name = task.Name;
            model.AuthorEmployeeId = task.AuthorEmployeeId;
            model.ExecutorEmployeeId = task.ExecutorEmployeeId;
            model.Priority = task.Priority;
            // Comment? Requirement says "change status", but maybe comment is okay? 
            // I'll stick to requirement strictly: only status.
            model.Comment = task.Comment;
        }

        if (!ModelState.IsValid)
        {
            await PopulateProjectsAsync(user, cancellationToken);
            await PopulateEmployeesAsync(cancellationToken);
            return View(model);
        }

        var result = await _tasks.UpdateAsync(id, new ProjectTaskUpdateModel(
            model.ProjectId,
            model.Name,
            model.AuthorEmployeeId,
            model.ExecutorEmployeeId,
            model.Status,
            model.Comment,
            model.Priority
        ), cancellationToken);

        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Unable to update task.");
            await PopulateProjectsAsync(user, cancellationToken);
            await PopulateEmployeesAsync(cancellationToken);
            return View(model);
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet]
    [Authorize(Roles = Roles.Admin + "," + Roles.ProjectManager)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var user = await GetUserContextAsync(_userManager);
        var task = await _tasks.GetByIdAsync(id, cancellationToken);
        if (task is null)
        {
            return NotFound();
        }

        if (!user.IsAdmin && task.Project.ProjectManagerId != user.EmployeeId)
        {
            return Forbid();
        }

        return View(task);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Admin + "," + Roles.ProjectManager)]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        var user = await GetUserContextAsync(_userManager);
        var task = await _tasks.GetByIdAsync(id, cancellationToken);
        if (task is null) return NotFound();

        if (!user.IsAdmin && task.Project.ProjectManagerId != user.EmployeeId)
        {
            return Forbid();
        }

        var result = await _tasks.DeleteAsync(id, cancellationToken);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Unable to delete task.");
            return View("Delete", task);
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateProjectsAsync(UserContext user, CancellationToken cancellationToken)
    {
        var projects = await _projects.ListAsync(new ProjectListQuery(
            null,
            null,
            null,
            null,
            null,
            ProjectSortBy.Name,
            false
        ), user, cancellationToken);

        ViewBag.Projects = projects.Select(p => new SelectListItem
        {
            Value = p.Id.ToString(),
            Text = p.Name,
        }).ToList();
    }

    private async Task PopulateEmployeesAsync(CancellationToken cancellationToken)
    {
        var employees = await _employees.ListAsync(new EmployeeListQuery(null), cancellationToken);
        ViewBag.Employees = employees.Select(e => new SelectListItem
        {
            Value = e.Id.ToString(),
            Text = $"{e.LastName} {e.FirstName}{(string.IsNullOrWhiteSpace(e.MiddleName) ? string.Empty : $" {e.MiddleName}")} ({e.Email})",
        }).ToList();
    }
}
