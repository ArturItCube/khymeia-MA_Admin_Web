using Khymeia.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Khymeia.Api.Controllers;

[ApiController]
[Route("api/users")]
public sealed class UsersController : ControllerBase
{
    private readonly KhymeiaDbContext _db;
    public UsersController(KhymeiaDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAllUsers([FromQuery] int? structureId, [FromQuery] int? role,
                                            [FromQuery] string? query, [FromQuery] int page = 1, [FromQuery] int pageSize = 50)
    {
        var q = _db.Users.AsNoTracking().Where(u => !u.IsDeleted);
        if (structureId.HasValue) q = q.Where(u => u.StructureId == structureId);
        if (role.HasValue) q = q.Where(u => u.Role == role);
        if (!string.IsNullOrWhiteSpace(query))
            q = q.Where(u => u.Username.Contains(query) || (u.Email != null && u.Email.Contains(query)));

        var total = await q.CountAsync();
        var items = await q.OrderBy(u => u.Id).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return Ok(new { total, items });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById([FromRoute] int id)
    {
        var u = await _db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        return u is null ? NotFound() : Ok(u);
    }
}
