using System.ComponentModel.DataAnnotations;

namespace Sibers.ProjectManager.Web.Models.Employees;

public sealed class EmployeeEditViewModel
{
    [Required]
    [MaxLength(100)]
    [Display(Name = "First Name")]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    [Display(Name = "Last Name")]
    public string LastName { get; set; } = string.Empty;

    [MaxLength(100)]
    [Display(Name = "Middle Name")]
    public string? MiddleName { get; set; }

    [Required]
    [MaxLength(320)]
    [EmailAddress]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = string.Empty;
}

