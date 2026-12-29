using habitpalAPI.Models.DTOs;
using habitpalAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace habitpalAPI.Controllers;

[ApiController]
[Route("api/basketball")]
public class BasketballController(IBasketballService service) : ControllerBase
{
    [HttpGet("activities")]
    public async Task<ActionResult<List<BasketballActivityDto>>> GetActivities(CancellationToken cancellationToken) =>
        await service.GetActivitiesAsync(cancellationToken);

    [HttpPost("activities")]
    public async Task<ActionResult<BasketballActivityDto>> CreateActivity(CreateBasketballActivityRequest request, CancellationToken cancellationToken)
    {
        var activity = await service.CreateActivityAsync(request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, activity);
    }

    [HttpPut("activities/{id:int}")]
    public async Task<ActionResult<BasketballActivityDto>> UpdateActivity(int id, UpdateBasketballActivityRequest request, CancellationToken cancellationToken)
    {
        var activity = await service.UpdateActivityAsync(id, request, cancellationToken);
        return activity is null ? NotFound() : activity;
    }
}
