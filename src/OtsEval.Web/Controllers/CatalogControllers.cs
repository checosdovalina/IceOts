using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OtsEval.Domain;
using OtsEval.Domain.Entities;
using OtsEval.Infrastructure.Data;

namespace OtsEval.Web.Controllers;

[Authorize(Policy = "Instructors")]
public class CriteriaController : Controller
{
    private readonly AppDbContext _db;
    public CriteriaController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var items = await _db.EvaluationCriteria
            .Include(c => c.Competency)
            .Include(c => c.RegulatorySource)
            .Include(c => c.Behaviors)
            .AsNoTracking()
            .OrderBy(c => c.Code)
            .ToListAsync();
        return View(items);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await FillLists();
        return View(new EvaluationCriterion());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EvaluationCriterion model, string? behavior1, string? measure1)
    {
        if (!ModelState.IsValid)
        {
            await FillLists();
            return View(model);
        }
        if (!string.IsNullOrWhiteSpace(behavior1))
        {
            model.Behaviors.Add(new ObservableBehavior
            {
                Description = behavior1,
                MeasurementHint = measure1 ?? string.Empty
            });
        }
        _db.EvaluationCriteria.Add(model);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task FillLists()
    {
        ViewBag.Competencies = await _db.Competencies.OrderBy(c => c.Name).ToListAsync();
        ViewBag.Sources = await _db.RegulatorySources.OrderBy(s => s.Code).ToListAsync();
        ViewBag.Scales = await _db.RatingScales.OrderBy(s => s.Name).ToListAsync();
    }
}

[Authorize(Policy = "Personnel")]
public class CatalogController : Controller
{
    private readonly AppDbContext _db;
    public CatalogController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Competencies()
    {
        ViewBag.Positions = await _db.JobPositions
            .Include(p => p.Competencies).ThenInclude(c => c.Competency)
            .OrderBy(p => p.Code)
            .ToListAsync();
        return View(await _db.Competencies.OrderBy(c => c.Code).ToListAsync());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCompetency(string code, string name, CompetencyKind kind, string catalogVersion, bool isHumanFactor, HumanFactorType? humanFactorType)
    {
        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(name))
            return RedirectToAction(nameof(Competencies));

        _db.Competencies.Add(new Competency
        {
            Code = code.Trim(),
            Name = name.Trim(),
            Kind = kind,
            CatalogVersion = string.IsNullOrWhiteSpace(catalogVersion) ? "1.0" : catalogVersion.Trim(),
            IsHumanFactor = isHumanFactor || kind == CompetencyKind.Conductual,
            HumanFactorType = humanFactorType
        });
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Competencies));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateJobPosition(string code, string name, JobRoleKind jobRole)
    {
        _db.JobPositions.Add(new JobPosition { Code = code.Trim(), Name = name.Trim(), JobRole = jobRole });
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Competencies));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MapPositionCompetency(Guid jobPositionId, Guid competencyId, decimal requiredLevel)
    {
        if (!await _db.JobPositionCompetencies.AnyAsync(x => x.JobPositionId == jobPositionId && x.CompetencyId == competencyId))
        {
            _db.JobPositionCompetencies.Add(new JobPositionCompetency
            {
                JobPositionId = jobPositionId,
                CompetencyId = competencyId,
                RequiredLevel = requiredLevel
            });
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Competencies));
    }

    public async Task<IActionResult> Objectives() =>
        View(await _db.TrainingObjectives.Include(o => o.Competency).Include(o => o.Parent).OrderBy(o => o.Code).ToListAsync());

    public async Task<IActionResult> Regulations() =>
        View(await _db.RegulatorySources.OrderBy(r => r.Code).ToListAsync());

    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Forms() =>
        View(await _db.DynamicForms.Include(f => f.Fields).OrderBy(f => f.Code).ToListAsync());

    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddField(Guid formId, string key, string label, FieldDataType dataType)
    {
        _db.DynamicFormFields.Add(new DynamicFormField
        {
            DynamicFormId = formId,
            Key = key,
            Label = label,
            DataType = dataType,
            SortOrder = await _db.DynamicFormFields.CountAsync(f => f.DynamicFormId == formId) + 1
        });
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Forms));
    }
}

[Authorize(Policy = "Instructors")]
public class ExercisesController : Controller
{
    private readonly AppDbContext _db;
    public ExercisesController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index() =>
        View(await _db.Exercises.Include(e => e.Sequences).ThenInclude(s => s.Steps).Include(e => e.Objectives).AsNoTracking().ToListAsync());

    public async Task<IActionResult> Details(Guid id)
    {
        var item = await _db.Exercises
            .Include(e => e.Sequences).ThenInclude(s => s.Steps)
            .Include(e => e.Objectives).ThenInclude(o => o.TrainingObjective)
            .FirstOrDefaultAsync(e => e.Id == id);
        if (item is null) return NotFound();
        ViewBag.Objectives = await _db.TrainingObjectives.OrderBy(o => o.Code).ToListAsync();
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string code, string name, string? description)
    {
        _db.Exercises.Add(new Exercise { Code = code, Name = name, Description = description });
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddSequence(Guid exerciseId, string name)
    {
        _db.TrainingSequences.Add(new TrainingSequence { ExerciseId = exerciseId, Name = name });
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id = exerciseId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddStep(Guid sequenceId, Guid exerciseId, int order, string title, string? initialConditions, string? eventDescription, string? instructorAction, string? expectedOperatorAction)
    {
        _db.SequenceSteps.Add(new SequenceStep
        {
            TrainingSequenceId = sequenceId,
            Order = order,
            Title = title,
            InitialConditions = initialConditions,
            EventDescription = eventDescription,
            InstructorAction = instructorAction,
            ExpectedOperatorAction = expectedOperatorAction
        });
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id = exerciseId });
    }
}

[Authorize(Policy = "Instructors")]
public class ScenariosController : Controller
{
    private readonly AppDbContext _db;
    public ScenariosController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index() =>
        View(await _db.Scenarios.Include(s => s.Exercise).ToListAsync());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string code, string name, Guid? exerciseId)
    {
        _db.Scenarios.Add(new Scenario { Code = code, Name = name, ExerciseId = exerciseId });
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
