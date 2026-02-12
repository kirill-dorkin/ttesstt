using Microsoft.AspNetCore.Identity;

namespace Sibers.ProjectManager.Data.Entities;

public sealed class ApplicationUser : IdentityUser
{
    public int? EmployeeId { get; set; }
    public Employee? Employee { get; set; }
}
