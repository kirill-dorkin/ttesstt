using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Sibers.ProjectManager.Data.Entities;
using Sibers.ProjectManager.Data.Persistence;
using Sibers.ProjectManager.Logic.Common;

namespace Sibers.ProjectManager.Logic.Employees;

public sealed class EmployeeService : IEmployeeService
{
    private static readonly EmailAddressAttribute EmailValidator = new();

    private readonly AppDbContext _db;

    public EmployeeService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<Employee>> ListAsync(EmployeeListQuery query, CancellationToken cancellationToken)
    {
        var search = StringUtils.TrimToNull(query.Search);

        var employeesQuery = _db.Employees.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            employeesQuery = employeesQuery.Where(e =>
                e.FirstName.Contains(search) ||
                e.LastName.Contains(search) ||
                (e.MiddleName != null && e.MiddleName.Contains(search)) ||
                e.Email.Contains(search));
        }

        return await employeesQuery
            .OrderBy(e => e.LastName)
            .ThenBy(e => e.FirstName)
            .ThenBy(e => e.MiddleName)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<EmployeeLookupItem>> SearchAsync(string? term, int limit, CancellationToken cancellationToken)
    {
        var search = StringUtils.TrimToNull(term);
        if (string.IsNullOrWhiteSpace(search))
        {
            return Array.Empty<EmployeeLookupItem>();
        }

        var safeLimit = Math.Clamp(limit, 1, 50);
        return await _db.Employees.AsNoTracking()
            .Where(e =>
                e.FirstName.Contains(search) ||
                e.LastName.Contains(search) ||
                (e.MiddleName != null && e.MiddleName.Contains(search)) ||
                e.Email.Contains(search))
            .OrderBy(e => e.LastName)
            .ThenBy(e => e.FirstName)
            .Select(e => new EmployeeLookupItem(
                e.Id,
                (e.LastName + " " + e.FirstName + (e.MiddleName != null ? " " + e.MiddleName : string.Empty)).Trim(),
                e.Email))
            .Take(safeLimit)
            .ToListAsync(cancellationToken);
    }

    public Task<Employee?> GetByIdAsync(int employeeId, CancellationToken cancellationToken)
    {
        return _db.Employees.AsNoTracking().FirstOrDefaultAsync(e => e.Id == employeeId, cancellationToken);
    }

    public async Task<Result<Employee>> CreateAsync(EmployeeCreateModel model, CancellationToken cancellationToken)
    {
        var firstName = StringUtils.TrimToEmpty(model.FirstName);
        var lastName = StringUtils.TrimToEmpty(model.LastName);
        var middleName = StringUtils.TrimToNull(model.MiddleName);
        var email = StringUtils.TrimToEmpty(model.Email).ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(firstName))
        {
            return Result<Employee>.Failure("First name is required.");
        }

        if (string.IsNullOrWhiteSpace(lastName))
        {
            return Result<Employee>.Failure("Last name is required.");
        }

        if (string.IsNullOrWhiteSpace(email) || !EmailValidator.IsValid(email))
        {
            return Result<Employee>.Failure("A valid e-mail is required.");
        }

        if (await _db.Employees.AnyAsync(e => e.Email == email, cancellationToken))
        {
            return Result<Employee>.Failure("An employee with this e-mail already exists.");
        }

        var employee = new Employee
        {
            FirstName = firstName,
            LastName = lastName,
            MiddleName = middleName,
            Email = email,
        };

        _db.Employees.Add(employee);
        await _db.SaveChangesAsync(cancellationToken);

        return Result<Employee>.Success(employee);
    }

    public async Task<Result> UpdateAsync(int employeeId, EmployeeUpdateModel model, CancellationToken cancellationToken)
    {
        var employee = await _db.Employees.FirstOrDefaultAsync(e => e.Id == employeeId, cancellationToken);
        if (employee is null)
        {
            return Result.Failure("Employee not found.");
        }

        var firstName = StringUtils.TrimToEmpty(model.FirstName);
        var lastName = StringUtils.TrimToEmpty(model.LastName);
        var middleName = StringUtils.TrimToNull(model.MiddleName);
        var email = StringUtils.TrimToEmpty(model.Email).ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(firstName))
        {
            return Result.Failure("First name is required.");
        }

        if (string.IsNullOrWhiteSpace(lastName))
        {
            return Result.Failure("Last name is required.");
        }

        if (string.IsNullOrWhiteSpace(email) || !EmailValidator.IsValid(email))
        {
            return Result.Failure("A valid e-mail is required.");
        }

        var emailTaken = await _db.Employees.AnyAsync(e => e.Email == email && e.Id != employeeId, cancellationToken);
        if (emailTaken)
        {
            return Result.Failure("An employee with this e-mail already exists.");
        }

        employee.FirstName = firstName;
        employee.LastName = lastName;
        employee.MiddleName = middleName;
        employee.Email = email;

        await _db.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> DeleteAsync(int employeeId, CancellationToken cancellationToken)
    {
        var employee = await _db.Employees.FirstOrDefaultAsync(e => e.Id == employeeId, cancellationToken);
        if (employee is null)
        {
            return Result.Failure("Employee not found.");
        }

        _db.Employees.Remove(employee);

        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            return Result.Failure("Unable to delete the employee because it is used by other entities.");
        }

        return Result.Success();
    }
}

