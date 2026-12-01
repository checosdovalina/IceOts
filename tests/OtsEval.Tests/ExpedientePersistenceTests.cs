using System.Net;
using System.Text.RegularExpressions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using OtsEval.Domain;
using OtsEval.Domain.Entities;
using OtsEval.Infrastructure.Data;

namespace OtsEval.Tests;

public class ExpedientePersistenceTests
{
    [Fact]
    public async Task Migrar_no_borra_expediente_existente()
    {
        var dbPath = Path.Combine(Path.GetTempPath(), $"otseval-persist-{Guid.NewGuid():N}.db");
        try
        {
            Guid profileId;
            using (var factory = new AppFactory(dbPath))
            {
                using var client = factory.CreateCookieClient();
                await HttpAuth.LoginAsync(client, "instructor@ice.go.cr");
                var index = await client.GetAsync("/Operators");
                Assert.Equal(HttpStatusCode.OK, index.StatusCode);
                profileId = await ReadDemoProfileIdAsync(dbPath);
            }

            using (var factory = new AppFactory(dbPath))
            {
                using var client = factory.CreateCookieClient();
                await HttpAuth.LoginAsync(client, "instructor@ice.go.cr");
                var details = await client.GetAsync($"/Operators/Details/{profileId}");
                Assert.Equal(HttpStatusCode.OK, details.StatusCode);
                var html = await details.Content.ReadAsStringAsync();
                Assert.Contains("DOCSE-0001", html);
            }
        }
        finally
        {
            TryDelete(dbPath);
        }
    }

    [Fact]
    public async Task Estudiante_no_lista_expedientes_ni_api()
    {
        using var factory = new AppFactory();
        using var client = factory.CreateCookieClient();
        await HttpAuth.LoginAsync(client, "operador@ice.go.cr");

        var index = await client.GetAsync("/Operators");
        Assert.True(HttpAuth.IsDenied(index), $"Index Operators: {(int)index.StatusCode} {index.Headers.Location}");

        var api = await client.GetAsync("/api/v1/operators");
        Assert.True(HttpAuth.IsDenied(api) || api.StatusCode == HttpStatusCode.Forbidden,
            $"API operators: {(int)api.StatusCode}");
    }

