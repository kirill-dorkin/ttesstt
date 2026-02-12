using Microsoft.EntityFrameworkCore;
using Sibers.ProjectManager.Data.Entities;
using Sibers.ProjectManager.Data.Persistence;
using Sibers.ProjectManager.Logic.Common;

namespace Sibers.ProjectManager.Logic.Tasks;

public sealed class ProjectTaskService : IProjectTaskService
{
    private readonly AppDbContext _db;

    public ProjectTaskService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<ProjectTask>> ListAsync(ProjectTaskListQuery query, UserContext user, CancellationToken cancellationToken)
    {
        var search = StringUtils.TrimToNull(query.Search);

        IQueryable<ProjectTask> tasksQuery = _db.ProjectTasks.AsNoTracking()
            .Include(t => t.Project)
            .Include(t => t.AuthorEmployee)
            .Include(t => t.ExecutorEmployee);

        if (!user.IsAdmin)
        {
            if (user.IsProjectManager && user.EmployeeId.HasValue)
            {
                tasksQuery = tasksQuery.Where(t => t.Project.ProjectManagerId == user.EmployeeId.Value);
            }
            else if (user.IsEmployee && user.EmployeeId.HasValue)
            {
                tasksQuery = tasksQuery.Where(t => t.ExecutorEmployeeId == user.EmployeeId.Value || t.AuthorEmployeeId == user.EmployeeId.Value);
            }
            else
            {
                return Array.Empty<ProjectTask>();
            }
        }

        if (query.ProjectId is not null)
        {
            tasksQuery = tasksQuery.Where(t => t.ProjectId == query.ProjectId.Value);
        }

        if (query.Status is not null)
        {
            tasksQuery = tasksQuery.Where(t => t.Status == query.Status.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            tasksQuery = tasksQuery.Where(t =>
                t.Name.Contains(search) ||
                (t.Comment != null && t.Comment.Contains(search)));
        }

        if (query.PriorityFrom is not null)
        {
            tasksQuery = tasksQuery.Where(t => t.Priority >= query.PriorityFrom.Value);
        }

        if (query.PriorityTo is not null)
        {
            tasksQuery = tasksQuery.Where(t => t.Priority <= query.PriorityTo.Value);
        }

        tasksQuery = ApplySort(tasksQuery, query.SortBy, query.SortDesc);
        return await tasksQuery.ToListAsync(cancellationToken);
    }

    public Task<ProjectTask?> GetByIdAsync(int taskId, CancellationToken cancellationToken)
    {
        return _db.ProjectTasks.AsNoTracking()
            .Include(t => t.Project)
            .Include(t => t.AuthorEmployee)
            .Include(t => t.ExecutorEmployee)
            .FirstOrDefaultAsync(t => t.Id == taskId, cancellationToken);
    }

    public async Task<Result<ProjectTask>> CreateAsync(ProjectTaskCreateModel model, CancellationToken cancellationToken)
    {
        var projectExists = await _db.Projects.AnyAsync(p => p.Id == model.ProjectId, cancellationToken);
        if (!projectExists)
        {
            return Result<ProjectTask>.Failure("Project not found.");
        }

        var name = StringUtils.TrimToEmpty(model.Name);
        if (string.IsNullOrWhiteSpace(name))
        {
            return Result<ProjectTask>.Failure("Task name is required.");
        }

        var authorExists = await _db.Employees.AnyAsync(e => e.Id == model.AuthorEmployeeId, cancellationToken);
        if (!authorExists)
        {
            return Result<ProjectTask>.Failure("Author not found.");
        }

        if (model.ExecutorEmployeeId is not null)
        {
            var executorExists = await _db.Employees.AnyAsync(e => e.Id == model.ExecutorEmployeeId.Value, cancellationToken);
            if (!executorExists)
            {
                return Result<ProjectTask>.Failure("Executor not found.");
            }
        }

        var task = new ProjectTask
        {
            ProjectId = model.ProjectId,
            Name = name,
            AuthorEmployeeId = model.AuthorEmployeeId,
            ExecutorEmployeeId = model.ExecutorEmployeeId,
            Status = model.Status,
            Comment = StringUtils.TrimToNull(model.Comment),
            Priority = model.Priority,
            CreatedAtUtc = DateTime.UtcNow,
        };

        _db.ProjectTasks.Add(task);
        await _db.SaveChangesAsync(cancellationToken);

        return Result<ProjectTask>.Success(task);
    }

    public async Task<Result> UpdateAsync(int taskId, ProjectTaskUpdateModel model, CancellationToken cancellationToken)
    {
        var task = await _db.ProjectTasks.FirstOrDefaultAsync(t => t.Id == taskId, cancellationToken);
        if (task is null)
        {
            return Result.Failure("Task not found.");
        }

        var projectExists = await _db.Projects.AnyAsync(p => p.Id == model.ProjectId, cancellationToken);
        if (!projectExists)
        {
            return Result.Failure("Project not found.");
        }

        var name = StringUtils.TrimToEmpty(model.Name);
        if (string.IsNullOrWhiteSpace(name))
        {
            return Result.Failure("Task name is required.");
        }

        var authorExists = await _db.Employees.AnyAsync(e => e.Id == model.AuthorEmployeeId, cancellationToken);
        if (!authorExists)
        {
            return Result.Failure("Author not found.");
        }

        if (model.ExecutorEmployeeId is not null)
        {
            var executorExists = await _db.Employees.AnyAsync(e => e.Id == model.ExecutorEmployeeId.Value, cancellationToken);
            if (!executorExists)
            {
                return Result.Failure("Executor not found.");
            }
        }

        task.ProjectId = model.ProjectId;
        task.Name = name;
        task.AuthorEmployeeId = model.AuthorEmployeeId;
        task.ExecutorEmployeeId = model.ExecutorEmployeeId;
        task.Status = model.Status;
        task.Comment = StringUtils.TrimToNull(model.Comment);
        task.Priority = model.Priority;
        task.UpdatedAtUtc = DateTime.UtcNow;

        await _db.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> DeleteAsync(int taskId, CancellationToken cancellationToken)
    {
        var task = await _db.ProjectTasks.FirstOrDefaultAsync(t => t.Id == taskId, cancellationToken);
        if (task is null)
        {
            return Result.Failure("Task not found.");
        }

        _db.ProjectTasks.Remove(task);
        await _db.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    private static IQueryable<ProjectTask> ApplySort(IQueryable<ProjectTask> query, ProjectTaskSortBy sortBy, bool desc)
    {
        return (sortBy, desc) switch
        {
            (ProjectTaskSortBy.Name, false) => query.OrderBy(t => t.Name),
            (ProjectTaskSortBy.Name, true) => query.OrderByDescending(t => t.Name),
            (ProjectTaskSortBy.Status, false) => query.OrderBy(t => t.Status),
            (ProjectTaskSortBy.Status, true) => query.OrderByDescending(t => t.Status),
            (ProjectTaskSortBy.Priority, false) => query.OrderBy(t => t.Priority),
            (ProjectTaskSortBy.Priority, true) => query.OrderByDescending(t => t.Priority),
            (ProjectTaskSortBy.CreatedAt, false) => query.OrderBy(t => t.CreatedAtUtc),
            (ProjectTaskSortBy.CreatedAt, true) => query.OrderByDescending(t => t.CreatedAtUtc),
            _ => query.OrderBy(t => t.CreatedAtUtc),
        };
    }
}
