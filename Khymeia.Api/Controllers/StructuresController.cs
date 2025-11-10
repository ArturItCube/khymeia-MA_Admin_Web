using Khymeia.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Khymeia.Api.Controllers;

[ApiController]
[Route("api/structures")]
public sealed class StructuresController : ControllerBase
{
    private readonly KhymeiaDbContext _db;
    public StructuresController(KhymeiaDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 50)
    {
        var q = _db.Structures.AsNoTracking().Where(s => !s.IsDeleted);
        var items = await q.OrderBy(s => s.Name).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        var total = await q.CountAsync();
        return Ok(new { total, items });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById([FromRoute] int id)
    {
        var s = await _db.Structures.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        return s is null ? NotFound() : Ok(s);
    }

    [HttpGet("{id:int}/license-usage")]
    public async Task<IActionResult> GetLicenseUsage([FromRoute] int id)
    {
        var s = await _db.Structures.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        if (s is null) return NotFound();

        var activePatients = await (from u in _db.Users
                                    join p in _db.PatientProfiles on u.Id equals p.UserId
                                    where !u.IsDeleted && u.StructureId == id && p.IsActive == true
                                    select u.Id).CountAsync();

        return Ok(new
        {
            structureId = id,
            s.MaxActivePatients,
            activePatients
        });
    }

    public sealed record CreateStructureDto(string Name, string? Address, int MaxActivePatients);

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateStructureDto dto)
    {
        if (dto.MaxActivePatients < 0) return Problem(statusCode: 422, title: "MaxActivePatients must be >= 0");

        var s = new Structure
        {
            Name = dto.Name,
            Address = dto.Address,
            MaxActivePatients = dto.MaxActivePatients,
            IsDeleted = false
        };
        _db.Structures.Add(s);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = s.Id }, new { s.Id });
    }

}
