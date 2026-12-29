using habitpalAPI.Models.DTOs;
using habitpalAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace habitpalAPI.Controllers;

[ApiController]
[Route("api/spiritual")]
public class SpiritualController(ISpiritualService service) : ControllerBase
{
    [HttpGet("notes")]
    public async Task<ActionResult<List<SpiritualNoteDto>>> GetNotes(CancellationToken cancellationToken) =>
        await service.GetNotesAsync(cancellationToken);

    [HttpPost("notes")]
    public async Task<ActionResult<SpiritualNoteDto>> CreateNote(CreateSpiritualNoteRequest request, CancellationToken cancellationToken)
    {
        var note = await service.CreateNoteAsync(request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, note);
    }

    [HttpPut("notes/{id:int}")]
    public async Task<ActionResult<SpiritualNoteDto>> UpdateNote(int id, UpdateSpiritualNoteRequest request, CancellationToken cancellationToken)
    {
        var note = await service.UpdateNoteAsync(id, request, cancellationToken);
        return note is null ? NotFound() : note;
    }
}
