using OtsEval.Domain;
using OtsEval.Domain.Entities;
using OtsEval.Infrastructure.Data;

namespace OtsEval.Web.Services;

public class AuditService
{
    private readonly AppDbContext _db;
    private readonly IHttpContextAccessor _http;

    public AuditService(AppDbContext db, IHttpContextAccessor http)
    {
        _db = db;
        _http = http;
    }

    public async Task LogAsync(AuditAction action, string details, string? entityType = null, string? entityId = null, string? userName = null)
    {
        var user = _http.HttpContext?.User;
        _db.AuditLogs.Add(new AuditLog
        {
            Action = action,
            UserId = user?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value,
            UserName = userName ?? user?.Identity?.Name,
            EntityType = entityType,
            EntityId = entityId,
            Details = details,
            IpAddress = _http.HttpContext?.Connection.RemoteIpAddress?.ToString()
        });
        await _db.SaveChangesAsync();
    }
}

public class EvidenceStorage
{
    private readonly IWebHostEnvironment _env;

    public EvidenceStorage(IWebHostEnvironment env) => _env = env;

    public async Task<(string relativePath, long size)> SaveAsync(IFormFile file)
    {
        var folder = Path.Combine(_env.ContentRootPath, "App_Data", "evidence", DateTime.UtcNow.ToString("yyyy/MM"));
        Directory.CreateDirectory(folder);
        var name = $"{Guid.NewGuid():N}{Path.GetExtension(file.FileName)}";
        var full = Path.Combine(folder, name);
        await using var stream = File.Create(full);
        await file.CopyToAsync(stream);
        var relative = Path.GetRelativePath(_env.ContentRootPath, full);
        return (relative, file.Length);
    }

    public string GetFullPath(string relative) => Path.Combine(_env.ContentRootPath, relative);
}
