using Khymeia.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Khymeia.Api.Controllers;

[ApiController]
[Route("api/push-devices")]
public sealed class PushDevicesController : ControllerBase
{
    private readonly KhymeiaDbContext _db;
    public PushDevicesController(KhymeiaDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetMine([FromQuery] int? userId)
    {
        var uid = userId ?? await ResolveUserIdAsync();
        if (uid is null) return BadRequest("Specify userId or set X-Debug-UserId/X-Debug-Oid.");

        var items = await _db.PushDevices.AsNoTracking()
            .Where(d => d.UserId == uid.Value && !d.IsRevoked)
            .OrderByDescending(d => d.LastSeenAt)
            .ToListAsync();

        return Ok(items);
    }

    private async Task<int?> ResolveUserIdAsync()
    {
        var oid = User.FindFirst("oid")?.Value ?? Request.Headers["X-Debug-Oid"].FirstOrDefault();
        if (!string.IsNullOrEmpty(oid))
        {
            var u = await _db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.EntraIdObjectId == oid && !x.IsDeleted);
            if (u != null) return u.Id;
        }
        if (int.TryParse(Request.Headers["X-Debug-UserId"].FirstOrDefault(), out var id)) return id;
        return null;
    }

    public sealed record RegisterDeviceDto(string Provider, string Token, string? DeviceId, string? Platform);

    [HttpPost]
    public async Task<IActionResult> Register([FromBody] RegisterDeviceDto dto, [FromQuery] int? userId)
    {
        var uid = userId ?? await ResolveUserIdAsync();
        if (uid is null) return Problem(statusCode: 401, title: "Unauthorized");

        var existing = await _db.PushDevices.FirstOrDefaultAsync(d => d.UserId == uid.Value && d.Token == dto.Token);
        if (existing == null)
        {
            existing = new PushDevice
            {
                UserId = uid.Value,
                Provider = dto.Provider,
                Token = dto.Token,
                DeviceId = dto.DeviceId,
                Platform = dto.Platform,
                CreatedAt = DateTime.UtcNow,
                LastSeenAt = DateTime.UtcNow,
                IsRevoked = false
            };
            _db.PushDevices.Add(existing);
        }
        else
        {
            existing.DeviceId = dto.DeviceId;
            existing.Platform = dto.Platform;
            existing.LastSeenAt = DateTime.UtcNow;
            existing.IsRevoked = false;
        }
        await _db.SaveChangesAsync();
        return Ok(new { existing.Id });
    }

}
