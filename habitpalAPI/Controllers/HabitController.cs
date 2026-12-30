using habitpalAPI.Models.DTOs;
using habitpalAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace habitpalAPI.Controllers;

/// <summary>Notes and activities of the habits that share the HabitNotes and HabitActivities tables.</summary>
[ApiController]
[Route("api/habits/{habitSlug:maxlength(50)}")]
public class HabitController(IHabitService service) : ControllerBase
{
    [HttpGet("notes")]
    public async Task<ActionResult<List<HabitNoteDto>>> GetNotes(string habitSlug, CancellationToken cancellationToken) =>
        await service.GetNotesAsync(habitSlug, cancellationToken);

    [HttpPost("notes")]
    public async Task<ActionResult<HabitNoteDto>> CreateNote(string habitSlug, CreateHabitNoteRequest request, CancellationToken cancellationToken)
    {
        var note = await service.CreateNoteAsync(habitSlug, request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, note);
    }

    [HttpPut("notes/{id:int}")]
    public async Task<ActionResult<HabitNoteDto>> UpdateNote(string habitSlug, int id, UpdateHabitNoteRequest request, CancellationToken cancellationToken)
    {
        var note = await service.UpdateNoteAsync(habitSlug, id, request, cancellationToken);
        return note is null ? NotFound() : note;
    }

    [HttpGet("activities")]
    public async Task<ActionResult<List<HabitActivityDto>>> GetActivities(string habitSlug, CancellationToken cancellationToken) =>
        await service.GetActivitiesAsync(habitSlug, cancellationToken);

    [HttpPost("activities")]
    public async Task<ActionResult<HabitActivityDto>> CreateActivity(string habitSlug, CreateHabitActivityRequest request, CancellationToken cancellationToken)
    {
        var activity = await service.CreateActivityAsync(habitSlug, request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, activity);
    }

    [HttpPut("activities/{id:int}")]
    public async Task<ActionResult<HabitActivityDto>> UpdateActivity(string habitSlug, int id, UpdateHabitActivityRequest request, CancellationToken cancellationToken)
    {
        var activity = await service.UpdateActivityAsync(habitSlug, id, request, cancellationToken);
        return activity is null ? NotFound() : activity;
    }
}
