using System.Net;
using Microsoft.EntityFrameworkCore;
using OtsEval.Infrastructure.Data;

namespace OtsEval.Tests;

public class AdminUsersTests
{
    [Fact]
    public async Task Estudiante_no_abre_usuarios_de_aplicacion()
    {
        using var factory = new AppFactory();
        using var client = factory.CreateCookieClient();
        await HttpAuth.LoginAsync(client, "operador@ice.go.cr");

        var response = await client.GetAsync("/Admin/Users");
        Assert.True(HttpAuth.IsDenied(response), $"Estudiante Users: {(int)response.StatusCode} {response.Headers.Location}");
    }

    [Fact]
    public async Task Instructor_no_abre_usuarios_de_aplicacion()
    {
        using var factory = new AppFactory();
        using var client = factory.CreateCookieClient();
        await HttpAuth.LoginAsync(client, "instructor@ice.go.cr");

        var response = await client.GetAsync("/Admin/Users");
        Assert.True(HttpAuth.IsDenied(response), $"Instructor Users: {(int)response.StatusCode} {response.Headers.Location}");
    }

    [Fact]
    public async Task Administrador_lista_directorio_sin_contrasenas_en_claro()
    {
        using var factory = new AppFactory();
        using var client = await AdminClientAsync(factory);

        var response = await client.GetAsync("/Admin/Users?tab=directorio");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("Administración de usuarios", html, StringComparison.Ordinal);
        Assert.Contains("Directorio", html, StringComparison.Ordinal);
        Assert.Contains("admin@ice.go.cr", html, StringComparison.Ordinal);
        Assert.DoesNotContain("PasswordHash", html, StringComparison.Ordinal);
        Assert.DoesNotContain("IceOts#2026", html, StringComparison.Ordinal);
        Assert.Contains("no es expediente F1 ni perfil ocupacional E1", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Cohortes_declaran_fuera_de_incremento()
    {
        using var factory = new AppFactory();
        using var client = await AdminClientAsync(factory);

        var cohortes = await client.GetAsync("/Admin/Users?tab=cohortes");
        Assert.Equal(HttpStatusCode.OK, cohortes.StatusCode);
        var html = await cohortes.Content.ReadAsStringAsync();
        Assert.Contains("fuera de este incremento", html, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("ADM-USR-02", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Suspender_ultimo_administrador_se_rechaza()
    {
        using var factory = new AppFactory();
        using var client = await AdminClientAsync(factory);

        var directory = await client.GetAsync("/Admin/Users?tab=directorio");
        Assert.Equal(HttpStatusCode.OK, directory.StatusCode);
        var page = await directory.Content.ReadAsStringAsync();
        var id = ExtractUserIdNear(page, "admin@ice.go.cr");
        var token = HttpAuth.TokenFromHtml(page);

        var response = await client.PostAsync("/Admin/Suspend", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["id"] = id,
            ["__RequestVerificationToken"] = token
        }));
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);

        using var probe = await AdminClientAsync(factory);
        var stillAdmin = await probe.GetAsync("/Admin/Users");
        Assert.Equal(HttpStatusCode.OK, stillAdmin.StatusCode);
    }

    [Fact]
    public async Task Suspender_estudiante_impide_inicio_de_sesion()
    {
        using var factory = new AppFactory();
        using var client = await AdminClientAsync(factory);

        var directory = await client.GetAsync("/Admin/Users?tab=directorio");
        Assert.Equal(HttpStatusCode.OK, directory.StatusCode);
        var page = await directory.Content.ReadAsStringAsync();
        var id = ExtractUserIdNear(page, "operador@ice.go.cr");
        var token = HttpAuth.TokenFromHtml(page);

        var suspend = await client.PostAsync("/Admin/Suspend", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["id"] = id,
            ["__RequestVerificationToken"] = token
        }));
        Assert.Equal(HttpStatusCode.Redirect, suspend.StatusCode);

        using var operador = factory.CreateCookieClient();
        var loginPage = await operador.GetStringAsync("/Account/Login");
        var loginToken = HttpAuth.TokenFromHtml(loginPage);
        var login = await operador.PostAsync("/Account/Login", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["email"] = "operador@ice.go.cr",
            ["password"] = "IceOts#2026",
            ["__RequestVerificationToken"] = loginToken
        }));
        var loginHtml = await login.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        Assert.Contains("Credenciales inv", loginHtml, StringComparison.Ordinal);
    }

    private static async Task<HttpClient> AdminClientAsync(AppFactory factory)
    {
        using (var warmup = factory.CreateCookieClient())
            await warmup.GetAsync("/Account/Login");

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite($"Data Source={factory.DbPath}")
            .Options;
        await using (var db = new AppDbContext(options))
        {
            var admin = await db.Users.FirstAsync(u => u.Email == "admin@ice.go.cr");
            admin.TwoFactorEnabled = false;
            admin.MfaEnabled = false;
            await db.SaveChangesAsync();
        }

        var client = factory.CreateCookieClient();
        await HttpAuth.LoginAsync(client, "admin@ice.go.cr");
        return client;
    }

    private static string ExtractUserIdNear(string html, string email)
    {
        var at = html.LastIndexOf($">{email}<", StringComparison.Ordinal);
        Assert.True(at >= 0, $"No está {email} en el directorio.");
        var rowEnd = html.IndexOf("</tr>", at, StringComparison.Ordinal);
        Assert.True(rowEnd > at, $"No hay fila para {email}.");
        var slice = html[at..rowEnd];
        var marker = "name=\"id\" value=\"";
        var start = slice.IndexOf(marker, StringComparison.Ordinal);
        Assert.True(start >= 0, $"No hay id junto a {email}.");
        start += marker.Length;
        var end = slice.IndexOf('"', start);
        return slice[start..end];
    }
}
