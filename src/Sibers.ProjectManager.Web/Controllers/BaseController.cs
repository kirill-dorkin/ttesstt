using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Sibers.ProjectManager.Data.Entities;
using Sibers.ProjectManager.Logic.Common;

namespace Sibers.ProjectManager.Web.Controllers;

public abstract class BaseController : Controller
{
    private UserContext? _userContext;

    protected async Task<UserContext> GetUserContextAsync(UserManager<ApplicationUser> userManager)
    {
        if (_userContext != null) return _userContext;

        var user = await userManager.GetUserAsync(User);
        if (user == null)
        {
            // Should not happen for [Authorize] actions
            return new UserContext(string.Empty, null, false, false, false);
        }

        var roles = await userManager.GetRolesAsync(user);

        _userContext = new UserContext(
            user.Id,
            user.EmployeeId,
            roles.Contains(Roles.Admin),
            roles.Contains(Roles.ProjectManager),
            roles.Contains(Roles.Employee)
        );

        return _userContext;
    }
}
