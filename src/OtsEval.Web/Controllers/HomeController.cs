using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OtsEval.Domain;
using OtsEval.Infrastructure.Data;

namespace OtsEval.Web.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _db;

    public HomeController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var sessions = await _db.TrainingSessions.AsNoTracking().ToListAsync();
        var evals = await _db.PerformanceEvaluations.Include(e => e.Scores).AsNoTracking().ToListAsync();
        var scores = evals.SelectMany(e => e.Scores).Where(s => s.NumericValue.HasValue).ToList();
        ViewBag.SessionCount = sessions.Count;
        ViewBag.Completed = sessions.Count(s => s.Status == SessionStatus.Completada);
        ViewBag.EvalCount = evals.Count;
        ViewBag.AvgScore = scores.Count == 0 ? 0 : Math.Round(scores.Average(s => s.NumericValue!.Value), 2);
        ViewBag.CompetentPct = scores.Count == 0 ? 0 : Math.Round(100m * scores.Count(s => s.NumericValue >= 3) / scores.Count, 1);
        var recent = await _db.TrainingSessions
            .Include(s => s.Scenario)
            .AsNoTracking()
            .ToListAsync();
        ViewBag.RecentSessions = recent.OrderByDescending(s => s.StartsAt).Take(8).ToList();
        ViewBag.Competencies = await _db.Competencies.AsNoTracking().Where(c => c.IsActive).ToListAsync();
        ViewBag.OperatorCount = await _db.OperatorProfiles.CountAsync();
        ViewBag.OpenGaps = await _db.CompetencyGaps.CountAsync(g => g.ClosedOn == null);
        var trainingHours = await _db.TrainingRecords.AsNoTracking().Select(t => t.Hours).ToListAsync();
        ViewBag.TrainingHours = trainingHours.Sum();
        ViewBag.CourseCount = await _db.VirtualCourses.CountAsync(c => c.IsPublished);
        ViewBag.LmsEnrollments = await _db.CourseEnrollments.CountAsync();
        return View();
    }

    public IActionResult Error() => View();
}
