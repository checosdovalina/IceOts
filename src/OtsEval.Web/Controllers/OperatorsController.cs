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

[Authorize]
public class OperatorsController : Controller
{
    private readonly AppDbContext _db;
    private readonly UserManager<ApplicationUser> _users;
    private readonly AuditService _audit;

    public OperatorsController(AppDbContext db, UserManager<ApplicationUser> users, AuditService audit)
    {
        _db = db;
        _users = users;
        _audit = audit;
    }

    [Authorize(Policy = "Audit")]
    public async Task<IActionResult> Index()
    {
        var items = await _db.OperatorProfiles
            .Include(p => p.Gaps)
            .Include(p => p.Trainings)
            .Include(p => p.Simulations)
            .OrderBy(p => p.FullName)
            .AsNoTracking()
            .ToListAsync();
        return View(items);
    }

    public async Task<IActionResult> Details(Guid id)
    {
        var profile = await Load(id);
        if (profile is null) return NotFound();
        if (!CanView(profile)) return Forbid();
        ViewBag.Competencies = await _db.Competencies.Where(c => c.IsActive).OrderBy(c => c.Code).ToListAsync();
        ViewBag.CanEdit = IsPersonnel();
        ViewBag.CanRegisterOperational = IsPersonnel() || profile.UserId == _users.GetUserId(User);
        ViewBag.ShowSensitive = IsPersonnel() || profile.UserId == _users.GetUserId(User);
        return View(profile);
    }

