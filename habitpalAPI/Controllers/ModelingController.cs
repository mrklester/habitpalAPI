using habitpalAPI.Models.DTOs;
using habitpalAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace habitpalAPI.Controllers;

[ApiController]
[Route("api/modeling")]
public class ModelingController(IModelingService service) : ControllerBase
{
    [HttpGet("activities")]
    public async Task<ActionResult<List<ModelingActivityDto>>> GetActivities(CancellationToken cancellationToken) =>
        await service.GetActivitiesAsync(cancellationToken);

    [HttpPost("activities")]
    public async Task<ActionResult<ModelingActivityDto>> CreateActivity(CreateModelingActivityRequest request, CancellationToken cancellationToken)
    {
        var activity = await service.CreateActivityAsync(request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, activity);
    }

    [HttpPut("activities/{id:int}")]
    public async Task<ActionResult<ModelingActivityDto>> UpdateActivity(int id, UpdateModelingActivityRequest request, CancellationToken cancellationToken)
    {
        var activity = await service.UpdateActivityAsync(id, request, cancellationToken);
        return activity is null ? NotFound() : activity;
    }
}
