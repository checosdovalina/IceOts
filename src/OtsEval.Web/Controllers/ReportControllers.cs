using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OtsEval.Infrastructure.Data;

namespace OtsEval.Web.Controllers;

[Authorize(Policy = "Audit")]
public class ReportsController : Controller
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;

    public ReportsController(AppDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    public IActionResult Index()
    {
        ViewBag.PowerBiEnabled = _config.GetValue("PowerBI:Enabled", false);
        ViewBag.PowerBiUrl = _config["PowerBI:EmbedUrl"];
        return View();
    }

    public async Task<IActionResult> Individual(string? userId)
    {
        var q = _db.PerformanceEvaluations.Include(e => e.Scores).ThenInclude(s => s.EvaluationCriterion)
            .Include(e => e.Feedback).Include(e => e.HumanFactorObservations)
            .Include(e => e.TrainingSession).ThenInclude(s => s!.Scenario)
            .AsQueryable();
        if (!string.IsNullOrEmpty(userId))
            q = q.Where(e => e.ParticipantUserId == userId);
        var items = await q.AsNoTracking().ToListAsync();
        return View(items.OrderByDescending(e => e.EvaluatedAt).ToList());
    }

    public async Task<IActionResult> Group(Guid? sessionId)
    {
        var sessions = await _db.TrainingSessions
            .Include(s => s.Scenario)
            .Include(s => s.Evaluations).ThenInclude(e => e.Scores)
            .Include(s => s.Participants).ToListAsync();
        if (sessionId.HasValue)
            sessions = sessions.Where(s => s.Id == sessionId).ToList();
        return View(sessions);
    }

    public async Task<IActionResult> Competencies()
    {
        var scores = await _db.CriterionScores.Include(s => s.EvaluationCriterion).ThenInclude(c => c!.Competency).ToListAsync();
        var rows = scores
            .Where(s => s.EvaluationCriterion?.Competency != null && s.NumericValue.HasValue)
            .GroupBy(s => s.EvaluationCriterion!.Competency!.Name)
            .Select(g => new CompetencyReportRow(g.Key, g.Average(x => x.NumericValue!.Value), g.Count()))
            .ToList();
        return View(rows);
    }

    public async Task<IActionResult> Scenario()
    {
        var sessions = await _db.TrainingSessions.Include(s => s.Scenario).Include(s => s.Evaluations).ThenInclude(e => e.Scores).ToListAsync();
        var rows = sessions.GroupBy(s => s.Scenario?.Name ?? "N/D")
            .Select(g => new ScenarioReportRow(
                g.Key,
                g.Count(),
                g.SelectMany(s => s.Evaluations.SelectMany(e => e.Scores)).Where(x => x.NumericValue.HasValue).DefaultIfEmpty()
                    .Average(x => x?.NumericValue ?? 0)))
            .ToList();
        return View(rows);
    }

    public async Task<IActionResult> Historical()
    {
        var evals = await _db.PerformanceEvaluations.Include(e => e.TrainingSession).AsNoTracking().ToListAsync();
        return View(evals.OrderBy(e => e.EvaluatedAt).ToList());
    }

    public async Task<IActionResult> Export(string type, string format = "csv")
    {
        format = format.ToLowerInvariant();
        IEnumerable<string> lines = type switch
        {
            "competencias" => (await _db.CriterionScores.Include(s => s.EvaluationCriterion).ThenInclude(c => c!.Competency).ToListAsync())
                .Select(s => $"{s.EvaluationCriterion?.Competency?.Name};{s.NumericValue};{s.CreatedAt:u}"),
            "historico" => (await _db.PerformanceEvaluations.ToListAsync())
                .Select(e => $"{e.ParticipantName};{e.EvaluatorName};{e.EvaluatedAt:u};{e.Summary}"),
            _ => (await _db.PerformanceEvaluations.Include(e => e.TrainingSession).ToListAsync())
                .Select(e => $"{e.TrainingSession?.Code};{e.ParticipantName};{e.EvaluatorName};{e.EvaluatedAt:u}")
        };
        var header = "col1;col2;col3;col4";
        var csv = header + "\n" + string.Join("\n", lines);
        if (format == "json")
            return Json(lines);
        return File(System.Text.Encoding.UTF8.GetBytes(csv), "text/csv", $"otseval-{type}.{format}");
    }
}

public record CompetencyReportRow(string Competency, decimal Average, int Samples);
public record ScenarioReportRow(string Scenario, int Sessions, decimal AverageScore);

[Authorize]
public class TraceabilityController : Controller
{
    private readonly AppDbContext _db;
    public TraceabilityController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? userId)
    {
        var participants = await _db.SessionParticipants.Select(p => new { p.UserId, p.DisplayName }).Distinct().ToListAsync();
        ViewBag.Participants = participants;
        if (string.IsNullOrEmpty(userId) && participants.Count > 0)
            userId = participants[0].UserId;
        ViewBag.UserId = userId;
        var competencies = await _db.Competencies.ToListAsync();
        var sessions = await _db.TrainingSessions.Include(s => s.Participants).Include(s => s.Exercise)
            .Where(s => s.Participants.Any(p => p.UserId == userId)).ToListAsync();
        var evals = await _db.PerformanceEvaluations.Include(e => e.Scores).ThenInclude(s => s.EvaluationCriterion)
            .Where(e => e.ParticipantUserId == userId).ToListAsync();
        var certs = await _db.CertificationRecords.Where(c => c.ParticipantUserId == userId).ToListAsync();
        ViewBag.Competencies = competencies;
        ViewBag.Sessions = sessions;
        ViewBag.Evaluations = evals;
        ViewBag.Certifications = certs;
        return View();
    }
}
