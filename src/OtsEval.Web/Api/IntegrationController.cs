using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OtsEval.Domain;
using OtsEval.Infrastructure.Data;

namespace OtsEval.Web.Api;

[ApiController]
[Route("api/v1")]
[Authorize]
public class IntegrationController : ControllerBase
{
    private readonly AppDbContext _db;
    public IntegrationController(AppDbContext db) => _db = db;

    [HttpGet("sessions")]
    public async Task<IActionResult> Sessions() =>
        Ok(await _db.TrainingSessions.Select(s => new
        {
            s.Id,
            s.Code,
            s.Title,
            s.Status,
            s.StartsAt,
            Scenario = s.Scenario!.Name
        }).ToListAsync());

    [HttpGet("sessions/{id:guid}")]
    public async Task<IActionResult> Session(Guid id)
    {
        var s = await _db.TrainingSessions
            .Include(x => x.Participants)
            .Include(x => x.Evaluators)
            .Include(x => x.Evaluations).ThenInclude(e => e.Scores)
            .Include(x => x.Observations)
            .FirstOrDefaultAsync(x => x.Id == id);
        return s is null ? NotFound() : Ok(s);
    }

    [Authorize(Policy = "Audit")]
    [HttpGet("operators")]
    public async Task<IActionResult> Operators()
    {
        var items = await _db.OperatorProfiles
            .AsNoTracking()
            .Select(p => new
            {
                p.Id,
                p.FullName,
                p.Profession,
                p.JobRole,
                OpenGaps = p.Gaps.Count(g => g.ClosedOn == null)
            })
            .ToListAsync();
        return Ok(items);
    }

    [HttpGet("operators/{id:guid}")]
    public async Task<IActionResult> Operator(Guid id)
    {
        var p = await _db.OperatorProfiles
            .Include(x => x.Competencies).ThenInclude(c => c.Competency)
            .Include(x => x.Gaps)
            .Include(x => x.Trainings)
            .Include(x => x.Simulations)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (p is null) return NotFound();
        if (!CanViewExpediente(p.UserId)) return Forbid();
        return Ok(p);
    }

    private bool CanViewExpediente(string ownerUserId)
    {
        if (User.IsInRole(nameof(AppRoles.Administrador))
            || User.IsInRole(nameof(AppRoles.Instructor))
            || User.IsInRole(nameof(AppRoles.AuditorJefatura)))
            return true;
        var uid = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return uid is not null && uid == ownerUserId;
    }

    [HttpGet("competencies")]
    public async Task<IActionResult> Competencies() =>
        Ok(await _db.Competencies.Where(c => c.IsActive).Select(c => new { c.Id, c.Code, c.Name, c.IsHumanFactor, c.HumanFactorType }).ToListAsync());

    [HttpGet("courses")]
    public async Task<IActionResult> Courses()
    {
        var items = await _db.VirtualCourses
            .Include(c => c.Enrollments)
            .Include(c => c.Modules).ThenInclude(m => m.Lessons)
            .Where(c => c.IsPublished)
            .AsNoTracking()
            .ToListAsync();
        return Ok(items.Select(c => new
        {
            c.Id,
            c.Code,
            c.Title,
            c.Hours,
            c.TrainingAxis,
            Lessons = c.Modules.SelectMany(m => m.Lessons).Count(),
            Enrollments = c.Enrollments.Count
        }));
    }

    [HttpGet("indicators")]
    public async Task<IActionResult> Indicators() =>
        Ok(await _db.IndicatorDefinitions.Where(i => i.IsActive).ToListAsync());

    [AllowAnonymous]
    [HttpPost("analytics/ingest")]
    public async Task<IActionResult> IngestAnalytics([FromBody] AnalyticsPayload payload, [FromServices] IConfiguration config)
    {
        var expected = config["Security:AnalyticsApiKey"];
        var provided = Request.Headers["X-Api-Key"].ToString();
        if (string.IsNullOrEmpty(expected) || provided != expected)
            return Unauthorized();
        _db.AnalyticsIngestionEvents.Add(new Domain.Entities.AnalyticsIngestionEvent
        {
            TrainingSessionId = payload.TrainingSessionId,
            SourceSystem = payload.SourceSystem ?? "ExternalAI",
            MetricKey = payload.MetricKey,
            PayloadJson = payload.PayloadJson ?? "{}",
            OccurredAt = payload.OccurredAt ?? DateTimeOffset.UtcNow
        });
        await _db.SaveChangesAsync();
        return Accepted();
    }
}

public record AnalyticsPayload(Guid? TrainingSessionId, string MetricKey, string? SourceSystem, string? PayloadJson, DateTimeOffset? OccurredAt);
