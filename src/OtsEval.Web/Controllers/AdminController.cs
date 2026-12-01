using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OtsEval.Domain;
using OtsEval.Infrastructure.Data;
using OtsEval.Infrastructure.Identity;
using OtsEval.Web.Models;
using OtsEval.Web.Services;

namespace OtsEval.Web.Controllers;

/// <summary>
/// E2.E.1 gestión de usuarios de aplicación (Identity). No es E1 perfiles ocupacionales
/// ni E2 F1 expediente de operador.
/// </summary>
[Authorize(Policy = "AdminOnly")]
public class AdminController : Controller
{
    private static readonly HashSet<string> IceRoles =
        Enum.GetNames<AppRoles>().ToHashSet(StringComparer.Ordinal);

    private readonly AppDbContext _db;
    private readonly UserManager<ApplicationUser> _users;
    private readonly RoleManager<IdentityRole> _roles;
    private readonly AuditService _audit;

    public AdminController(
        AppDbContext db,
        UserManager<ApplicationUser> users,
        RoleManager<IdentityRole> roles,
        AuditService audit)
    {
        _db = db;
        _users = users;
        _roles = roles;
        _audit = audit;
    }

    public IActionResult Index()
    {
        ViewData["Title"] = "Administración";
        return View();
    }

    public async Task<IActionResult> Users(string tab = "directorio", string? q = null, string? id = null)
    {
        var vm = await BuildPageAsync(tab, q, id);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateUser(string email, string fullName, string password, string role)
    {
        if (!IceRoles.Contains(role))
        {
            TempData["Error"] = "El rol debe ser uno de los cuatro contractuales ICE (E.1.ii).";
            return RedirectToAction(nameof(Users), new { tab = "directorio" });
        }

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            FullName = fullName,
            IsActive = true,
            Preferences = "Español · America/Costa_Rica"
        };
        var result = await _users.CreateAsync(user, password);
        if (result.Succeeded)
        {
            await _users.AddToRoleAsync(user, role);
            await _audit.LogAsync(AuditAction.ContentChange, $"Alta de usuario {email} con rol {role}.", "ApplicationUser", user.Id);
            TempData["Ok"] = "Usuario creado. La contraseña no se almacena ni se muestra en claro.";
        }
        else
            TempData["Error"] = string.Join("; ", result.Errors.Select(e => e.Description));

        return RedirectToAction(nameof(Users), new { tab = "directorio" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Suspend(string id)
    {
        var user = await _users.FindByIdAsync(id);
        if (user is null) return NotFound();
        if (await WouldLeaveNoActiveAdminAsync(user))
        {
            TempData["Error"] = "No se puede suspender al último administrador activo.";
            return RedirectToAction(nameof(Users), new { tab = "directorio" });
        }

        user.IsActive = false;
        await _users.UpdateAsync(user);
        await _audit.LogAsync(AuditAction.ContentChange, $"Suspensión de {user.Email}.", "ApplicationUser", user.Id);
        TempData["Ok"] = "Cuenta suspendida. El acceso queda denegado; no se elimina el usuario.";
        return RedirectToAction(nameof(Users), new { tab = "directorio" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reactivate(string id)
    {
        var user = await _users.FindByIdAsync(id);
        if (user is null) return NotFound();
        user.IsActive = true;
        await _users.UpdateAsync(user);
        await _audit.LogAsync(AuditAction.ContentChange, $"Reactivación de {user.Email}.", "ApplicationUser", user.Id);
        TempData["Ok"] = "Cuenta reactivada.";
        return RedirectToAction(nameof(Users), new { tab = "directorio" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveProfile(
        string id,
        string fullName,
        string? employeeNumber,
        string? department,
        string? localCustomFields,
        string? preferences,
        string? profileNotes)
    {
        var user = await _users.FindByIdAsync(id);
        if (user is null) return NotFound();

        user.FullName = fullName;
        user.EmployeeNumber = employeeNumber;
        user.Department = department;
        user.LocalCustomFields = localCustomFields;
        user.Preferences = string.IsNullOrWhiteSpace(preferences) ? "Español · America/Costa_Rica" : preferences.Trim();
        user.ProfileNotes = profileNotes;
        await _users.UpdateAsync(user);
        await _audit.LogAsync(AuditAction.ContentChange, $"Perfil local actualizado: {user.Email}.", "ApplicationUser", user.Id);
        TempData["Ok"] = "Campos locales guardados. El correo de acceso no se altera aquí (pendiente sincronización AD ICE).";
        return RedirectToAction(nameof(Users), new { tab = "perfil", id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetRole(string id, string role, bool add)
    {
        if (!IceRoles.Contains(role))
        {
            TempData["Error"] = "Rol no contractual.";
            return RedirectToAction(nameof(Users), new { tab = "roles", id });
        }

        var user = await _users.FindByIdAsync(id);
        if (user is null) return NotFound();

        if (!add && role == nameof(AppRoles.Administrador) && await WouldLeaveNoActiveAdminAsync(user))
        {
            TempData["Error"] = "No se puede quitar el rol Administrador al último administrador activo.";
            return RedirectToAction(nameof(Users), new { tab = "roles", id });
        }

        if (add)
            await _users.AddToRoleAsync(user, role);
        else
            await _users.RemoveFromRoleAsync(user, role);

        await _audit.LogAsync(
            AuditAction.ContentChange,
            $"{(add ? "Asignación" : "Retiro")} de rol {role} a {user.Email}.",
            "ApplicationUser",
            user.Id);
        TempData["Ok"] = add ? "Rol asignado." : "Rol retirado.";
        return RedirectToAction(nameof(Users), new { tab = "roles", id });
    }

    public async Task<IActionResult> Audit(string? filtro = "seguridad")
    {
        var query = _db.AuditLogs.AsNoTracking().AsQueryable();
        if (string.Equals(filtro, "seguridad", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(a =>
                a.Action == AuditAction.Login
                || a.Action == AuditAction.Logout
                || a.Action == AuditAction.LoginFailed
                || a.Action == AuditAction.AccessDenied
                || a.Action == AuditAction.FileDownload);
        }

        ViewBag.Filtro = filtro;
        var logs = (await query.ToListAsync())
            .OrderByDescending(a => a.OccurredAt)
            .Take(500)
            .ToList();
        return View(logs);
    }

    private async Task<AdminUsersPageVm> BuildPageAsync(string tab, string? q, string? id)
    {
        var query = _users.Users.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim();
            query = query.Where(u =>
                (u.Email != null && u.Email.Contains(term))
                || u.FullName.Contains(term)
                || (u.EmployeeNumber != null && u.EmployeeNumber.Contains(term))
                || (u.Department != null && u.Department.Contains(term)));
        }

        var users = await query.OrderBy(u => u.Email).ToListAsync();
        var rows = new List<AdminUserRowVm>(users.Count);
        foreach (var user in users)
        {
            var roles = await _users.GetRolesAsync(user);
            rows.Add(new AdminUserRowVm
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email ?? string.Empty,
                EmployeeNumber = user.EmployeeNumber,
                Department = user.Department,
                IsActive = user.IsActive,
                MfaEnabled = user.MfaEnabled,
                Roles = string.Join(", ", roles),
                Preferences = user.Preferences
            });
        }

        ApplicationUser? selected = null;
        IList<string> selectedRoles = Array.Empty<string>();
        if (!string.IsNullOrEmpty(id))
        {
            selected = users.FirstOrDefault(u => u.Id == id) ?? await _users.FindByIdAsync(id);
            if (selected is not null)
                selectedRoles = await _users.GetRolesAsync(selected);
        }

        return new AdminUsersPageVm
        {
            Tab = string.IsNullOrWhiteSpace(tab) ? "directorio" : tab,
            Query = q,
            Users = rows,
            RoleNames = IceRoles.OrderBy(r => r).ToList(),
            Selected = selected,
            SelectedRoles = selectedRoles
        };
    }

    private async Task<bool> WouldLeaveNoActiveAdminAsync(ApplicationUser target)
    {
        if (!await _users.IsInRoleAsync(target, nameof(AppRoles.Administrador)))
            return false;

        foreach (var other in _users.Users.Where(u => u.IsActive && u.Id != target.Id))
        {
            if (await _users.IsInRoleAsync(other, nameof(AppRoles.Administrador)))
                return false;
        }

        return true;
    }
}
