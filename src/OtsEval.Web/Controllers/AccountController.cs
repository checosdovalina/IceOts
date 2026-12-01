using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OtsEval.Domain;
using OtsEval.Infrastructure.Identity;
using OtsEval.Web.Services;

namespace OtsEval.Web.Controllers;

[AllowAnonymous]
public class AccountController : Controller
{
    private readonly SignInManager<ApplicationUser> _signIn;
    private readonly UserManager<ApplicationUser> _users;
    private readonly AuditService _audit;
    private readonly IConfiguration _config;

    public AccountController(SignInManager<ApplicationUser> signIn, UserManager<ApplicationUser> users, AuditService audit, IConfiguration config)
    {
        _signIn = signIn;
        _users = users;
        _audit = audit;
        _config = config;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return LocalRedirect(returnUrl ?? "/");
        ViewBag.ReturnUrl = returnUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string email, string password, string? returnUrl = null)
    {
        var user = await _users.FindByEmailAsync(email);
        if (user is null || !user.IsActive)
        {
            await _audit.LogAsync(AuditAction.LoginFailed, "Intento de inicio de sesión rechazado.", "ApplicationUser", user?.Id, email);
            ModelState.AddModelError(string.Empty, "Credenciales inválidas.");
            return View();
        }

        var result = await _signIn.PasswordSignInAsync(user, password, isPersistent: true, lockoutOnFailure: true);
        if (result.RequiresTwoFactor)
            return RedirectToAction(nameof(Mfa), new { returnUrl });

        if (!result.Succeeded)
        {
            await _audit.LogAsync(AuditAction.LoginFailed, "Intento de inicio de sesión rechazado.", "ApplicationUser", user.Id, email);
            ModelState.AddModelError(string.Empty, "Credenciales inválidas.");
            return View();
        }

        var roles = await _users.GetRolesAsync(user);
        var requireMfa = _config.GetValue("Security:RequireMfaForAdministrators", true);
        if (requireMfa && roles.Contains(nameof(AppRoles.Administrador)) && !user.TwoFactorEnabled)
        {
            await _audit.LogAsync(AuditAction.Login, "Administrador autenticado; se solicita configuración MFA.");
            return RedirectToAction(nameof(EnableMfa));
        }

        await _audit.LogAsync(AuditAction.Login, "Inicio de sesión correcto.");
        return LocalRedirect(returnUrl ?? "/");
    }

    [HttpGet]
    [Authorize]
    public IActionResult EnableMfa() => View();

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EnableMfaConfirm()
    {
        var user = await _users.GetUserAsync(User);
        if (user is null) return Challenge();
        await _users.ResetAuthenticatorKeyAsync(user);
        user.TwoFactorEnabled = true;
        user.MfaEnabled = true;
        await _users.UpdateAsync(user);
        ViewBag.Key = await _users.GetAuthenticatorKeyAsync(user);
        return View("MfaKey");
    }

    [HttpGet]
    public IActionResult Mfa(string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Mfa(string code, string? returnUrl = null)
    {
        var result = await _signIn.TwoFactorAuthenticatorSignInAsync(code.Replace(" ", ""), isPersistent: true, rememberClient: false);
        if (!result.Succeeded)
        {
            await _audit.LogAsync(AuditAction.LoginFailed, "Código MFA inválido.", "ApplicationUser", null);
            ModelState.AddModelError(string.Empty, "Código MFA inválido.");
            return View();
        }
        await _audit.LogAsync(AuditAction.Login, "Inicio de sesión con MFA.");
        return LocalRedirect(returnUrl ?? "/");
    }

    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await _audit.LogAsync(AuditAction.Logout, "Cierre de sesión.");
        await _signIn.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }

    public IActionResult Denied() => View();
}
