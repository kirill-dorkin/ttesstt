using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sibers.ProjectManager.Logic.Common;
using Sibers.ProjectManager.Logic.Employees;
using Sibers.ProjectManager.Web.Models.Employees;

namespace Sibers.ProjectManager.Web.Controllers;

[Authorize(Roles = Roles.Admin + "," + Roles.ProjectManager)]
public sealed class EmployeesController : Controller
{
    private readonly IEmployeeService _employees;

    public EmployeesController(IEmployeeService employees)
    {
        _employees = employees;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? search, CancellationToken cancellationToken)
    {
        var employees = await _employees.ListAsync(new EmployeeListQuery(search), cancellationToken);
        return View(new EmployeeIndexViewModel
        {
            Search = search,
            Employees = employees,
        });
    }

    [HttpGet]
    [Authorize(Roles = Roles.Admin)]
    public IActionResult Create()
    {
        return View(new EmployeeEditViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Create(EmployeeEditViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _employees.CreateAsync(
            new EmployeeCreateModel(model.FirstName, model.LastName, model.MiddleName, model.Email),
            cancellationToken);

        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Unable to create employee.");
            return View(model);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var employee = await _employees.GetByIdAsync(id, cancellationToken);
        if (employee is null)
        {
            return NotFound();
        }

        return View(employee);
    }

    [HttpGet]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var employee = await _employees.GetByIdAsync(id, cancellationToken);
        if (employee is null)
        {
            return NotFound();
        }

        return View(new EmployeeEditViewModel
        {
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            MiddleName = employee.MiddleName,
            Email = employee.Email,
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Edit(int id, EmployeeEditViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _employees.UpdateAsync(
            id,
            new EmployeeUpdateModel(model.FirstName, model.LastName, model.MiddleName, model.Email),
            cancellationToken);

        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Unable to update employee.");
            return View(model);
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var employee = await _employees.GetByIdAsync(id, cancellationToken);
        if (employee is null)
        {
            return NotFound();
        }

        return View(employee);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        var result = await _employees.DeleteAsync(id, cancellationToken);
        if (!result.IsSuccess)
        {
            var employee = await _employees.GetByIdAsync(id, cancellationToken);
            if (employee is null)
            {
                return NotFound();
            }

            ModelState.AddModelError(string.Empty, result.Error ?? "Unable to delete employee.");
            return View("Delete", employee);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Produces("application/json")]
    public async Task<IActionResult> Search(string? term, int limit = 10, CancellationToken cancellationToken = default)
    {
        var items = await _employees.SearchAsync(term, limit, cancellationToken);
        return Json(items);
    }
}

