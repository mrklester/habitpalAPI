using habitpalAPI.Models.DTOs;
using habitpalAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace habitpalAPI.Controllers;

[ApiController]
[Route("api/ai-habit-notes")]
public class AiHabitNotesController(IAiHabitNoteService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<AiHabitNoteDto>>> GetAll(CancellationToken cancellationToken) =>
        await service.GetAllAsync(cancellationToken);

    [HttpPost]
    public async Task<ActionResult<AiHabitNoteDto>> Create(CreateAiHabitNoteRequest request, CancellationToken cancellationToken)
    {
        var note = await service.CreateAsync(request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, note);
    }
}
