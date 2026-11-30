using OtsEval.Infrastructure.Identity;

namespace OtsEval.Web.Models;

public class AdminUsersPageVm
{
    public string Tab { get; set; } = "directorio";
    public string? Query { get; set; }
    public List<AdminUserRowVm> Users { get; set; } = new();
    public List<string> RoleNames { get; set; } = new();
    public ApplicationUser? Selected { get; set; }
    public IList<string> SelectedRoles { get; set; } = Array.Empty<string>();
}

public class AdminUserRowVm
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? EmployeeNumber { get; set; }
    public string? Department { get; set; }
    public bool IsActive { get; set; }
    public bool MfaEnabled { get; set; }
    public string Roles { get; set; } = string.Empty;
    public string Preferences { get; set; } = string.Empty;
}
