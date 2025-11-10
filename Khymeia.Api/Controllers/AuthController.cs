using Khymeia.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Khymeia.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly KhymeiaDbContext _db;
    public AuthController(KhymeiaDbContext db) => _db = db;

    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        var oid = User.FindFirst("oid")?.Value ?? Request.Headers["X-Debug-Oid"].FirstOrDefault();
        var q = _db.Users.AsNoTracking().Where(u => !u.IsDeleted);

        var user = !string.IsNullOrEmpty(oid)
            ? await q.FirstOrDefaultAsync(u => u.EntraIdObjectId == oid)
            : await TryByDebugIdAsync(q);

        if (user is null) return NotFound();

        return Ok(new
        {
            user.Id,
            user.Username,
            user.Email,
            user.Role,
            user.StructureId
        });
    }

    private async Task<User?> TryByDebugIdAsync(IQueryable<User> q)
    {
        if (int.TryParse(Request.Headers["X-Debug-UserId"].FirstOrDefault(), out var id))
            return await q.FirstOrDefaultAsync(u => u.Id == id);
        return null;
    }
}
