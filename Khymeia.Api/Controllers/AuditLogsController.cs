using Khymeia.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Khymeia.Api.Controllers;

[ApiController]
[Route("api/audit-logs")]
public sealed class AuditLogsController : ControllerBase
{
    private readonly KhymeiaDbContext _db;
    public AuditLogsController(KhymeiaDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> Query([FromQuery] DateTime? fromUtc, [FromQuery] DateTime? toUtc,
                                           [FromQuery] int? userId, [FromQuery] string? actionType,
                                           [FromQuery] int page = 1, [FromQuery] int pageSize = 100)
    {
        var q = _db.AuditLogs.AsNoTracking().AsQueryable();
        if (fromUtc.HasValue) q = q.Where(a => a.Timestamp >= fromUtc);
        if (toUtc.HasValue) q = q.Where(a => a.Timestamp <= toUtc);
        if (userId.HasValue) q = q.Where(a => a.UserId == userId);
        if (!string.IsNullOrWhiteSpace(actionType)) q = q.Where(a => a.ActionType == actionType);

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(a => a.Timestamp)
                           .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return Ok(new { total, items });
    }

    [HttpGet("export")]
    public async Task<IActionResult> Export([FromQuery] DateTime? fromUtc, [FromQuery] DateTime? toUtc)
    {
        var q = _db.AuditLogs.AsNoTracking().AsQueryable();
        if (fromUtc.HasValue) q = q.Where(a => a.Timestamp >= fromUtc);
        if (toUtc.HasValue) q = q.Where(a => a.Timestamp <= toUtc);

        var items = await q.OrderBy(a => a.Timestamp)
                           .Select(a => new { a.Timestamp, a.UserId, a.ActionType, a.TargetEntityId, a.Succeeded, a.HttpStatus, a.IpAddress })
                           .ToListAsync();
        return Ok(items);
    }
}
