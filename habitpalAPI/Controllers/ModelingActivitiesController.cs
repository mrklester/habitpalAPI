using habitpalAPI.Models.DTOs;
using habitpalAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace habitpalAPI.Controllers;

[ApiController]
[Route("api/modeling-activities")]
public class ModelingActivitiesController(IModelingActivityService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ModelingActivityDto>>> GetAll(CancellationToken cancellationToken) =>
        await service.GetAllAsync(cancellationToken);

    [HttpPost]
    public async Task<ActionResult<ModelingActivityDto>> Create(CreateModelingActivityRequest request, CancellationToken cancellationToken)
    {
        var activity = await service.CreateAsync(request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, activity);
    }
}
