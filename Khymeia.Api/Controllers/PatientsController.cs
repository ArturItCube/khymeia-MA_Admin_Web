using Khymeia.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Khymeia.Api.Controllers;

[ApiController]
[Route("api/patients")]
public sealed class PatientsController : ControllerBase
{
    private readonly KhymeiaDbContext _db;
    public PatientsController(KhymeiaDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? structureId, [FromQuery] int? doctorId,
                                            [FromQuery] int page = 1, [FromQuery] int pageSize = 50)
    {
        var q = _db.Users.AsNoTracking().Where(u => !u.IsDeleted && u.Role == 3);
        if (structureId.HasValue) q = q.Where(u => u.StructureId == structureId);

        if (doctorId.HasValue)
        {
            q = from u in q
                join link in _db.DoctorPatientLinks.AsNoTracking() on u.Id equals link.PatientId
                where link.DoctorId == doctorId.Value
                select u;
        }

        var total = await q.CountAsync();
        var items = await q.OrderBy(u => u.Id).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return Ok(new { total, items });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById([FromRoute] int id)
    {
        var patient = await (from u in _db.Users.AsNoTracking()
                             join pp in _db.PatientProfiles.AsNoTracking() on u.Id equals pp.UserId
                             where u.Id == id && !u.IsDeleted && u.Role == 3
                             select new { u.Id, u.Username, u.Email, u.StructureId, pp.DateOfBirth, pp.IsActive })
                             .FirstOrDefaultAsync();
        return patient is null ? NotFound() : Ok(patient);
    }

    [HttpGet("{id:int}/results")]
    public async Task<IActionResult> GetResults([FromRoute] int id, [FromQuery] int page = 1, [FromQuery] int pageSize = 50)
    {
        var q = _db.ExerciseResults.AsNoTracking()
            .Where(r => r.PatientId == id)
            .OrderByDescending(r => r.ExecutionTimestamp)
            .Select(r => new { r.Id, r.PrescriptionExerciseId, r.ExecutionTimestamp, r.IsCompleted, r.Score });

        var total = await q.CountAsync();
        var items = await q.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return Ok(new { total, items });
    }

    [HttpGet("{id:int}/prescriptions")]
    public async Task<IActionResult> GetPrescriptions([FromRoute] int id)
    {
        var items = await _db.Prescriptions.AsNoTracking()
            .Where(p => p.PatientId == id && !p.IsDeleted)
            .OrderByDescending(p => p.Id)
            .Select(p => new { p.Id, p.PatientId, p.CreatedByDoctorId, p.StartDate, p.EndDate })
            .ToListAsync();
        return Ok(items);
    }

    [HttpGet("{id:int}/compliance")]
    public async Task<IActionResult> GetCompliance([FromRoute] int id)
    {
        var since = DateTime.UtcNow.Date.AddDays(-30);
        var totalResults = await _db.ExerciseResults.AsNoTracking()
            .Where(r => r.PatientId == id && r.ExecutionTimestamp >= since)
            .CountAsync();

        var daysWithResults = await _db.ExerciseResults.AsNoTracking()
            .Where(r => r.PatientId == id && r.ExecutionTimestamp >= since)
            .Select(r => r.ExecutionTimestamp.Date)
            .Distinct()
            .CountAsync();

        var last = await _db.ExerciseResults.AsNoTracking()
            .Where(r => r.PatientId == id)
            .OrderByDescending(r => r.ExecutionTimestamp)
            .Select(r => r.ExecutionTimestamp)
            .FirstOrDefaultAsync();

        return Ok(new
        {
            windowDays = 30,
            totalResults,
            daysWithResults,
            lastExecutionUtc = last == default ? (DateTime?)null : last
        });
    }

    [HttpGet("{id:int}/conversations")]
    public async Task<IActionResult> GetConversations([FromRoute] int id)
    {
        var items = await _db.Conversations.AsNoTracking()
            .Where(c => c.PatientId == id)
            .OrderByDescending(c => c.Id)
            .ToListAsync();
        return Ok(items);
    }

    public sealed record CreatePatientDto(string Email, string Username, int StructureId, DateTime? DateOfBirth, bool IsActive);

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePatientDto dto)
    {
        var structOk = await _db.Structures.AnyAsync(s => s.Id == dto.StructureId && !s.IsDeleted);
        if (!structOk) return Problem(statusCode: 422, title: "Invalid StructureId");

        var user = new User
        {
            Email = dto.Email,
            Username = dto.Username,
            Role = 3,
            StructureId = dto.StructureId,
            IsDeleted = false
        };
        _db.Users.Add(user);
        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            return Conflict("Username or Email already exists");
        }

        _db.PatientProfiles.Add(new PatientProfile
        {
            UserId = user.Id,
            DateOfBirth = dto.DateOfBirth.HasValue
        ? DateOnly.FromDateTime(dto.DateOfBirth.Value)
        : (DateOnly?)null,  
            IsActive = dto.IsActive
        });
        await _db.SaveChangesAsync();


        return CreatedAtAction(nameof(GetById), new { id = user.Id }, new { user.Id });
    }

    private static bool IsUniqueViolation(DbUpdateException ex)
        => ex.InnerException?.Message.Contains("2627") == true || ex.InnerException?.Message.Contains("2601") == true;

}
