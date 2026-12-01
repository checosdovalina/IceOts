using System.Net;
using Microsoft.EntityFrameworkCore;
using OtsEval.Domain;
using OtsEval.Infrastructure.Data;

namespace OtsEval.Tests;

/// <summary>
/// CP-01 a CP-10 del Anexo AESE 26 (HU-01 … HU-10).
/// </summary>
public class Hu01ToHu10Tests
{
    [Fact]
    public async Task CP01_roles_restringen_administracion_y_datos()
    {
        using var factory = new AppFactory();
        using var estudiante = factory.CreateCookieClient();
        await HttpAuth.LoginAsync(estudiante, "operador@ice.go.cr");
        Assert.True(HttpAuth.IsDenied(await estudiante.GetAsync("/Admin/Users")));

        using var instructor = factory.CreateCookieClient();
        await HttpAuth.LoginAsync(instructor, "instructor@ice.go.cr");
        Assert.True(HttpAuth.IsDenied(await instructor.GetAsync("/Admin/Users")));
        Assert.Equal(HttpStatusCode.OK, (await instructor.GetAsync("/Operators")).StatusCode);

        using var admin = await AdminClientAsync(factory);
        var users = await admin.GetAsync("/Admin/Users");
        Assert.Equal(HttpStatusCode.OK, users.StatusCode);
        var html = await users.Content.ReadAsStringAsync();
        Assert.Contains("Administrador", html);
        Assert.Contains("Instructor", html);
        Assert.Contains("Estudiante", html);
        Assert.Contains("AuditorJefatura", html);
    }

