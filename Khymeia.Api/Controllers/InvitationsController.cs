using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Khymeia.Api.Data;

namespace Khymeia.Api.Controllers;

[ApiController]
[Route("api/invitations")]
public sealed class InvitationsController : ControllerBase
{
    private readonly KhymeiaDbContext _db;
    private readonly IOutboxWriter _outbox;
    private readonly IAuditLogger _audit;

    public InvitationsController(KhymeiaDbContext db, IOutboxWriter outbox, IAuditLogger audit)
    {
        _db = db;
        _outbox = outbox;
        _audit = audit;
    }

    public sealed record CreateInvitationDto(string Email, string Role, int? StructureId);

    [HttpPost]
    // [Authorize(Roles = "SuperAdmin,StructAdmin")] // abilita dopo Entra ID
    public async Task<IActionResult> Create([FromBody] CreateInvitationDto dto)
    {
        var token = Guid.NewGuid().ToString("N");
        var actorId = await GetCurrentUserIdOrDefaultAsync();

        var inv = new Invitation
        {
            Email = dto.Email,
            Role = dto.Role,
            StructureId = dto.StructureId,
            Token = token,
            CreatedByUserId = actorId ?? 0,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        };

        _db.Invitations.Add(inv);
        await _db.SaveChangesAsync();

        await _outbox.EnqueueAsync("EmailInvitation",
            $"{{\"to\":\"{dto.Email}\",\"token\":\"{token}\",\"role\":\"{dto.Role}\"}}");

        await _audit.LogAsync("INVITATION_CREATE", actorId, inv.Id.ToString(), true, 200);
        return Ok(new { token });
    }

    public sealed record AcceptDto(string EntraObjectId);

    [HttpPost("{token}/accept")]
    [AllowAnonymous]
    public async Task<IActionResult> Accept([FromRoute] string token, [FromBody] AcceptDto dto)
    {
        var inv = await _db.Invitations
            .FirstOrDefaultAsync(i => i.Token == token && i.RevokedAt == null && i.AcceptedAt == null);

        if (inv == null || inv.ExpiresAt < DateTime.UtcNow)
            return Problem(statusCode: 410, title: "Invitation expired or invalid");

        inv.AcceptedAt = DateTime.UtcNow;

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == inv.Email);
        if (user == null)
        {
            user = new User
            {
                Email = inv.Email,
                Username = inv.Email,     
                Role = MapRole(inv.Role),
                StructureId = inv.StructureId,
                EntraIdObjectId = dto.EntraObjectId,
                IsDeleted = false
            };
            _db.Users.Add(user);
        }
        else
        {
            user.EntraIdObjectId = dto.EntraObjectId;
            user.IsDeleted = false;
        }

        await _db.SaveChangesAsync();
        return Ok();
    }

    private int MapRole(string role) => role switch
    {
        "SuperAdmin" => 0,
        "StructAdmin" => 1,
        "Doctor" => 2,
        "Patient" => 3,
        _ => 3
    };

    private async Task<int?> GetCurrentUserIdOrDefaultAsync()
    {
        var oid = User.FindFirst("oid")?.Value ?? Request.Headers["X-Debug-Oid"].FirstOrDefault();
        if (!string.IsNullOrEmpty(oid))
        {
            var u = await _db.Users.FirstOrDefaultAsync(x => x.EntraIdObjectId == oid && !x.IsDeleted);
            if (u != null) return u.Id;
        }
        if (int.TryParse(Request.Headers["X-Debug-UserId"].FirstOrDefault(), out var id))
            return id;
        return null;
    }



}
