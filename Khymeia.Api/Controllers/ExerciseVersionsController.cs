using Khymeia.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Khymeia.Api.Controllers;

[ApiController]
[Route("api/exercise-versions")]
public sealed class ExerciseVersionsController : ControllerBase
{
    private readonly KhymeiaDbContext _db;
    public ExerciseVersionsController(KhymeiaDbContext db) => _db = db;

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById([FromRoute] int id)
    {
        var v = await _db.ExerciseVersions.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return v is null ? NotFound() : Ok(v);
    }

    public sealed record CreateExerciseVersionDto(int ExerciseId, string? DefaultOptionsJson);

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateExerciseVersionDto dto)
    {
        var exists = await _db.Exercises.AnyAsync(e => e.Id == dto.ExerciseId);
        if (!exists) return Problem(statusCode: 422, title: "Exercise not found");

        // opz: valida JSON
        if (!string.IsNullOrWhiteSpace(dto.DefaultOptionsJson) && !IsValidJson(dto.DefaultOptionsJson))
            return Problem(statusCode: 422, title: "DefaultOptionsJson is not valid JSON");

        var v = new ExerciseVersion { ExerciseId = dto.ExerciseId, DefaultOptionsJson = dto.DefaultOptionsJson };
        _db.ExerciseVersions.Add(v);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = v.Id }, new { v.Id });
    }

    private static bool IsValidJson(string s)
    {
        try { System.Text.Json.JsonDocument.Parse(s); return true; }
        catch { return false; }
    }

}
