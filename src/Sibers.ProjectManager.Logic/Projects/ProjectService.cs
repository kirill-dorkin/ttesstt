using Microsoft.EntityFrameworkCore;
using Sibers.ProjectManager.Data.Entities;
using Sibers.ProjectManager.Data.Persistence;
using Sibers.ProjectManager.Logic.Common;

namespace Sibers.ProjectManager.Logic.Projects;

public sealed class ProjectService : IProjectService
{
    private readonly AppDbContext _db;

    public ProjectService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<ProjectListItem>> ListAsync(ProjectListQuery query, UserContext user, CancellationToken cancellationToken)
    {
        var search = StringUtils.TrimToNull(query.Search);

        IQueryable<Project> projectsQuery = _db.Projects.AsNoTracking()
            .Include(p => p.ProjectManager)
            .Include(p => p.ProjectEmployees);

        if (!user.IsAdmin)
        {
            if (user.IsProjectManager && user.EmployeeId.HasValue)
            {
                projectsQuery = projectsQuery.Where(p => p.ProjectManagerId == user.EmployeeId.Value);
            }
            else if (user.IsEmployee && user.EmployeeId.HasValue)
            {
                projectsQuery = projectsQuery.Where(p => p.ProjectEmployees.Any(pe => pe.EmployeeId == user.EmployeeId.Value));
            }
            else
            {
                return Array.Empty<ProjectListItem>();
            }
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            projectsQuery = projectsQuery.Where(p =>
                p.Name.Contains(search) ||
                (p.CustomerCompanyName != null && p.CustomerCompanyName.Contains(search)) ||
                (p.ExecutorCompanyName != null && p.ExecutorCompanyName.Contains(search)));
        }

        if (query.StartDateFrom is not null)
        {
            var from = query.StartDateFrom.Value.Date;
            projectsQuery = projectsQuery.Where(p => p.StartDate >= from);
        }

        if (query.StartDateTo is not null)
        {
            var to = query.StartDateTo.Value.Date;
            projectsQuery = projectsQuery.Where(p => p.StartDate <= to);
        }

        if (query.PriorityFrom is not null)
        {
            projectsQuery = projectsQuery.Where(p => p.Priority >= query.PriorityFrom.Value);
        }

        if (query.PriorityTo is not null)
        {
            projectsQuery = projectsQuery.Where(p => p.Priority <= query.PriorityTo.Value);
        }

        projectsQuery = ApplySort(projectsQuery, query.SortBy, query.SortDesc);

        return await projectsQuery
            .Select(p => new ProjectListItem(
                p.Id,
                p.Name,
                p.CustomerCompanyName,
                p.ExecutorCompanyName,
                p.StartDate,
                p.EndDate,
                p.Priority,
                p.ProjectManager != null
                    ? (p.ProjectManager.LastName + " " + p.ProjectManager.FirstName + (p.ProjectManager.MiddleName != null ? " " + p.ProjectManager.MiddleName : string.Empty)).Trim()
                    : null,
                p.ProjectEmployees.Count))
            .ToListAsync(cancellationToken);
    }

    public Task<Project?> GetForDetailsAsync(int projectId, CancellationToken cancellationToken)
    {
        return _db.Projects.AsNoTracking()
            .Include(p => p.ProjectManager)
            .Include(p => p.ProjectEmployees).ThenInclude(pe => pe.Employee)
            .Include(p => p.Documents)
            .Include(p => p.Tasks).ThenInclude(t => t.AuthorEmployee)
            .Include(p => p.Tasks).ThenInclude(t => t.ExecutorEmployee)
            .FirstOrDefaultAsync(p => p.Id == projectId, cancellationToken);
    }

    public Task<Project?> GetForEditAsync(int projectId, CancellationToken cancellationToken)
    {
        return _db.Projects.AsNoTracking()
            .Include(p => p.ProjectEmployees)
            .FirstOrDefaultAsync(p => p.Id == projectId, cancellationToken);
    }

    public async Task<Result<Project>> CreateAsync(ProjectCreateModel model, CancellationToken cancellationToken)
    {
        var name = StringUtils.TrimToEmpty(model.Name);
        if (string.IsNullOrWhiteSpace(name))
        {
            return Result<Project>.Failure("Project name is required.");
        }

        var startDate = model.StartDate.Date;
        var endDate = model.EndDate?.Date;

        if (endDate is not null && endDate < startDate)
        {
            return Result<Project>.Failure("End date must be greater than or equal to start date.");
        }

        var project = new Project
        {
            Name = name,
            StartDate = startDate,
            EndDate = endDate,
            Priority = model.Priority,
        };

        _db.Projects.Add(project);
        await _db.SaveChangesAsync(cancellationToken);

        return Result<Project>.Success(project);
    }

