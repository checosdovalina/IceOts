using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OtsEval.Domain;
using OtsEval.Domain.Entities;
using OtsEval.Infrastructure.Data;
using OtsEval.Web.Services;

namespace OtsEval.Web.Controllers;

[Authorize]
public class CoursesController : Controller
{
    private readonly AppDbContext _db;
    private readonly AuditService _audit;

    public CoursesController(AppDbContext db, AuditService audit)
    {
        _db = db;
        _audit = audit;
    }

    public async Task<IActionResult> Index()
    {
        var canAuthor = CanAuthor();
        var courses = await _db.VirtualCourses
            .Include(c => c.Enrollments)
            .Include(c => c.Modules).ThenInclude(m => m.Lessons)
            .AsNoTracking()
            .ToListAsync();
        if (!canAuthor)
            courses = courses.Where(c => c.IsPublished).ToList();

        var uid = UserId();
        ViewBag.Mine = await _db.CourseEnrollments
            .Include(e => e.Course)
            .Where(e => e.UserId == uid)
            .AsNoTracking()
            .ToListAsync();
        ViewBag.CanAuthor = canAuthor;
        return View(courses.OrderBy(c => c.Code).ToList());
    }

    public async Task<IActionResult> Details(Guid id)
    {
        var course = await LoadCourse(id);
        if (course is null) return NotFound();
        if (!course.IsPublished && !CanAuthor()) return NotFound();

        var enrollment = await _db.CourseEnrollments
            .Include(e => e.Lessons)
            .FirstOrDefaultAsync(e => e.VirtualCourseId == id && e.UserId == UserId());
        ViewBag.Enrollment = enrollment;
        ViewBag.CanAuthor = CanAuthor();
        ViewBag.Competencies = await _db.Competencies.Where(c => c.IsActive).OrderBy(c => c.Code).ToListAsync();
        return View(course);
    }

    [Authorize(Policy = "Instructors")]
    [HttpGet]
    public IActionResult Create() => View();