    [Fact]
    public async Task CP02_login_fallido_queda_auditado_y_logout_cierra_sesion()
    {
        using var factory = new AppFactory();
        using var client = factory.CreateCookieClient();
        var token = await HttpAuth.AntiforgeryAsync(client, "/Account/Login");
        var failed = await client.PostAsync("/Account/Login", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["email"] = "operador@ice.go.cr",
            ["password"] = "Clave#Incorrecta1",
            ["__RequestVerificationToken"] = token
        }));
        Assert.Equal(HttpStatusCode.OK, failed.StatusCode);

        await using (var db = Open(factory.DbPath))
        {
            Assert.Contains(db.AuditLogs, a => a.Action == AuditAction.LoginFailed);
        }

        await HttpAuth.LoginAsync(client, "instructor@ice.go.cr");
        var logout = await client.GetAsync("/Account/Logout");
        Assert.True(logout.StatusCode is HttpStatusCode.Redirect or HttpStatusCode.Found);
        var home = await client.GetAsync("/");
        Assert.True(home.StatusCode is HttpStatusCode.Redirect or HttpStatusCode.Found);
        Assert.Contains("Login", home.Headers.Location?.ToString() ?? "", StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task CP03_administrador_consulta_eventos_de_seguridad()
    {
        using var factory = new AppFactory();
        using var admin = await AdminClientAsync(factory);
        var audit = await admin.GetAsync("/Admin/Audit?filtro=seguridad");
        Assert.Equal(HttpStatusCode.OK, audit.StatusCode);
        var html = await audit.Content.ReadAsStringAsync();
        Assert.Contains("Bitácora de seguridad", html);
        Assert.Contains("Eventos de seguridad", html);
    }

    [Fact]
    public async Task CP04_expediente_exige_datos_obligatorios()
    {
        using var factory = new AppFactory();
        using var client = factory.CreateCookieClient();
        await HttpAuth.LoginAsync(client, "instructor@ice.go.cr");
        var page = await client.GetStringAsync("/Operators/Create");
        var token = HttpAuth.TokenFromHtml(page);
        var userId = FirstSelectValue(page, "userId");
        var response = await client.PostAsync("/Operators/Create", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["userId"] = userId,
            ["profession"] = "",
            ["academicTitles"] = "",
            ["jobRole"] = "1",
            ["__RequestVerificationToken"] = token
        }));
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("obligatorios", html, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task CP05_experiencia_conserva_fechas_puesto_e_instalacion()
    {
        using var factory = new AppFactory();
        using var jefatura = factory.CreateCookieClient();
        await HttpAuth.LoginAsync(jefatura, "auditor@ice.go.cr");
        var profileId = await DemoProfileId(factory.DbPath);
        var details = await jefatura.GetStringAsync($"/Operators/Details/{profileId}");
        var token = HttpAuth.TokenFromHtml(details);
        var post = await jefatura.PostAsync($"/Operators/AddExperience/{profileId}", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["id"] = profileId.ToString(),
            ["area"] = ((int)ExperienceArea.CentroGestionAlterna).ToString(),
            ["positionTitle"] = "Operador CGA",
            ["facilityName"] = "Centro de gestión alterna demo",
            ["startedOn"] = "2024-01-15",
            ["endedOn"] = "2024-06-30",
            ["__RequestVerificationToken"] = token
        }));
        Assert.Equal(HttpStatusCode.Redirect, post.StatusCode);

        await using var db = Open(factory.DbPath);
        var row = await db.PositionExperiences.FirstAsync(x => x.FacilityName == "Centro de gestión alterna demo");
        Assert.Equal("Operador CGA", row.PositionTitle);
        Assert.Equal(new DateTime(2024, 1, 15), row.StartedOn);
        Assert.Equal(new DateTime(2024, 6, 30), row.EndedOn);
    }

    [Fact]
    public async Task CP06_catalogo_puesto_competencia_nivel()
    {
        using var factory = new AppFactory();
        using var client = factory.CreateCookieClient();
        await HttpAuth.LoginAsync(client, "instructor@ice.go.cr");
        var page = await client.GetStringAsync("/Catalog/Competencies");
        Assert.Contains("PTO-OP-SALA", page);
        var token = HttpAuth.TokenFromHtml(page);
        var create = await client.PostAsync("/Catalog/CreateCompetency", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["code"] = "OP-TEST-HU06",
            ["name"] = "Maniobra de seccionadores",
            ["kind"] = ((int)CompetencyKind.Tecnica).ToString(),
            ["catalogVersion"] = "1.1",
            ["__RequestVerificationToken"] = token
        }));
        Assert.Equal(HttpStatusCode.Redirect, create.StatusCode);
        await using var db = Open(factory.DbPath);
        Assert.True(await db.Competencies.AnyAsync(c => c.Code == "OP-TEST-HU06" && c.Kind == CompetencyKind.Tecnica));
        Assert.True(await db.JobPositionCompetencies.AnyAsync());
    }

    [Fact]
    public async Task CP07_brecha_con_evidencia_fecha_y_plan()
    {
        using var factory = new AppFactory();
        using var client = factory.CreateCookieClient();
        await HttpAuth.LoginAsync(client, "instructor@ice.go.cr");
        var profileId = await DemoProfileId(factory.DbPath);
        var details = await client.GetStringAsync($"/Operators/Details/{profileId}");
        var token = HttpAuth.TokenFromHtml(details);
        var post = await client.PostAsync($"/Operators/AddGap/{profileId}", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["id"] = profileId.ToString(),
            ["source"] = ((int)GapSource.Operacion).ToString(),
            ["isHardSkill"] = "false",
            ["identifiedOn"] = "2026-03-01",
            ["description"] = "Trabajo en equipo incompleto en turno B",
            ["evidenceNote"] = "Bitácora SES-2026-0001",
            ["attentionPlan"] = "Coaching CRM 8 h",
            ["__RequestVerificationToken"] = token
        }));
        Assert.Equal(HttpStatusCode.Redirect, post.StatusCode);
        await using var db = Open(factory.DbPath);
        var gap = await db.CompetencyGaps.FirstAsync(g => g.AttentionPlan == "Coaching CRM 8 h");
        Assert.False(gap.IsHardSkill);
        Assert.Equal("Bitácora SES-2026-0001", gap.EvidenceNote);
        Assert.Equal(new DateTime(2026, 3, 1), gap.IdentifiedOn);
    }

    [Fact]
    public async Task CP08_capacitacion_con_certificado_y_vigencia()
    {
        using var factory = new AppFactory();
        using var client = factory.CreateCookieClient();
        await HttpAuth.LoginAsync(client, "instructor@ice.go.cr");
        var profileId = await DemoProfileId(factory.DbPath);
        var details = await client.GetStringAsync($"/Operators/Details/{profileId}");
        var token = HttpAuth.TokenFromHtml(details);
        var post = await client.PostAsync($"/Operators/AddTraining/{profileId}", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["id"] = profileId.ToString(),
            ["title"] = "Protecciones de líneas",
            ["hours"] = "16",
            ["modality"] = ((int)TrainingModality.Presencial).ToString(),
            ["origin"] = ((int)TrainingOrigin.Externa).ToString(),
            ["instructorOrCompany"] = "Proveedor demo",
            ["trainingAxis"] = "Protecciones",
            ["module"] = "Líneas 230 kV",
            ["certificateKind"] = ((int)CertificateKind.Aprovechamiento).ToString(),
            ["issuedOn"] = "2026-01-10",
            ["expiresOn"] = "2028-01-10",
            ["__RequestVerificationToken"] = token
        }));
        Assert.Equal(HttpStatusCode.Redirect, post.StatusCode);
        await using var db = Open(factory.DbPath);
        Assert.True(await db.TrainingRecords.AnyAsync(t => t.Title == "Protecciones de líneas" && t.ExpiresOn == new DateTime(2028, 1, 10)));
    }

    [Fact]
    public async Task CP09_simulacion_ots_con_impacto()
    {
        using var factory = new AppFactory();
        using var client = factory.CreateCookieClient();
        await HttpAuth.LoginAsync(client, "instructor@ice.go.cr");
        var profileId = await DemoProfileId(factory.DbPath);
        var details = await client.GetStringAsync($"/Operators/Details/{profileId}");
        var token = HttpAuth.TokenFromHtml(details);
        var post = await client.PostAsync($"/Operators/AddSimulation/{profileId}", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["id"] = profileId.ToString(),
            ["hours"] = "4",
            ["trainingAxis"] = "Entrenamiento sistémico",
            ["module"] = "Rechazo de carga",
            ["impactIndicator"] = "Maniobras correctas",
            ["impactValue"] = "90 %",
            ["__RequestVerificationToken"] = token
        }));
        Assert.Equal(HttpStatusCode.Redirect, post.StatusCode);
        await using var db = Open(factory.DbPath);
        Assert.True(await db.OtsSimulationRecords.AnyAsync(s => s.ImpactIndicator == "Maniobras correctas" && s.ImpactValue == "90 %"));
    }

    [Fact]
    public async Task CP10_eventos_sensibles_con_permiso_y_auditoria()
    {
        using var factory = new AppFactory();
        using var estudiante = factory.CreateCookieClient();
        await HttpAuth.LoginAsync(estudiante, "operador@ice.go.cr");
        var profileId = await DemoProfileId(factory.DbPath);
        var own = await estudiante.GetAsync($"/Operators/Details/{profileId}");
        Assert.Equal(HttpStatusCode.OK, own.StatusCode);
        var ownHtml = await own.Content.ReadAsStringAsync();
        Assert.Contains("Errores operativos", ownHtml);
        var token = HttpAuth.TokenFromHtml(ownHtml);
        var add = await estudiante.PostAsync($"/Operators/AddEvent/{profileId}", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["id"] = profileId.ToString(),
            ["kind"] = ((int)OperationalEventKind.Racionamiento).ToString(),
            ["occurredAt"] = "2026-02-01T08:30",
            ["description"] = "Participación en racionamiento de prueba",
            ["__RequestVerificationToken"] = token
        }));
        Assert.Equal(HttpStatusCode.Redirect, add.StatusCode);

        using var extra = factory.CreateCookieClient();
        await HttpAuth.LoginAsync(extra, "instructor@ice.go.cr");
        // un instructor crea otro expediente no aplica: estudiante no lista
        Assert.True(HttpAuth.IsDenied(await estudiante.GetAsync("/Operators")));

        using var jefatura = factory.CreateCookieClient();
        await HttpAuth.LoginAsync(jefatura, "auditor@ice.go.cr");
        var view = await jefatura.GetStringAsync($"/Operators/Details/{profileId}");
        Assert.Contains("Incumplimiento Manual", view);

        await using var db = Open(factory.DbPath);
        Assert.Contains(db.AuditLogs, a => a.Details.Contains("Evento operativo"));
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

    private static AppDbContext Open(string path) =>
        new(new DbContextOptionsBuilder<AppDbContext>().UseSqlite($"Data Source={path}").Options);

    private static async Task<Guid> DemoProfileId(string dbPath)
    {
        await using var db = Open(dbPath);
        return await db.OperatorProfiles.Select(p => p.Id).SingleAsync();
    }

    private static string FirstSelectValue(string html, string name)
    {
        var marker = $"name=\"{name}\"";
        var at = html.IndexOf(marker, StringComparison.Ordinal);
        Assert.True(at >= 0, $"No está {name}");
        var option = html.IndexOf("<option", at, StringComparison.Ordinal);
        var value = html.IndexOf("value=\"", option, StringComparison.Ordinal) + 7;
        var end = html.IndexOf('"', value);
        return html[value..end];
    }
}
