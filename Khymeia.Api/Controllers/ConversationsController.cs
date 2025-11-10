using Khymeia.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Khymeia.Api.Controllers;

[ApiController]
[Route("api/conversations")]
public sealed class ConversationsController : ControllerBase
{
    private readonly KhymeiaDbContext _db;
    public ConversationsController(KhymeiaDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? doctorId, [FromQuery] int? patientId,
                                            [FromQuery] int page = 1, [FromQuery] int pageSize = 50)
    {
        var q = _db.Conversations.AsNoTracking().AsQueryable();
        if (doctorId.HasValue) q = q.Where(c => c.DoctorId == doctorId);
        if (patientId.HasValue) q = q.Where(c => c.PatientId == patientId);

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(c => c.Id).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return Ok(new { total, items });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById([FromRoute] int id)
    {
        var c = await _db.Conversations.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return c is null ? NotFound() : Ok(c);
    }

    [HttpGet("{id:int}/messages")]
    public async Task<IActionResult> GetMessages([FromRoute] int id,
                                                 [FromQuery] int page = 1, [FromQuery] int pageSize = 50)
    {
        var q = _db.ChatMessages.AsNoTracking().Where(m => m.ConversationId == id).OrderByDescending(m => m.Timestamp);
        var total = await q.CountAsync();
        var items = await q.Skip((page - 1) * pageSize).Take(pageSize)
            .Select(m => new { m.Id, m.ConversationId, m.Timestamp, m.IsRead, m.Content })
            .ToListAsync();
        return Ok(new { total, items });
    }

    public sealed record OpenConversationDto(int DoctorId, int PatientId);
    public sealed record SendMessageDto(string Content, int SenderUserId);

    [HttpPost]
    public async Task<IActionResult> Open([FromBody] OpenConversationDto dto)
    {
        var docOk = await _db.Users.AnyAsync(u => u.Id == dto.DoctorId && !u.IsDeleted && u.Role == 2);
        var patOk = await _db.Users.AnyAsync(u => u.Id == dto.PatientId && !u.IsDeleted && u.Role == 3);
        if (!docOk || !patOk) return Problem(statusCode: 422, title: "Doctor or Patient invalid");

        var conv = await _db.Conversations.FirstOrDefaultAsync(c => c.DoctorId == dto.DoctorId && c.PatientId == dto.PatientId);
        if (conv == null)
        {
            conv = new Conversation { DoctorId = dto.DoctorId, PatientId = dto.PatientId };
            _db.Conversations.Add(conv);
            await _db.SaveChangesAsync();
        }
        return CreatedAtAction(nameof(GetById), new { id = conv.Id }, new { conv.Id });
    }

    [HttpPost("{id:int}/messages")]
    public async Task<IActionResult> Send([FromRoute] int id, [FromBody] SendMessageDto dto)
    {
        var c = await _db.Conversations.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (c == null) return NotFound("Conversation not found");

        if (dto.SenderUserId != c.DoctorId && dto.SenderUserId != c.PatientId)
            return Problem(statusCode: 403, title: "Sender must be a participant of the conversation");

        if (string.IsNullOrWhiteSpace(dto.Content)) return Problem(statusCode: 422, title: "Content required");

        _db.ChatMessages.Add(new ChatMessage
        {
            ConversationId = id,
            SenderId = dto.SenderUserId,
            Content = dto.Content,
            Timestamp = DateTime.UtcNow,
            IsRead = false
        });
        await _db.SaveChangesAsync();
        return Ok();
    }

}
