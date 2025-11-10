using Khymeia.Api.Data;

namespace Khymeia.Api;

public interface IOutboxWriter
{
    Task EnqueueAsync(string type, string payload);
}

public sealed class OutboxWriter : IOutboxWriter
{
    private readonly KhymeiaDbContext _db;
    public OutboxWriter(KhymeiaDbContext db) => _db = db;

    public async Task EnqueueAsync(string type, string payload)
    {
        var msg = new Outbox
        {
            Type = type,
            Payload = payload,
            NextAttemptAt = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow
        };
        _db.Outboxes.Add(msg);
        await _db.SaveChangesAsync();
    }
}
