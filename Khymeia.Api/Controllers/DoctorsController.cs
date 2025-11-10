using Khymeia.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Khymeia.Api.Controllers;

[ApiController]
[Route("api/doctors")]
public sealed class DoctorsController : ControllerBase
{
    private readonly KhymeiaDbContext _db;
    public DoctorsController(KhymeiaDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? structureId, [FromQuery] int page = 1, [FromQuery] int pageSize = 50)
    {
        var q = _db.Users.AsNoTracking().Where(u => !u.IsDeleted && u.Role == 2);
        if (structureId.HasValue) q = q.Where(u => u.StructureId == structureId);
        var total = await q.CountAsync();
        var items = await q.OrderBy(u => u.Id).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return Ok(new { total, items });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById([FromRoute] int id)
    {
        var d = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted && u.Role == 2);
        return d is null ? NotFound() : Ok(d);
    }

    [HttpGet("{id:int}/patients")]
    public async Task<IActionResult> GetPatients([FromRoute] int id,
                                                 [FromQuery] int page = 1, [FromQuery] int pageSize = 50)
    {
        var q = from link in _db.DoctorPatientLinks.AsNoTracking()
                join p in _db.Users.AsNoTracking() on link.PatientId equals p.Id
                join prof in _db.PatientProfiles.AsNoTracking() on p.Id equals prof.UserId
                where link.DoctorId == id && !p.IsDeleted
                orderby p.Id
                select new { p.Id, p.Username, p.Email, p.StructureId, prof.IsActive };

        var total = await q.CountAsync();
        var items = await q.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return Ok(new { total, items });
    }

    public sealed record LinkPatientDto(int PatientId);

    [HttpPost("{id:int}/patients")]
    public async Task<IActionResult> LinkPatient([FromRoute] int id, [FromBody] LinkPatientDto dto)
    {
        var doctor = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted && u.Role == 2);
        if (doctor == null) return NotFound("Doctor not found");

        var patient = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == dto.PatientId && !u.IsDeleted && u.Role == 3);
        if (patient == null) return NotFound("Patient not found");

        if (doctor.StructureId != patient.StructureId) return Problem(statusCode: 422, title: "Doctor and patient must belong to the same structure");

        var exists = await _db.DoctorPatientLinks.AnyAsync(x => x.DoctorId == id && x.PatientId == dto.PatientId);
        if (exists) return Conflict("Link already exists");

        _db.DoctorPatientLinks.Add(new DoctorPatientLink { DoctorId = id, PatientId = dto.PatientId });
        await _db.SaveChangesAsync();
        return Ok();
    }

}
