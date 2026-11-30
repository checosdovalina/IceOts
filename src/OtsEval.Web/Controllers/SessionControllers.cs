using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OtsEval.Domain;
using OtsEval.Domain.Entities;
using OtsEval.Infrastructure.Data;
using OtsEval.Infrastructure.Identity;
using OtsEval.Web.Services;

namespace OtsEval.Web.Controllers;

[Authorize(Policy = "Instructors")]
public class SessionsController : Controller
{
    private readonly AppDbContext _db;
    private readonly UserManager<ApplicationUser> _users;

    public SessionsController(AppDbContext db, UserManager<ApplicationUser> users)
    {
        _db = db;
        _users = users;
    }

    public async Task<IActionResult> Index()
    {
        var sessions = await _db.TrainingSessions.Include(s => s.Scenario).Include(s => s.Exercise).ToListAsync();
        return View(sessions.OrderByDescending(s => s.StartsAt).ToList());
    }

    public async Task<IActionResult> Details(Guid id)
    {
        var session = await Load(id);
        if (session is null) return NotFound();
        ViewBag.Criteria = await _db.EvaluationCriteria.Include(c => c.Behaviors).Include(c => c.RatingScale).ThenInclude(s => s!.Levels).ToListAsync();
        ViewBag.Students = await _users.GetUsersInRoleAsync(nameof(AppRoles.Estudiante));
        ViewBag.Instructors = await _users.GetUsersInRoleAsync(nameof(AppRoles.Instructor));
        return View(session);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        ViewBag.Exercises = await _db.Exercises.Include(e => e.Sequences).ToListAsync();
        ViewBag.Scenarios = await _db.Scenarios.ToListAsync();
        ViewBag.Forms = await _db.DynamicForms.Where(f => f.IsActive).ToListAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string code, string title, Guid exerciseId, Guid scenarioId, Guid? trainingSequenceId, DateTimeOffset startsAt)
    {
        var session = new TrainingSession
        {
            Code = code,
            Title = title,
            ExerciseId = exerciseId,
            ScenarioId = scenarioId,
            TrainingSequenceId = trainingSequenceId,
            StartsAt = startsAt,
            Status = SessionStatus.Programada
        };
        var me = await _users.GetUserAsync(User);
        session.Evaluators.Add(new SessionEvaluator { UserId = me!.Id, DisplayName = me.FullName });
        _db.TrainingSessions.Add(session);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id = session.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddParticipant(Guid sessionId, string userId)
    {
        var user = await _users.FindByIdAsync(userId);
        if (user is null) return NotFound();
        _db.SessionParticipants.Add(new SessionParticipant
        {
            TrainingSessionId = sessionId,
            UserId = user.Id,
            DisplayName = user.FullName
        });
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id = sessionId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddEvaluator(Guid sessionId, string userId, bool hf)
    {
        var user = await _users.FindByIdAsync(userId);
        if (user is null) return NotFound();
        _db.SessionEvaluators.Add(new SessionEvaluator
        {
            TrainingSessionId = sessionId,
            UserId = user.Id,
            DisplayName = user.FullName,
            IsHumanFactorsSpecialist = hf
        });
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id = sessionId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetStatus(Guid id, SessionStatus status)
    {
        var session = await _db.TrainingSessions.FindAsync(id);
        if (session is null) return NotFound();
        session.Status = status;
        if (status == SessionStatus.Completada) session.EndsAt = DateTimeOffset.UtcNow;
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id });
    }

    private Task<TrainingSession?> Load(Guid id) =>
        _db.TrainingSessions
            .Include(s => s.Exercise).ThenInclude(e => e!.Sequences).ThenInclude(q => q.Steps)
            .Include(s => s.Scenario)
            .Include(s => s.Participants)
            .Include(s => s.Evaluators)
            .Include(s => s.Objectives).ThenInclude(o => o.TrainingObjective)
            .Include(s => s.Observations)
            .Include(s => s.Evaluations).ThenInclude(e => e.Scores)
            .Include(s => s.Evaluations).ThenInclude(e => e.Feedback)
            .Include(s => s.Evaluations).ThenInclude(e => e.HumanFactorObservations)
            .Include(s => s.Evidence)
            .FirstOrDefaultAsync(s => s.Id == id);
}

[Authorize(Policy = "Instructors")]
public class ObservationsController : Controller
{
    private readonly AppDbContext _db;
    private readonly UserManager<ApplicationUser> _users;
    private readonly AuditService _audit;

    public ObservationsController(AppDbContext db, UserManager<ApplicationUser> users, AuditService audit)
    {
        _db = db;
        _users = users;
        _audit = audit;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Guid sessionId, string comment, string? participantUserId)
    {
        var me = await _users.GetUserAsync(User);
        var session = await _db.TrainingSessions.Include(s => s.Scenario).Include(s => s.Participants).FirstAsync(s => s.Id == sessionId);
        var participant = session.Participants.FirstOrDefault(p => p.UserId == participantUserId);
        _db.InstructorObservations.Add(new InstructorObservation
        {
            TrainingSessionId = sessionId,
            RecordedAt = DateTimeOffset.UtcNow,
            InstructorUserId = me!.Id,
            InstructorName = me.FullName,
            ScenarioId = session.ScenarioId,
            ParticipantUserId = participant?.UserId,
            ParticipantName = participant?.DisplayName,
            Comment = comment
        });
        await _db.SaveChangesAsync();
        await _audit.LogAsync(AuditAction.ContentChange, "Observación de instructor registrada", "InstructorObservation", sessionId.ToString());
        return RedirectToAction("Details", "Sessions", new { id = sessionId });
    }
}

[Authorize(Policy = "Instructors")]
public class EvaluationsController : Controller
{
    private readonly AppDbContext _db;
    private readonly UserManager<ApplicationUser> _users;
    private readonly AuditService _audit;