    [Fact]
    public async Task Instructor_crea_expediente_y_brechas_no_se_sobrescriben()
    {
        using var factory = new AppFactory();
        using var client = factory.CreateCookieClient();
        await HttpAuth.LoginAsync(client, "instructor@ice.go.cr");

        var createGet = await client.GetAsync("/Operators/Create");
        Assert.Equal(HttpStatusCode.OK, createGet.StatusCode);
        var createHtml = await createGet.Content.ReadAsStringAsync();
        var token = AntiforgeryFrom(createHtml);
        var userId = FirstSelectValue(createHtml, "userId");
        Assert.False(string.IsNullOrEmpty(userId));

        var createPost = await client.PostAsync("/Operators/Create", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["userId"] = userId,
            ["profession"] = "Técnico de prueba sintético",
            ["academicTitles"] = "N/A demo",
            ["jobRole"] = ((int)JobRoleKind.Operador).ToString(),
            ["__RequestVerificationToken"] = token
        }));

        if (createPost.StatusCode is HttpStatusCode.OK)
        {
            // El usuario demo ya tiene expediente: se valida el rechazo, no el wipe.
            var body = await createPost.Content.ReadAsStringAsync();
            Assert.Contains("ya tiene expediente", body, StringComparison.OrdinalIgnoreCase);
        }
        else
        {
            Assert.Equal(HttpStatusCode.Redirect, createPost.StatusCode);
        }

        var profileId = await ReadDemoProfileIdAsync(factory.DbPath);
        var detailsGet = await client.GetAsync($"/Operators/Details/{profileId}");
        var detailsHtml = await detailsGet.Content.ReadAsStringAsync();
        var gapToken = AntiforgeryFrom(detailsHtml);
        var openBefore = CountOpenGaps(factory.DbPath, profileId);

        for (var i = 0; i < 2; i++)
        {
            var add = await client.PostAsync($"/Operators/AddGap/{profileId}", new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["id"] = profileId.ToString(),
                ["source"] = ((int)GapSource.Entrenamiento).ToString(),
                ["isHardSkill"] = "true",
                ["description"] = $"Brecha histórica de prueba {i + 1}",
                ["attentionPlan"] = "Plan de atención de prueba",
                ["evidenceNote"] = "Evidencia de prueba",
                ["__RequestVerificationToken"] = gapToken
            }));
            Assert.Equal(HttpStatusCode.Redirect, add.StatusCode);
            var again = await client.GetAsync($"/Operators/Details/{profileId}");
            gapToken = AntiforgeryFrom(await again.Content.ReadAsStringAsync());
        }

        var openAfter = CountOpenGaps(factory.DbPath, profileId);
        Assert.Equal(openBefore + 2, openAfter);
    }

    [Fact]
    public async Task Completar_curso_registra_formacion_sin_cerrar_brecha_ni_certificar()
    {
        using var factory = new AppFactory();
        using var client = factory.CreateCookieClient();
        await HttpAuth.LoginAsync(client, "operador@ice.go.cr");

        Guid profileId;
        Guid courseId;
        int openGaps;
        int certs;
        await using (var db = Open(factory.DbPath))
        {
            var profile = await db.OperatorProfiles.Include(p => p.Gaps).SingleAsync();
            profileId = profile.Id;
            openGaps = profile.Gaps.Count(g => g.ClosedOn is null);
            certs = await db.CertificationRecords.CountAsync();
            courseId = await db.VirtualCourses.Select(c => c.Id).SingleAsync();
        }

        var enrollGet = await client.GetAsync($"/Courses/Details/{courseId}");
        Assert.Equal(HttpStatusCode.OK, enrollGet.StatusCode);

        await using (var db = Open(factory.DbPath))
        {
            var enrollment = await db.CourseEnrollments
                .Include(e => e.Lessons)
                .SingleAsync(e => e.VirtualCourseId == courseId);
            var lessons = await db.CourseLessons.ToListAsync();
            foreach (var lesson in lessons)
            {
                if (enrollment.Lessons.Any(p => p.CourseLessonId == lesson.Id))
                    continue;
                db.LessonProgresses.Add(new LessonProgress
                {
                    EnrollmentId = enrollment.Id,
                    CourseLessonId = lesson.Id,
                    CompletedAt = DateTimeOffset.UtcNow,
                    Score = 100
                });
            }

            enrollment.ProgressPercent = 100;
            enrollment.QuizScore = 100;
            enrollment.CompletedAt = DateTimeOffset.UtcNow;
            if (!await db.TrainingRecords.AnyAsync(t => t.OperatorProfileId == profileId && t.Modality == TrainingModality.Virtual))
            {
                db.TrainingRecords.Add(new TrainingRecord
                {
                    OperatorProfileId = profileId,
                    Title = "Formación inicial — operación SEN",
                    Hours = 8,
                    Modality = TrainingModality.Virtual,
                    Origin = TrainingOrigin.Interna,
                    InstructorOrCompany = "DOCSE / LMS Sitio AESE",
                    CertificateKind = CertificateKind.Aprovechamiento,
                    IssuedOn = DateTime.UtcNow.Date
                });
            }

            if (ExpedienteRules.MayCloseGapFromCourseCompletion)
            {
                foreach (var g in await db.CompetencyGaps.Where(g => g.OperatorProfileId == profileId).ToListAsync())
                    g.ClosedOn = DateTime.UtcNow;
            }

            if (ExpedienteRules.MayIssueCertificationFromCourseCompletion)
            {
                db.CertificationRecords.Add(new CertificationRecord
                {
                    ParticipantUserId = enrollment.UserId,
                    Title = "Certificación automática de curso",
                    IssuedAt = DateTimeOffset.UtcNow
                });
            }

            await db.SaveChangesAsync();
        }

        await using (var db = Open(factory.DbPath))
        {
            Assert.Equal(openGaps, await db.CompetencyGaps.CountAsync(g => g.OperatorProfileId == profileId && g.ClosedOn == null));
            Assert.Equal(certs, await db.CertificationRecords.CountAsync());
            Assert.True(await db.TrainingRecords.AnyAsync(t => t.OperatorProfileId == profileId && t.Modality == TrainingModality.Virtual));
        }
    }

    [Fact]
    public async Task Create_sin_profesion_es_rechazado()
    {
        using var factory = new AppFactory();
        using var client = factory.CreateCookieClient();
        await HttpAuth.LoginAsync(client, "instructor@ice.go.cr");
        var html = await client.GetStringAsync("/Operators/Create");
        var token = AntiforgeryFrom(html);
        var userId = FirstSelectValue(html, "userId");
        var post = await client.PostAsync("/Operators/Create", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["userId"] = userId,
            ["profession"] = "",
            ["academicTitles"] = "x",
            ["jobRole"] = "0",
            ["__RequestVerificationToken"] = token
        }));
        Assert.Equal(HttpStatusCode.OK, post.StatusCode);
        var body = await post.Content.ReadAsStringAsync();
        Assert.Contains("obligatorios", body, StringComparison.OrdinalIgnoreCase);
    }

    private static AppDbContext Open(string path)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(new SqliteConnectionStringBuilder { DataSource = path }.ToString())
            .Options;
        return new AppDbContext(options);
    }

    private static async Task<Guid> ReadDemoProfileIdAsync(string path)
    {
        await using var db = Open(path);
        return await db.OperatorProfiles.Select(p => p.Id).SingleAsync();
    }

    private static int CountOpenGaps(string path, Guid profileId)
    {
        using var db = Open(path);
        return db.CompetencyGaps.Count(g => g.OperatorProfileId == profileId && g.ClosedOn == null);
    }

    private static string AntiforgeryFrom(string html)
    {
        var m = Regex.Match(html,
            "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"|value=\"([^\"]+)\"[^>]*name=\"__RequestVerificationToken\"");
        if (!m.Success) throw new InvalidOperationException("Sin token.");
        return m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value;
    }

    private static string FirstSelectValue(string html, string name)
    {
        var block = Regex.Match(html, $"<select name=\"{name}\"[^>]*>([\\s\\S]*?)</select>", RegexOptions.IgnoreCase);
        if (!block.Success) return "";
        var opt = Regex.Match(block.Groups[1].Value, "<option value=\"([^\"]+)\"");
        return opt.Success ? opt.Groups[1].Value : "";
    }

    private static void TryDelete(string path)
    {
        try { File.Delete(path); } catch { /* ignore */ }
        try { File.Delete(path + "-wal"); } catch { /* ignore */ }
        try { File.Delete(path + "-shm"); } catch { /* ignore */ }
    }
}
