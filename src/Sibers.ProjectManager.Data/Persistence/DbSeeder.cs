using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Sibers.ProjectManager.Data.Entities;

namespace Sibers.ProjectManager.Data.Persistence;

public static class DbSeeder
{
    public static async Task SeedAsync(
        AppDbContext db,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        CancellationToken cancellationToken)
    {
        // Seed roles
        var roles = new[] { "Admin", "ProjectManager", "Employee" };
        foreach (var roleName in roles)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        // Seed data is intentionally small and only exists to make the wizard usable on first run.
        if (await db.Employees.AnyAsync(cancellationToken))
        {
            // Even if employees exist, ensure admin user exists
            await EnsureAdminUserAsync(userManager);
            return;
        }

        var employees = new[]
        {
            new Employee { FirstName = "Ivan", LastName = "Petrov", MiddleName = "Sergeevich", Email = "ivan.petrov@example.com" },
            new Employee { FirstName = "Anna", LastName = "Smirnova", MiddleName = "Igorevna", Email = "anna.smirnova@example.com" },
            new Employee { FirstName = "Pavel", LastName = "Sokolov", MiddleName = "Andreevich", Email = "pavel.sokolov@example.com" },
            new Employee { FirstName = "Elena", LastName = "Volkova", MiddleName = null, Email = "elena.volkova@example.com" },
        };

        db.Employees.AddRange(employees);
        await db.SaveChangesAsync(cancellationToken);

        await EnsureAdminUserAsync(userManager);

        // Optional: Link some employees to users/roles for testing
        await CreateUserForEmployeeAsync(userManager, employees[0], "ProjectManager", "pm_ivan");
        await CreateUserForEmployeeAsync(userManager, employees[1], "Employee", "user_anna");
    }

    private static async Task EnsureAdminUserAsync(UserManager<ApplicationUser> userManager)
    {
        var adminEmail = "admin@example.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true
            };
            await userManager.CreateAsync(adminUser, "Admin123!");
            await userManager.AddToRoleAsync(adminUser, "Admin");
        }
    }

    private static async Task CreateUserForEmployeeAsync(UserManager<ApplicationUser> userManager, Employee employee, string role, string username)
    {
        var email = employee.Email;
        if (await userManager.FindByEmailAsync(email) == null)
        {
            var user = new ApplicationUser
            {
                UserName = username,
                Email = email,
                EmployeeId = employee.Id,
                EmailConfirmed = true
            };
            await userManager.CreateAsync(user, "Pass123!");
            await userManager.AddToRoleAsync(user, role);
        }
    }
}

