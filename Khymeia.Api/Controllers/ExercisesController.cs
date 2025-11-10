using Khymeia.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Khymeia.Api.Controllers;

[ApiController]
[Route("api/exercises")]
public sealed class ExercisesController : ControllerBase
{
    private readonly KhymeiaDbContext _db;
    public ExercisesController(KhymeiaDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? category, [FromQuery] string? q,
                                            [FromQuery] int page = 1, [FromQuery] int pageSize = 50)
    {
        var query = _db.Exercises.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(category)) query = query.Where(e => e.Category == category);
        if (!string.IsNullOrWhiteSpace(q)) query = query.Where(e => e.Name.Contains(q));

        var total = await query.CountAsync();
        var items = await query.OrderBy(e => e.Name).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return Ok(new { total, items });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById([FromRoute] int id)
    {
        var e = await _db.Exercises.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return e is null ? NotFound() : Ok(e);
    }

    [HttpGet("{id:int}/versions")]
    public async Task<IActionResult> GetVersions([FromRoute] int id)
    {
        var items = await _db.ExerciseVersions.AsNoTracking()
            .Where(v => v.ExerciseId == id)
            .Select(v => new { v.Id, v.ExerciseId, v.DefaultOptionsJson })
            .ToListAsync();
        return Ok(items);
    }

    public sealed record CreateExerciseDto(string Name, string? Category);

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateExerciseDto dto)
    {
        var e = new Exercise { Name = dto.Name, Category = dto.Category };
        _db.Exercises.Add(e);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = e.Id }, new { e.Id });
    }

}