    public EvaluationsController(AppDbContext db, UserManager<ApplicationUser> users, AuditService audit)
    {
        _db = db;
        _users = users;
        _audit = audit;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Guid sessionId, string participantUserId, string? summary, Guid criterionId, decimal score, string? notes, FeedbackKind feedbackKind, string? feedbackText, HumanFactorType? hfType, string? hfObs, decimal? hfScore)
    {
        var me = await _users.GetUserAsync(User);
        var session = await _db.TrainingSessions.Include(s => s.Participants).Include(s => s.Evaluators).FirstAsync(s => s.Id == sessionId);
        if (!User.IsInRole(nameof(AppRoles.Administrador)) && session.Evaluators.All(e => e.UserId != me!.Id))
            return Forbid();

        var participant = session.Participants.First(p => p.UserId == participantUserId);
        var evaluation = new PerformanceEvaluation
        {
            TrainingSessionId = sessionId,
            ParticipantUserId = participant.UserId,
            ParticipantName = participant.DisplayName,
            EvaluatorUserId = me!.Id,
            EvaluatorName = me.FullName,
            Summary = summary
        };
        evaluation.Scores.Add(new CriterionScore
        {
            EvaluationCriterionId = criterionId,
            NumericValue = score,
            Notes = notes
        });
        if (!string.IsNullOrWhiteSpace(feedbackText))
            evaluation.Feedback.Add(new FeedbackItem { Kind = feedbackKind, Text = feedbackText });
        if (hfType.HasValue && !string.IsNullOrWhiteSpace(hfObs))
        {
            evaluation.HumanFactorObservations.Add(new HumanFactorObservation
            {
                Factor = hfType.Value,
                SpecialistUserId = me.Id,
                SpecialistName = me.FullName,
                Observation = hfObs,
                Score = hfScore
            });
        }
        _db.PerformanceEvaluations.Add(evaluation);
        await _db.SaveChangesAsync();
        await _audit.LogAsync(AuditAction.EvaluationRecorded, $"Evaluación de {participant.DisplayName} por {me.FullName}", "PerformanceEvaluation", evaluation.Id.ToString());
        return RedirectToAction("Details", "Sessions", new { id = sessionId });
    }
}

[Authorize]
public class EvidenceController : Controller
{
    private readonly AppDbContext _db;
    private readonly EvidenceStorage _storage;
    private readonly AuditService _audit;
    private readonly IConfiguration _config;
    private readonly UserManager<ApplicationUser> _users;

    public EvidenceController(AppDbContext db, EvidenceStorage storage, AuditService audit, IConfiguration config, UserManager<ApplicationUser> users)
    {
        _db = db;
        _storage = storage;
        _audit = audit;
        _config = config;
        _users = users;
    }

    [Authorize(Policy = "Instructors")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Upload(Guid sessionId, IFormFile file, EvidenceType type, Guid? competencyId, Guid? criterionId, Guid? observationId, Guid? stepId)
    {
        if (file is null || file.Length == 0) return BadRequest("Archivo requerido");
        var me = await _users.GetUserAsync(User);
        var saved = await _storage.SaveAsync(file);
        _db.EvidenceItems.Add(new EvidenceItem
        {
            TrainingSessionId = sessionId,
            Type = type,
            FileName = file.FileName,
            ContentType = file.ContentType,
            StoragePath = saved.relativePath,
            SizeBytes = saved.size,
            CompetencyId = competencyId,
            EvaluationCriterionId = criterionId,
            InstructorObservationId = observationId,
            SequenceStepId = stepId,
            UploadedByUserId = me!.Id,
            UploadedByName = me.FullName,
            IsSensitive = true
        });
        await _db.SaveChangesAsync();
        await _audit.LogAsync(AuditAction.ContentChange, $"Evidencia {file.FileName}", "EvidenceItem", sessionId.ToString());
        return RedirectToAction("Details", "Sessions", new { id = sessionId });
    }

    public async Task<IActionResult> Download(Guid id)
    {
        var item = await _db.EvidenceItems.FindAsync(id);
        if (item is null) return NotFound();
        var restrict = _config.GetValue("Security:RestrictSensitiveDownloads", true);
        if (restrict && item.IsSensitive && User.IsInRole(nameof(AppRoles.Estudiante)))
        {
            await _audit.LogAsync(AuditAction.AccessDenied, "Intento de descarga de evidencia sensible", "EvidenceItem", id.ToString());
            return Forbid();
        }
        await _audit.LogAsync(AuditAction.FileDownload, item.FileName, "EvidenceItem", id.ToString());
        var path = _storage.GetFullPath(item.StoragePath);
        return PhysicalFile(path, item.ContentType, item.FileName);
    }
}
