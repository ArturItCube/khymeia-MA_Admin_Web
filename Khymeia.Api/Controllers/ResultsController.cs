using Khymeia.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Khymeia.Api.Controllers;

[ApiController]
[Route("api/results")]
public sealed class ResultsQueryController : ControllerBase
{
    private readonly KhymeiaDbContext _db;
    public ResultsQueryController(KhymeiaDbContext db) => _db = db;

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetById([FromRoute] long id)
    {
        var r = await _db.ExerciseResults.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return r is null ? NotFound() : Ok(r);
    }

    public sealed record ResultDto(int PrescriptionExerciseId, DateTimeOffset ExecutedAtUtc, bool IsCompleted, int? Score, string ResultJson);

    [HttpPost]
    public async Task<IActionResult> Ingest([FromBody] ResultDto dto)
    {
        var oid = User.FindFirst("oid")?.Value ?? Request.Headers["X-Debug-Oid"].FirstOrDefault();
        int? patientId = null;
        if (!string.IsNullOrEmpty(oid))
            patientId = await _db.Users.Where(u => u.EntraIdObjectId == oid && !u.IsDeleted).Select(u => (int?)u.Id).FirstOrDefaultAsync();
        if (patientId is null && int.TryParse(Request.Headers["X-Debug-UserId"].FirstOrDefault(), out var id))
            patientId = id;
        if (patientId is null) return Problem(statusCode: 401, title: "Unauthorized");

        var belongs = await (from l in _db.PrescriptionExerciseLinks
                             join pr in _db.Prescriptions on l.PrescriptionId equals pr.Id
                             where l.Id == dto.PrescriptionExerciseId && pr.PatientId == patientId.Value && !pr.IsDeleted
                             select l.Id).AnyAsync();
        if (!belongs) return Problem(statusCode: 404, title: "PrescriptionExercise not found for this patient");

        var idempKey = Request.Headers["Idempotency-Key"].FirstOrDefault();

        var entity = new ExerciseResult
        {
            PatientId = patientId.Value,
            PrescriptionExerciseId = dto.PrescriptionExerciseId,
            ExecutionTimestamp = dto.ExecutedAtUtc.UtcDateTime,
            IsCompleted = dto.IsCompleted,
            Score = dto.Score,
            ResultJson = dto.ResultJson,
            IdempotencyKey = idempKey
        };

        _db.ExerciseResults.Add(entity);
        try
        {
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = entity.Id }, new { entity.Id });
        }
        catch (DbUpdateException ex) when (idempKey != null && IsUniqueViolation(ex))
        {
            var existing = await _db.ExerciseResults
              .Where(r => r.PatientId == patientId.Value && r.IdempotencyKey == idempKey)
              .Select(r => new { r.Id })
              .FirstOrDefaultAsync();
            return Ok(existing);
        }
    }

    public sealed record BatchResultDto(int PrescriptionExerciseId, DateTimeOffset ExecutedAtUtc, bool IsCompleted, int? Score, string ResultJson, string? IdempotencyKey);
    public sealed record BatchEnvelopeDto(List<BatchResultDto> Items);

    [HttpPost("batch")]
    public async Task<IActionResult> IngestBatch([FromBody] BatchEnvelopeDto dto)
    {
        var oid = User.FindFirst("oid")?.Value ?? Request.Headers["X-Debug-Oid"].FirstOrDefault();
        var patientId = await _db.Users.Where(u => u.EntraIdObjectId == oid && !u.IsDeleted).Select(u => (int?)u.Id).FirstOrDefaultAsync();
        if (patientId is null) return Problem(statusCode: 401, title: "Unauthorized");

        foreach (var item in dto.Items)
        {
            var belongs = await (from l in _db.PrescriptionExerciseLinks
                                 join pr in _db.Prescriptions on l.PrescriptionId equals pr.Id
                                 where l.Id == item.PrescriptionExerciseId && pr.PatientId == patientId.Value && !pr.IsDeleted
                                 select l.Id).AnyAsync();
            if (!belongs) continue;

            var r = new ExerciseResult
            {
                PatientId = patientId.Value,
                PrescriptionExerciseId = item.PrescriptionExerciseId,
                ExecutionTimestamp = item.ExecutedAtUtc.UtcDateTime,
                IsCompleted = item.IsCompleted,
                Score = item.Score,
                ResultJson = item.ResultJson,
                IdempotencyKey = item.IdempotencyKey
            };
            _db.ExerciseResults.Add(r);
            try { await _db.SaveChangesAsync(); }
            catch (DbUpdateException ex) when (item.IdempotencyKey != null && IsUniqueViolation(ex)) { /* ignore dup */ }
        }
        return Ok();
    }

    private static bool IsUniqueViolation(DbUpdateException ex)
        => ex.InnerException?.Message.Contains("2627") == true || ex.InnerException?.Message.Contains("2601") == true;

}
