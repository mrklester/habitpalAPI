using habitpalAPI.Models.DTOs;
using habitpalAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace habitpalAPI.Controllers;

[ApiController]
[Route("api/ai")]
public class AiController(IAiService service) : ControllerBase
{
    [HttpGet("notes")]
    public async Task<ActionResult<List<AiHabitNoteDto>>> GetNotes(CancellationToken cancellationToken) =>
        await service.GetNotesAsync(cancellationToken);

    [HttpPost("notes")]
    public async Task<ActionResult<AiHabitNoteDto>> CreateNote(CreateAiHabitNoteRequest request, CancellationToken cancellationToken)
    {
        var note = await service.CreateNoteAsync(request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, note);
    }

    [HttpPut("notes/{id:int}")]
    public async Task<ActionResult<AiHabitNoteDto>> UpdateNote(int id, UpdateAiHabitNoteRequest request, CancellationToken cancellationToken)
    {
        var note = await service.UpdateNoteAsync(id, request, cancellationToken);
        return note is null ? NotFound() : note;
    }
}
