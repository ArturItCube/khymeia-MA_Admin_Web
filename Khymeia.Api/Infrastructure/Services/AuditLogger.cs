using Khymeia.Api.Data;

namespace Khymeia.Api;

public interface IAuditLogger
{
    Task LogAsync(string actionType, int? userId, string? targetEntityId, bool succeeded, int? httpStatus, string? detailsJson = null);
}

public sealed class AuditLogger : IAuditLogger
{
    private readonly KhymeiaDbContext _db;
    public AuditLogger(KhymeiaDbContext db) => _db = db;

    public async Task LogAsync(string actionType, int? userId, string? targetEntityId, bool succeeded, int? httpStatus, string? detailsJson = null)
    {
        var log = new AuditLog
        {
            ActionType = actionType,
            UserId = userId,
            TargetEntityId = targetEntityId,
            Succeeded = succeeded,
            HttpStatus = httpStatus,
            Timestamp = DateTime.UtcNow,
            DetailsJson = detailsJson
        };
        _db.AuditLogs.Add(log);
        await _db.SaveChangesAsync();
    }
}