    [Authorize(Policy = "Personnel")]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        ViewBag.Students = await _users.GetUsersInRoleAsync(nameof(AppRoles.Estudiante));
        return View();
    }

    [Authorize(Policy = "Personnel")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string userId, string profession, string academicTitles, JobRoleKind jobRole, DateTime? hireDate, string? employeeNumber)
    {
        async Task<IActionResult> Redisplay()
        {
            ViewBag.Students = await _users.GetUsersInRoleAsync(nameof(AppRoles.Estudiante));
            return View();
        }

        if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(profession) || string.IsNullOrWhiteSpace(academicTitles))
        {
            ModelState.AddModelError(string.Empty, "El operador, la profesión y los títulos académicos son obligatorios.");
            return await Redisplay();
        }

        var user = await _users.FindByIdAsync(userId);
        if (user is null) return NotFound();
        if (await _db.OperatorProfiles.AnyAsync(p => p.UserId == userId))
        {
            ModelState.AddModelError(string.Empty, "Ese usuario ya tiene expediente.");
            return await Redisplay();
        }

        var profile = new OperatorProfile
        {
            UserId = user.Id,
            FullName = user.FullName,
            EmployeeNumber = employeeNumber,
            Profession = profession,
            AcademicTitles = academicTitles,
            JobRole = jobRole,
            HireDate = hireDate
        };
        _db.OperatorProfiles.Add(profile);
        await _db.SaveChangesAsync();
        await _audit.LogAsync(AuditAction.ContentChange, $"Alta de expediente {profile.FullName}.", "OperatorProfile", profile.Id.ToString());
        return RedirectToAction(nameof(Details), new { id = profile.Id });
    }

    [Authorize(Policy = "Personnel")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddCompetency(Guid id, Guid competencyId, decimal requiredLevel, decimal? currentLevel)
    {
        _db.JobCompetencyAssignments.Add(new JobCompetencyAssignment
        {
            OperatorProfileId = id,
            CompetencyId = competencyId,
            RequiredLevel = requiredLevel,
            CurrentLevel = currentLevel
        });
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize(Policy = "Personnel")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddGap(Guid id, Guid? competencyId, GapSource source, bool isHardSkill, string description, DateTime? identifiedOn, string? evidenceNote, string? attentionPlan)
    {
        if (string.IsNullOrWhiteSpace(description) || string.IsNullOrWhiteSpace(attentionPlan))
        {
            ModelState.AddModelError(string.Empty, "La brecha requiere descripción y plan de atención.");
            var current = await Load(id);
            if (current is null) return NotFound();
            ViewBag.Competencies = await _db.Competencies.Where(c => c.IsActive).OrderBy(c => c.Code).ToListAsync();
            ViewBag.CanEdit = true;
            ViewBag.ShowSensitive = true;
            ViewBag.CanRegisterOperational = true;
            return View(nameof(Details), current);
        }

        // Histórico: cada registro se agrega; no se cierra ni se sobrescribe una brecha previa.
        _db.CompetencyGaps.Add(new CompetencyGap
        {
            OperatorProfileId = id,
            CompetencyId = competencyId,
            Source = source,
            IsHardSkill = isHardSkill,
            Description = description,
            EvidenceNote = evidenceNote,
            AttentionPlan = attentionPlan,
            IdentifiedOn = identifiedOn ?? DateTime.UtcNow.Date
        });
        await _db.SaveChangesAsync();
        await _audit.LogAsync(AuditAction.ContentChange, "Brecha de competencia registrada.", "CompetencyGap", id.ToString());
        return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize(Policy = "Personnel")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddTraining(Guid id, string title, decimal hours, TrainingModality modality, TrainingOrigin origin, string instructorOrCompany, string trainingAxis, string module, CertificateKind certificateKind, DateTime? issuedOn, DateTime? expiresOn)
    {
        if (string.IsNullOrWhiteSpace(title) || hours <= 0 || string.IsNullOrWhiteSpace(trainingAxis) || string.IsNullOrWhiteSpace(module))
        {
            ModelState.AddModelError(string.Empty, "La capacitación requiere título, horas, eje y módulo.");
            return await Details(id);
        }

        if (certificateKind != CertificateKind.SinCertificado && !expiresOn.HasValue)
        {
            ModelState.AddModelError(string.Empty, "El certificado requiere fecha de vigencia.");
            return await Details(id);
        }

        _db.TrainingRecords.Add(new TrainingRecord
        {
            OperatorProfileId = id,
            Title = title,
            Hours = hours,
            Modality = modality,
            Origin = origin,
            InstructorOrCompany = instructorOrCompany,
            TrainingAxis = trainingAxis,
            Module = module,
            CertificateKind = certificateKind,
            IssuedOn = issuedOn,
            ExpiresOn = expiresOn
        });
        await _db.SaveChangesAsync();
        await _audit.LogAsync(AuditAction.ContentChange, $"Capacitación '{title}' registrada.", "TrainingRecord", id.ToString());
        return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize(Policy = "Personnel")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddSimulation(Guid id, decimal hours, string trainingAxis, string module, string? impactIndicator, string? impactValue)
    {
        if (hours <= 0 || string.IsNullOrWhiteSpace(trainingAxis) || string.IsNullOrWhiteSpace(module) || string.IsNullOrWhiteSpace(impactIndicator) || string.IsNullOrWhiteSpace(impactValue))
        {
            ModelState.AddModelError(string.Empty, "La simulación OTS requiere horas, eje, módulo e indicador de impacto.");
            return await Details(id);
        }

        _db.OtsSimulationRecords.Add(new OtsSimulationRecord
        {
            OperatorProfileId = id,
            Hours = hours,
            TrainingAxis = trainingAxis,
            Module = module,
            ImpactIndicator = impactIndicator,
            ImpactValue = impactValue
        });
        await _db.SaveChangesAsync();
        await _audit.LogAsync(AuditAction.ContentChange, "Simulación OTS registrada.", "OtsSimulationRecord", id.ToString());
        return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize(Policy = "Personnel")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddImpact(Guid id, string indicatorName, string value, string period, string? notes)
    {
        _db.TrainingImpactRecords.Add(new TrainingImpactRecord
        {
            OperatorProfileId = id,
            IndicatorName = indicatorName,
            Value = value,
            Period = period,
            Notes = notes
        });
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddEvent(Guid id, OperationalEventKind kind, DateTime occurredAt, string description)
    {
        if (!await CanMutateOperationalAsync(id)) return Forbid();
        _db.OperationalEventRecords.Add(new OperationalEventRecord
        {
            OperatorProfileId = id,
            Kind = kind,
            OccurredAt = new DateTimeOffset(DateTime.SpecifyKind(occurredAt, DateTimeKind.Local)),
            Description = description
        });
        await _db.SaveChangesAsync();
        await _audit.LogAsync(AuditAction.ContentChange, $"Evento operativo {kind} registrado.", "OperationalEventRecord", id.ToString());
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddError(Guid id, DateTime occurredAt, string description, string? severity)
    {
        if (!await CanMutateOperationalAsync(id)) return Forbid();
        _db.OperationalErrorRecords.Add(new OperationalErrorRecord
        {
            OperatorProfileId = id,
            OccurredAt = new DateTimeOffset(DateTime.SpecifyKind(occurredAt, DateTimeKind.Local)),
            Description = description,
            Severity = severity,
            IsSensitive = true
        });
        await _db.SaveChangesAsync();
        await _audit.LogAsync(AuditAction.ContentChange, "Error operativo sensible registrado.", "OperationalErrorRecord", id.ToString());
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddNonCompliance(Guid id, DateTime occurredAt, string manualRequirement, string description)
    {
        if (!await CanMutateOperationalAsync(id)) return Forbid();
        _db.ManualNonComplianceRecords.Add(new ManualNonComplianceRecord
        {
            OperatorProfileId = id,
            OccurredAt = new DateTimeOffset(DateTime.SpecifyKind(occurredAt, DateTimeKind.Local)),
            ManualRequirement = manualRequirement,
            Description = description,
            IsSensitive = true
        });
        await _db.SaveChangesAsync();
        await _audit.LogAsync(AuditAction.ContentChange, "Incumplimiento del Manual de Operación registrado.", "ManualNonComplianceRecord", id.ToString());
        return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize(Policy = "Personnel")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddVisit(Guid id, FacilityKind facilityKind, string facilityName, DateTime visitedOn, decimal? hours, string? notes)
    {
        _db.TechnicalVisits.Add(new TechnicalVisit
        {
            OperatorProfileId = id,
            FacilityKind = facilityKind,
            FacilityName = facilityName,
            VisitedOn = visitedOn,
            Hours = hours,
            Notes = notes
        });
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize(Policy = "Personnel")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddExperience(Guid id, ExperienceArea area, DateTime startedOn, DateTime? endedOn, string? positionTitle, string? facilityName)
    {
        if (string.IsNullOrWhiteSpace(positionTitle) || string.IsNullOrWhiteSpace(facilityName))
        {
            ModelState.AddModelError(string.Empty, "La experiencia requiere puesto e instalación.");
            return await Details(id);
        }

        _db.PositionExperiences.Add(new PositionExperience
        {
            OperatorProfileId = id,
            Area = area,
            StartedOn = startedOn,
            EndedOn = endedOn,
            PositionTitle = positionTitle,
            FacilityName = facilityName
        });
        await _db.SaveChangesAsync();
        await _audit.LogAsync(AuditAction.ContentChange, "Experiencia de puesto registrada.", "PositionExperience", id.ToString());
        return RedirectToAction(nameof(Details), new { id });
    }

    private bool IsPersonnel() =>
        User.IsInRole(nameof(AppRoles.Administrador))
        || User.IsInRole(nameof(AppRoles.Instructor))
        || User.IsInRole(nameof(AppRoles.AuditorJefatura));

    private bool CanView(OperatorProfile profile)
    {
        if (IsPersonnel())
            return true;
        return profile.UserId == _users.GetUserId(User);
    }

    private async Task<bool> CanMutateOperationalAsync(Guid profileId)
    {
        if (IsPersonnel()) return true;
        var profile = await _db.OperatorProfiles.AsNoTracking().FirstOrDefaultAsync(p => p.Id == profileId);
        return profile is not null && profile.UserId == _users.GetUserId(User);
    }

    private Task<OperatorProfile?> Load(Guid id) =>
        _db.OperatorProfiles
            .Include(p => p.Competencies).ThenInclude(c => c.Competency)
            .Include(p => p.Gaps).ThenInclude(g => g.Competency)
            .Include(p => p.Trainings)
            .Include(p => p.Simulations).ThenInclude(s => s.TrainingSession)
            .Include(p => p.Impacts)
            .Include(p => p.Events)
            .Include(p => p.Errors)
            .Include(p => p.ManualNonCompliances)
            .Include(p => p.Visits)
            .Include(p => p.Experiences)
            .FirstOrDefaultAsync(p => p.Id == id);
}
