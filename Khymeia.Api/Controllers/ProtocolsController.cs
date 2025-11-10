using Khymeia.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Khymeia.Api.Controllers;

[ApiController]
[Route("api/protocols")]
public sealed class ProtocolsController : ControllerBase
{
    private readonly KhymeiaDbContext _db;
    public ProtocolsController(KhymeiaDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? createdByDoctorId,
                                            [FromQuery] int page = 1, [FromQuery] int pageSize = 50)
    {
        var q = _db.Protocols.AsNoTracking().Where(p => !p.IsDeleted);
        if (createdByDoctorId.HasValue) q = q.Where(p => p.CreatedByDoctorId == createdByDoctorId);

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(p => p.Id).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return Ok(new { total, items });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById([FromRoute] int id)
    {
        var p = await _db.Protocols.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        return p is null ? NotFound() : Ok(p);
    }

    [HttpGet("{id:int}/exercises")]
    public async Task<IActionResult> GetExercises([FromRoute] int id)
    {
        var exists = await _db.Protocols.AnyAsync(p => p.Id == id && !p.IsDeleted);
        if (!exists) return NotFound();

        var items = await (from link in _db.ProtocolExerciseLinks.AsNoTracking()
                           join v in _db.ExerciseVersions.AsNoTracking() on link.ExerciseVersionId equals v.Id
                           join e in _db.Exercises.AsNoTracking() on v.ExerciseId equals e.Id
                           where link.ProtocolId == id
                           orderby link.SequenceOrder
                           select new
                           {
                               link.Id,
                               link.SequenceOrder,
                               ExerciseVersionId = v.Id,
                               ExerciseId = e.Id,
                               ExerciseName = e.Name,
                               v.DefaultOptionsJson
                           }).ToListAsync();

        return Ok(items);
    }

    public sealed record CreateProtocolDto(string Name, int? CreatedByDoctorId);
    public sealed record AddProtocolExerciseDto(int ExerciseVersionId, int SequenceOrder);

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProtocolDto dto)
    {
        if (dto.CreatedByDoctorId is int did)
        {
            var isDoc = await _db.Users.AnyAsync(u => u.Id == did && !u.IsDeleted && u.Role == 2);
            if (!isDoc) return Problem(statusCode: 422, title: "CreatedByDoctorId is not a valid Doctor");
        }

        var p = new Protocol { Name = dto.Name, CreatedByDoctorId = dto.CreatedByDoctorId, IsDeleted = false };
        _db.Protocols.Add(p);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = p.Id }, new { p.Id });
    }

    [HttpPost("{id:int}/exercises")]
    public async Task<IActionResult> AddExercise([FromRoute] int id, [FromBody] AddProtocolExerciseDto dto)
    {
        var exists = await _db.Protocols.AnyAsync(p => p.Id == id && !p.IsDeleted);
        if (!exists) return NotFound("Protocol not found");

        var vOk = await _db.ExerciseVersions.AnyAsync(v => v.Id == dto.ExerciseVersionId);
        if (!vOk) return Problem(statusCode: 422, title: "ExerciseVersion not found");

        _db.ProtocolExerciseLinks.Add(new ProtocolExerciseLink
        {
            ProtocolId = id,
            ExerciseVersionId = dto.ExerciseVersionId,
            SequenceOrder = dto.SequenceOrder
        });

        try
        {
            await _db.SaveChangesAsync();
            return Ok();
        }
        catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("UX_Protocol_Seq") == true || IsUniqueViolation(ex))
        {
            return Conflict("SequenceOrder already used in this protocol");
        }
    }

    private static bool IsUniqueViolation(DbUpdateException ex)
        => ex.InnerException?.Message.Contains("2627") == true || ex.InnerException?.Message.Contains("2601") == true;

}
