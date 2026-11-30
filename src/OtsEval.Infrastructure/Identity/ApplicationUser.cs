using Microsoft.AspNetCore.Identity;

namespace OtsEval.Infrastructure.Identity;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public string? EmployeeNumber { get; set; }
    public string? Department { get; set; }
    public bool MfaEnabled { get; set; }
    public bool IsActive { get; set; } = true;

    /// <summary>Campos locales editables (ADM-USR-01). No sustituyen atributos de AD ICE.</summary>
    public string? LocalCustomFields { get; set; }
    public string Preferences { get; set; } = "Español · America/Costa_Rica";
    public string? ProfileNotes { get; set; }
}
