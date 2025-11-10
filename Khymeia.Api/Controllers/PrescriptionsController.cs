using Khymeia.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Khymeia.Api.Controllers;

[ApiController]
[Route("api/prescriptions")]
public sealed class PrescriptionsController : ControllerBase
{
    private readonly KhymeiaDbContext _db;
    public PrescriptionsController(KhymeiaDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? patientId, [FromQuery] int? doctorId,
                                            [FromQuery] int page = 1, [FromQuery] int pageSize = 50)
    {
        var q = _db.Prescriptions.AsNoTracking().Where(p => !p.IsDeleted);
        if (patientId.HasValue) q = q.Where(p => p.PatientId == patientId);
        if (doctorId.HasValue) q = q.Where(p => p.CreatedByDoctorId == doctorId);

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(p => p.Id).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return Ok(new { total, items });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById([FromRoute] int id)
    {
        var p = await _db.Prescriptions.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        return p is null ? NotFound() : Ok(p);
    }

    [HttpGet("{id:int}/schedule")]
    public async Task<IActionResult> GetSchedule([FromRoute] int id)
    {
        var items = await _db.PrescriptionSchedules.AsNoTracking()
            .Where(s => s.PrescriptionId == id)
            .OrderBy(s => s.DayOfWeek).ThenBy(s => s.TimeOfDay)
            .ToListAsync();
        return Ok(items);
    }

    [HttpGet("{id:int}/exercises")]
    public async Task<IActionResult> GetExercises([FromRoute] int id)
    {
        var items = await (from link in _db.PrescriptionExerciseLinks.AsNoTracking()
                           join v in _db.ExerciseVersions.AsNoTracking() on link.ExerciseVersionId equals v.Id
                           join e in _db.Exercises.AsNoTracking() on v.ExerciseId equals e.Id
                           where link.PrescriptionId == id
                           orderby link.SequenceOrder
                           select new
                           {
                               link.Id,
                               link.SequenceOrder,
                               link.ExerciseOptionsJson,
                               ExerciseVersionId = v.Id,
                               ExerciseId = e.Id,
                               ExerciseName = e.Name
                           }).ToListAsync();
        return Ok(items);
    }

    public sealed record CreatePrescriptionDto(int PatientId, int CreatedByDoctorId, DateTime StartDate, DateTime EndDate, int? FromProtocolId);
    public sealed record AddPrescriptionExerciseDto(int ExerciseVersionId, int SequenceOrder, string? ExerciseOptionsJson);
    public sealed record AddPrescriptionScheduleDto(int DayOfWeek, string TimeOfDay, string? TimeZone, string? RRule);

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePrescriptionDto dto)
    {
        if (dto.EndDate < dto.StartDate) return Problem(statusCode: 422, title: "EndDate must be >= StartDate");

        var pat = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == dto.PatientId && !u.IsDeleted && u.Role == 3);
        if (pat == null) return Problem(statusCode: 422, title: "Patient not found");

        var doc = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == dto.CreatedByDoctorId && !u.IsDeleted && u.Role == 2);
        if (doc == null) return Problem(statusCode: 422, title: "Doctor not found");

        if (pat.StructureId != doc.StructureId) return Problem(statusCode: 422, title: "Doctor and patient must belong to the same structure");
        var start = DateOnly.FromDateTime(dto.StartDate);
        var end = DateOnly.FromDateTime(dto.EndDate);

        if (end < start)
            return Problem(statusCode: 422, title: "EndDate must be >= StartDate");

        var p = new Prescription
        {
            PatientId = dto.PatientId,
            CreatedByDoctorId = dto.CreatedByDoctorId,
            StartDate = start,  
            EndDate   = end,    
            IsDeleted = false
        };

        _db.Prescriptions.Add(p);
        await _db.SaveChangesAsync();

        if (dto.FromProtocolId is int protId)
        {
            var links = await _db.ProtocolExerciseLinks.AsNoTracking()
                .Where(l => l.ProtocolId == protId)
                .OrderBy(l => l.SequenceOrder)
                .Select(l => new { l.ExerciseVersionId, l.SequenceOrder })
                .ToListAsync();

            foreach (var l in links)
            {
                _db.PrescriptionExerciseLinks.Add(new PrescriptionExerciseLink
                {
                    PrescriptionId = p.Id,
                    ExerciseVersionId = l.ExerciseVersionId,
                    SequenceOrder = l.SequenceOrder,
                    ExerciseOptionsJson = null
                });
            }
            try { await _db.SaveChangesAsync(); }
            catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("UX_Presc_Seq") == true || IsUniqueViolation(ex))
            {
                return Conflict("Duplicate SequenceOrder while copying protocol exercises");
            }
        }

        return CreatedAtAction(nameof(GetById), new { id = p.Id }, new { p.Id });
    }

    [HttpPost("{id:int}/exercises")]
    public async Task<IActionResult> AddExercise([FromRoute] int id, [FromBody] AddPrescriptionExerciseDto dto)
    {
        var exists = await _db.Prescriptions.AnyAsync(x => x.Id == id && !x.IsDeleted);
        if (!exists) return NotFound("Prescription not found");

        if (!string.IsNullOrWhiteSpace(dto.ExerciseOptionsJson) && !IsValidJson(dto.ExerciseOptionsJson))
            return Problem(statusCode: 422, title: "ExerciseOptionsJson is not valid JSON");

        var vOk = await _db.ExerciseVersions.AnyAsync(v => v.Id == dto.ExerciseVersionId);
        if (!vOk) return Problem(statusCode: 422, title: "ExerciseVersion not found");

        _db.PrescriptionExerciseLinks.Add(new PrescriptionExerciseLink
        {
            PrescriptionId = id,
            ExerciseVersionId = dto.ExerciseVersionId,
            SequenceOrder = dto.SequenceOrder,
            ExerciseOptionsJson = dto.ExerciseOptionsJson
        });

        try
        {
            await _db.SaveChangesAsync();
            return Ok();
        }
        catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("UX_Presc_Seq") == true || IsUniqueViolation(ex))
        {
            return Conflict("SequenceOrder already used in this prescription");
        }
    }

    [HttpPost("{id:int}/schedule")]
    public async Task<IActionResult> AddSchedule([FromRoute] int id, [FromBody] AddPrescriptionScheduleDto dto)
    {
        var exists = await _db.Prescriptions.AnyAsync(x => x.Id == id && !x.IsDeleted);
        if (!exists) return NotFound("Prescription not found");

        if (dto.DayOfWeek < 0 || dto.DayOfWeek > 6) return Problem(statusCode: 422, title: "DayOfWeek must be 0..6");
        if (!TimeOnly.TryParse(dto.TimeOfDay, out var tod))
            return Problem(statusCode: 422, title: "TimeOfDay must be HH:mm or HH:mm:ss");

        var tz = string.IsNullOrWhiteSpace(dto.TimeZone) ? "Europe/Rome" : dto.TimeZone!;

        _db.PrescriptionSchedules.Add(new PrescriptionSchedule
        {
            PrescriptionId = id,
            DayOfWeek = dto.DayOfWeek,
            TimeOfDay = tod,   
            TimeZone = tz,
            RRule = dto.RRule
        });
        await _db.SaveChangesAsync();
        return Ok();

    }

    private static bool IsUniqueViolation(DbUpdateException ex)
        => ex.InnerException?.Message.Contains("2627") == true || ex.InnerException?.Message.Contains("2601") == true;

    private static bool IsValidJson(string s)
    {
        try { System.Text.Json.JsonDocument.Parse(s); return true; }
        catch { return false; }
    }

}
