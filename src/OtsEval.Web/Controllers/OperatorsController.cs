using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OtsEval.Domain;
using OtsEval.Domain.Entities;
using OtsEval.Infrastructure.Data;
using OtsEval.Infrastructure.Identity;

namespace OtsEval.Web.Controllers;

[Authorize]
public class OperatorsController : Controller
{
    private readonly AppDbContext _db;
    private readonly UserManager<ApplicationUser> _users;

    public OperatorsController(AppDbContext db, UserManager<ApplicationUser> users)
    {
        _db = db;
        _users = users;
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
        ViewBag.CanEdit = User.IsInRole(nameof(AppRoles.Administrador)) || User.IsInRole(nameof(AppRoles.Instructor));
        ViewBag.ShowSensitive = ViewBag.CanEdit || User.IsInRole(nameof(AppRoles.AuditorJefatura));
        return View(profile);
    }

    [Authorize(Policy = "Instructors")]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        ViewBag.Students = await _users.GetUsersInRoleAsync(nameof(AppRoles.Estudiante));
        return View();
    }

    [Authorize(Policy = "Instructors")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string userId, string profession, string academicTitles, JobRoleKind jobRole, DateTime? hireDate, string? employeeNumber)
    {
        async Task<IActionResult> Redisplay()
        {
            ViewBag.Students = await _users.GetUsersInRoleAsync(nameof(AppRoles.Estudiante));
            return View();
        }

        if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(profession))
        {
            ModelState.AddModelError(string.Empty, "El operador y la profesión son obligatorios.");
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
        return RedirectToAction(nameof(Details), new { id = profile.Id });
    }

    [Authorize(Policy = "Instructors")]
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

    [Authorize(Policy = "Instructors")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddGap(Guid id, Guid? competencyId, GapSource source, bool isHardSkill, string description)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            ModelState.AddModelError(string.Empty, "La descripción de la brecha es obligatoria.");
            var current = await Load(id);
            if (current is null) return NotFound();
            ViewBag.Competencies = await _db.Competencies.Where(c => c.IsActive).OrderBy(c => c.Code).ToListAsync();
            ViewBag.CanEdit = true;
            ViewBag.ShowSensitive = true;
            return View(nameof(Details), current);
        }

        // Histórico: cada registro se agrega; no se cierra ni se sobrescribe una brecha previa.
        _db.CompetencyGaps.Add(new CompetencyGap
        {
            OperatorProfileId = id,
            CompetencyId = competencyId,
            Source = source,
            IsHardSkill = isHardSkill,
            Description = description
        });
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize(Policy = "Instructors")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddTraining(Guid id, string title, decimal hours, TrainingModality modality, TrainingOrigin origin, string instructorOrCompany, string trainingAxis, string module, CertificateKind certificateKind, DateTime? issuedOn, DateTime? expiresOn)
    {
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
        return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize(Policy = "Instructors")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddSimulation(Guid id, decimal hours, string trainingAxis, string module)
    {
        _db.OtsSimulationRecords.Add(new OtsSimulationRecord
        {
            OperatorProfileId = id,
            Hours = hours,
            TrainingAxis = trainingAxis,
            Module = module
        });
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize(Policy = "Instructors")]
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

    [Authorize(Policy = "Instructors")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddEvent(Guid id, OperationalEventKind kind, DateTime occurredAt, string description)
    {
        _db.OperationalEventRecords.Add(new OperationalEventRecord
        {
            OperatorProfileId = id,
            Kind = kind,
            OccurredAt = new DateTimeOffset(DateTime.SpecifyKind(occurredAt, DateTimeKind.Local)),
            Description = description
        });
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize(Policy = "Instructors")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddError(Guid id, DateTime occurredAt, string description, string? severity)
    {
        _db.OperationalErrorRecords.Add(new OperationalErrorRecord
        {
            OperatorProfileId = id,
            OccurredAt = new DateTimeOffset(DateTime.SpecifyKind(occurredAt, DateTimeKind.Local)),
            Description = description,
            Severity = severity,
            IsSensitive = true
        });
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize(Policy = "Instructors")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddNonCompliance(Guid id, DateTime occurredAt, string manualRequirement, string description)
    {
        _db.ManualNonComplianceRecords.Add(new ManualNonComplianceRecord
        {
            OperatorProfileId = id,
            OccurredAt = new DateTimeOffset(DateTime.SpecifyKind(occurredAt, DateTimeKind.Local)),
            ManualRequirement = manualRequirement,
            Description = description,
            IsSensitive = true
        });
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize(Policy = "Instructors")]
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

    [Authorize(Policy = "Instructors")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddExperience(Guid id, ExperienceArea area, DateTime startedOn, DateTime? endedOn, string? positionTitle)
    {
        _db.PositionExperiences.Add(new PositionExperience
        {
            OperatorProfileId = id,
            Area = area,
            StartedOn = startedOn,
            EndedOn = endedOn,
            PositionTitle = positionTitle
        });
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id });
    }

    private bool CanView(OperatorProfile profile)
    {
        if (User.IsInRole(nameof(AppRoles.Administrador)) || User.IsInRole(nameof(AppRoles.Instructor)) || User.IsInRole(nameof(AppRoles.AuditorJefatura)))
            return true;
        return profile.UserId == _users.GetUserId(User);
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