    public async Task<Result> UpdateCompaniesAsync(int projectId, ProjectCompaniesUpdateModel model, CancellationToken cancellationToken)
    {
        var project = await _db.Projects.FirstOrDefaultAsync(p => p.Id == projectId, cancellationToken);
        if (project is null)
        {
            return Result.Failure("Project not found.");
        }

        project.CustomerCompanyName = StringUtils.TrimToNull(model.CustomerCompanyName);
        project.ExecutorCompanyName = StringUtils.TrimToNull(model.ExecutorCompanyName);

        await _db.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> SetProjectManagerAsync(int projectId, int projectManagerEmployeeId, CancellationToken cancellationToken)
    {
        var project = await _db.Projects.FirstOrDefaultAsync(p => p.Id == projectId, cancellationToken);
        if (project is null)
        {
            return Result.Failure("Project not found.");
        }

        var employeeExists = await _db.Employees.AnyAsync(e => e.Id == projectManagerEmployeeId, cancellationToken);
        if (!employeeExists)
        {
            return Result.Failure("Project manager not found.");
        }

        project.ProjectManagerId = projectManagerEmployeeId;

        await _db.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> SetExecutorsAsync(int projectId, IReadOnlyCollection<int> executorEmployeeIds, CancellationToken cancellationToken)
    {
        var project = await _db.Projects
            .Include(p => p.ProjectEmployees)
            .FirstOrDefaultAsync(p => p.Id == projectId, cancellationToken);

        if (project is null)
        {
            return Result.Failure("Project not found.");
        }

        var ids = executorEmployeeIds
            .Where(id => id > 0)
            .Distinct()
            .ToArray();

        var existingEmployeeIds = await _db.Employees
            .Where(e => ids.Contains(e.Id))
            .Select(e => e.Id)
            .ToListAsync(cancellationToken);

        var missing = ids.Except(existingEmployeeIds).ToArray();
        if (missing.Length > 0)
        {
            return Result.Failure("One or more employees were not found.");
        }

        var current = project.ProjectEmployees.Select(x => x.EmployeeId).ToHashSet();

        // Remove
        foreach (var toRemove in project.ProjectEmployees.Where(pe => !ids.Contains(pe.EmployeeId)).ToList())
        {
            project.ProjectEmployees.Remove(toRemove);
        }

        // Add
        foreach (var employeeId in ids)
        {
            if (!current.Contains(employeeId))
            {
                project.ProjectEmployees.Add(new ProjectEmployee
                {
                    ProjectId = projectId,
                    EmployeeId = employeeId,
                });
            }
        }

        await _db.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> UpdateAsync(int projectId, ProjectUpdateModel model, CancellationToken cancellationToken)
    {
        var project = await _db.Projects
            .Include(p => p.ProjectEmployees)
            .FirstOrDefaultAsync(p => p.Id == projectId, cancellationToken);

        if (project is null)
        {
            return Result.Failure("Project not found.");
        }

        var name = StringUtils.TrimToEmpty(model.Name);
        if (string.IsNullOrWhiteSpace(name))
        {
            return Result.Failure("Project name is required.");
        }

        var startDate = model.StartDate.Date;
        var endDate = model.EndDate?.Date;

        if (endDate is not null && endDate < startDate)
        {
            return Result.Failure("End date must be greater than or equal to start date.");
        }

        if (model.ProjectManagerEmployeeId is not null)
        {
            var managerExists = await _db.Employees.AnyAsync(e => e.Id == model.ProjectManagerEmployeeId.Value, cancellationToken);
            if (!managerExists)
            {
                return Result.Failure("Project manager not found.");
            }
        }

        project.Name = name;
        project.StartDate = startDate;
        project.EndDate = endDate;
        project.Priority = model.Priority;
        project.CustomerCompanyName = StringUtils.TrimToNull(model.CustomerCompanyName);
        project.ExecutorCompanyName = StringUtils.TrimToNull(model.ExecutorCompanyName);
        project.ProjectManagerId = model.ProjectManagerEmployeeId;

        var setExecutorsResult = await SetExecutorsInternalAsync(project, model.ExecutorEmployeeIds, cancellationToken);
        if (!setExecutorsResult.IsSuccess)
        {
            return setExecutorsResult;
        }

        await _db.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> DeleteAsync(int projectId, CancellationToken cancellationToken)
    {
        var project = await _db.Projects.FirstOrDefaultAsync(p => p.Id == projectId, cancellationToken);
        if (project is null)
        {
            return Result.Failure("Project not found.");
        }

        _db.Projects.Remove(project);
        await _db.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    private static IQueryable<Project> ApplySort(IQueryable<Project> query, ProjectSortBy sortBy, bool desc)
    {
        return (sortBy, desc) switch
        {
            (ProjectSortBy.Name, false) => query.OrderBy(p => p.Name),
            (ProjectSortBy.Name, true) => query.OrderByDescending(p => p.Name),
            (ProjectSortBy.StartDate, false) => query.OrderBy(p => p.StartDate),
            (ProjectSortBy.StartDate, true) => query.OrderByDescending(p => p.StartDate),
            (ProjectSortBy.EndDate, false) => query.OrderBy(p => p.EndDate),
            (ProjectSortBy.EndDate, true) => query.OrderByDescending(p => p.EndDate),
            (ProjectSortBy.Priority, false) => query.OrderBy(p => p.Priority),
            (ProjectSortBy.Priority, true) => query.OrderByDescending(p => p.Priority),
            _ => query.OrderBy(p => p.Name),
        };
    }

    private async Task<Result> SetExecutorsInternalAsync(Project project, IReadOnlyCollection<int> executorEmployeeIds, CancellationToken cancellationToken)
    {
        var ids = executorEmployeeIds
            .Where(id => id > 0)
            .Distinct()
            .ToArray();

        var existingEmployeeIds = await _db.Employees
            .Where(e => ids.Contains(e.Id))
            .Select(e => e.Id)
            .ToListAsync(cancellationToken);

        var missing = ids.Except(existingEmployeeIds).ToArray();
        if (missing.Length > 0)
        {
            return Result.Failure("One or more employees were not found.");
        }

        foreach (var toRemove in project.ProjectEmployees.Where(pe => !ids.Contains(pe.EmployeeId)).ToList())
        {
            project.ProjectEmployees.Remove(toRemove);
        }

        var current = project.ProjectEmployees.Select(pe => pe.EmployeeId).ToHashSet();
        foreach (var employeeId in ids)
        {
            if (!current.Contains(employeeId))
            {
                project.ProjectEmployees.Add(new ProjectEmployee
                {
                    ProjectId = project.Id,
                    EmployeeId = employeeId,
                });
            }
        }

        return Result.Success();
    }
}