    [Authorize(Policy = "Instructors")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string code, string title, string summary, decimal hours, string trainingAxis, JobRoleKind targetRole, decimal passingPercent)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            ModelState.AddModelError(string.Empty, "El título es obligatorio.");
            return View();
        }

        var course = new VirtualCourse
        {
            Code = string.IsNullOrWhiteSpace(code) ? $"LMS-{DateTime.UtcNow:yyyyMMddHHmm}" : code.Trim(),
            Title = title.Trim(),
            Summary = summary ?? string.Empty,
            Hours = hours,
            TrainingAxis = trainingAxis ?? string.Empty,
            TargetRole = targetRole,
            PassingPercent = passingPercent <= 0 ? 70 : passingPercent,
            IsPublished = false
        };
        _db.VirtualCourses.Add(course);
        await _db.SaveChangesAsync();
        await _audit.LogAsync(AuditAction.ContentChange, $"Curso LMS creado {course.Code}");
        return RedirectToAction(nameof(Details), new { id = course.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Enroll(Guid id)
    {
        var course = await _db.VirtualCourses.FirstOrDefaultAsync(c => c.Id == id && c.IsPublished);
        if (course is null) return NotFound();

        var uid = UserId();
        if (!await _db.CourseEnrollments.AnyAsync(e => e.VirtualCourseId == id && e.UserId == uid))
        {
            var profile = await _db.OperatorProfiles.FirstOrDefaultAsync(p => p.UserId == uid);
            _db.CourseEnrollments.Add(new CourseEnrollment
            {
                VirtualCourseId = id,
                UserId = uid,
                OperatorProfileId = profile?.Id
            });
            await _db.SaveChangesAsync();
            await _audit.LogAsync(AuditAction.ContentChange, $"Inscripción LMS {course.Code}");
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    public async Task<IActionResult> Lesson(Guid id)
    {
        var lesson = await LoadLesson(id);
        if (lesson is null) return NotFound();
        var course = lesson.Module!.Course!;
        if (!course.IsPublished && !CanAuthor()) return NotFound();

        var enrollment = await _db.CourseEnrollments
            .Include(e => e.Lessons)
            .FirstOrDefaultAsync(e => e.VirtualCourseId == course.Id && e.UserId == UserId());
        if (enrollment is null && !CanAuthor())
            return RedirectToAction(nameof(Details), new { id = course.Id });

        ViewBag.Enrollment = enrollment;
        ViewBag.Progress = enrollment?.Lessons.FirstOrDefault(p => p.CourseLessonId == id);
        ViewBag.CanAuthor = CanAuthor();
        ViewBag.FlatLessons = FlatLessons(course);
        return View(lesson);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CompleteLesson(Guid id)
    {
        var lesson = await LoadLesson(id);
        if (lesson is null) return NotFound();
        if (lesson.Kind == LessonKind.Cuestionario)
            return RedirectToAction(nameof(Lesson), new { id });

        var enrollment = await RequireEnrollment(lesson.Module!.VirtualCourseId);
        if (enrollment is null) return RedirectToAction(nameof(Details), new { id = lesson.Module.VirtualCourseId });

        await MarkComplete(enrollment, lesson, score: null);
        await RecalcProgress(enrollment.Id);
        return RedirectToAction(nameof(Lesson), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SubmitQuiz(Guid id)
    {
        var lesson = await LoadLesson(id);
        if (lesson is null) return NotFound();
        if (lesson.Kind != LessonKind.Cuestionario)
            return RedirectToAction(nameof(Lesson), new { id });

        var enrollment = await RequireEnrollment(lesson.Module!.VirtualCourseId);
        if (enrollment is null) return RedirectToAction(nameof(Details), new { id = lesson.Module.VirtualCourseId });

        var questions = lesson.Questions.OrderBy(q => q.SortOrder).ToList();
        if (questions.Count == 0)
        {
            await MarkComplete(enrollment, lesson, 100);
            await RecalcProgress(enrollment.Id);
            return RedirectToAction(nameof(Lesson), new { id });
        }

        var correct = 0;
        foreach (var q in questions)
        {
            if (int.TryParse(Request.Form[$"q_{q.Id}"], out var ans) && ans == q.CorrectIndex)
                correct++;
        }

        var score = Math.Round(100m * correct / questions.Count, 1);
        await MarkComplete(enrollment, lesson, score);
        await RecalcProgress(enrollment.Id);
        TempData["QuizScore"] = score.ToString("0.#");
        return RedirectToAction(nameof(Lesson), new { id });
    }

    [Authorize(Policy = "Instructors")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddModule(Guid courseId, string title, string? description)
    {
        var course = await _db.VirtualCourses.Include(c => c.Modules).FirstOrDefaultAsync(c => c.Id == courseId);
        if (course is null) return NotFound();
        course.Modules.Add(new CourseModule
        {
            Title = title,
            Description = description,
            SortOrder = course.Modules.Count == 0 ? 1 : course.Modules.Max(m => m.SortOrder) + 1
        });
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id = courseId });
    }

    [Authorize(Policy = "Instructors")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddLesson(Guid moduleId, string title, string body, int minutes, LessonKind kind)
    {
        var module = await _db.CourseModules.Include(m => m.Lessons).FirstOrDefaultAsync(m => m.Id == moduleId);
        if (module is null) return NotFound();
        module.Lessons.Add(new CourseLesson
        {
            Title = title,
            Body = body ?? string.Empty,
            Minutes = minutes <= 0 ? 15 : minutes,
            Kind = kind,
            SortOrder = module.Lessons.Count == 0 ? 1 : module.Lessons.Max(l => l.SortOrder) + 1
        });
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id = module.VirtualCourseId });
    }

    [Authorize(Policy = "Instructors")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Publish(Guid id, bool publish)
    {
        var course = await _db.VirtualCourses.FindAsync(id);
        if (course is null) return NotFound();
        course.IsPublished = publish;
        await _db.SaveChangesAsync();
        await _audit.LogAsync(AuditAction.ContentChange, $"Curso {course.Code} publicado={publish}");
        return RedirectToAction(nameof(Details), new { id });
    }

    private bool CanAuthor() =>
        User.IsInRole(nameof(AppRoles.Administrador)) || User.IsInRole(nameof(AppRoles.Instructor));

    private string UserId() => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

    private Task<VirtualCourse?> LoadCourse(Guid id) =>
        _db.VirtualCourses
            .Include(c => c.Competencies).ThenInclude(x => x.Competency)
            .Include(c => c.Modules).ThenInclude(m => m.Lessons).ThenInclude(l => l.Questions)
            .Include(c => c.Enrollments)
            .FirstOrDefaultAsync(c => c.Id == id);

    private async Task<CourseLesson?> LoadLesson(Guid id)
    {
        var lesson = await _db.CourseLessons
            .Include(l => l.Questions)
            .Include(l => l.Module)
            .FirstOrDefaultAsync(l => l.Id == id);
        if (lesson?.Module is null) return lesson;
        await _db.Entry(lesson.Module).Reference(m => m.Course).LoadAsync();
        if (lesson.Module.Course is not null)
            await _db.Entry(lesson.Module.Course).Collection(c => c.Modules).Query().Include(m => m.Lessons).LoadAsync();
        return lesson;
    }

    private async Task<CourseEnrollment?> RequireEnrollment(Guid courseId)
    {
        return await _db.CourseEnrollments
            .Include(e => e.Lessons)
            .FirstOrDefaultAsync(e => e.VirtualCourseId == courseId && e.UserId == UserId());
    }

    private static List<CourseLesson> FlatLessons(VirtualCourse course) =>
        course.Modules.OrderBy(m => m.SortOrder).SelectMany(m => m.Lessons.OrderBy(l => l.SortOrder)).ToList();

    private async Task MarkComplete(CourseEnrollment enrollment, CourseLesson lesson, decimal? score)
    {
        var row = enrollment.Lessons.FirstOrDefault(p => p.CourseLessonId == lesson.Id)
                  ?? _db.LessonProgresses.Local.FirstOrDefault(p => p.EnrollmentId == enrollment.Id && p.CourseLessonId == lesson.Id);
        if (row is null)
        {
            row = new LessonProgress { EnrollmentId = enrollment.Id, CourseLessonId = lesson.Id };
            _db.LessonProgresses.Add(row);
            enrollment.Lessons.Add(row);
        }

        row.CompletedAt = DateTimeOffset.UtcNow;
        row.Attempts += 1;
        if (score.HasValue) row.Score = score;
        await _db.SaveChangesAsync();
    }

    private async Task RecalcProgress(Guid enrollmentId)
    {
        var enrollment = await _db.CourseEnrollments
            .Include(e => e.Lessons)
            .Include(e => e.Course)!.ThenInclude(c => c!.Modules).ThenInclude(m => m.Lessons)
            .FirstAsync(e => e.Id == enrollmentId);

        var total = enrollment.Course!.Modules.SelectMany(m => m.Lessons).Count();
        var done = enrollment.Lessons.Count(p => p.CompletedAt != null);
        enrollment.ProgressPercent = total == 0 ? 0 : Math.Round(100m * done / total, 1);

        var quizScores = enrollment.Lessons.Where(p => p.Score.HasValue).Select(p => p.Score!.Value).ToList();
        enrollment.QuizScore = quizScores.Count == 0 ? null : Math.Round(quizScores.Average(), 1);

        var passQuiz = enrollment.QuizScore is null || enrollment.QuizScore >= enrollment.Course.PassingPercent;
        if (total > 0 && done >= total && passQuiz)
        {
            enrollment.CompletedAt ??= DateTimeOffset.UtcNow;
            await EnsureTrainingRecord(enrollment);
            // ExpedienteRules: no cerrar brechas ni emitir CertificationRecord por completar el curso.
        }

        await _db.SaveChangesAsync();
    }

    private async Task EnsureTrainingRecord(CourseEnrollment enrollment)
    {
        if (enrollment.OperatorProfileId is null) return;
        var course = enrollment.Course!;
        var exists = await _db.TrainingRecords.AnyAsync(t =>
            t.OperatorProfileId == enrollment.OperatorProfileId && t.Title == course.Title && t.Modality == TrainingModality.Virtual);
        if (exists) return;

        _db.TrainingRecords.Add(new TrainingRecord
        {
            OperatorProfileId = enrollment.OperatorProfileId.Value,
            Title = course.Title,
            Hours = course.Hours,
            Modality = TrainingModality.Virtual,
            Origin = TrainingOrigin.Interna,
            InstructorOrCompany = "DOCSE / LMS Sitio AESE",
            TrainingAxis = course.TrainingAxis,
            Module = course.Code,
            CertificateKind = CertificateKind.Aprovechamiento,
            IssuedOn = DateTime.UtcNow.Date
        });
    }
}
