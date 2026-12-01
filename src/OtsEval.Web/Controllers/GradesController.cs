using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OtsEval.Domain;
using OtsEval.Infrastructure.Data;

namespace OtsEval.Web.Controllers;

[Authorize]
public class GradesController : Controller
{
    private readonly AppDbContext _db;

    public GradesController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "Calificaciones";
        var uid = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var staff = User.IsInRole(nameof(AppRoles.Administrador))
                    || User.IsInRole(nameof(AppRoles.Instructor))
                    || User.IsInRole(nameof(AppRoles.AuditorJefatura));

        var enrollments = _db.CourseEnrollments
            .Include(e => e.Course)
            .AsNoTracking()
            .AsQueryable();
        if (!staff)
            enrollments = enrollments.Where(e => e.UserId == uid);

        var evaluations = _db.PerformanceEvaluations
            .Include(e => e.Scores)
            .AsNoTracking()
            .AsQueryable();
        if (!staff)
            evaluations = evaluations.Where(e => e.ParticipantUserId == uid);

        ViewBag.Staff = staff;
        var evalList = await evaluations.ToListAsync();
        ViewBag.Evaluations = evalList
            .OrderByDescending(e => e.EvaluatedAt)
            .Take(200)
            .ToList();
        var enrollmentList = await enrollments.ToListAsync();
        return View(enrollmentList.OrderByDescending(e => e.EnrolledAt).Take(200).ToList());
    }
}
