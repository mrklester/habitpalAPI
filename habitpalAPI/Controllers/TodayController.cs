using habitpalAPI.Models.DTOs;
using habitpalAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace habitpalAPI.Controllers;

/// <summary>Everything recorded in one day, across all habits.</summary>
[ApiController]
[Route("api/today")]
public class TodayController(ITodayService service) : ControllerBase
{
    /// <summary>The browser sends when the day starts and ends, because the server doesn't know the user's time zone.</summary>
    [HttpGet]
    public async Task<ActionResult<TodayDto>> Get(
        [FromQuery, BindRequired] DateOnly date,
        [FromQuery, BindRequired] DateTimeOffset from,
        [FromQuery, BindRequired] DateTimeOffset to,
        CancellationToken cancellationToken)
    {
        if (to <= from)
        {
            ModelState.AddModelError(nameof(to), "The end must be after the start.");
            return ValidationProblem();
        }

        return await service.GetAsync(date, from.UtcDateTime, to.UtcDateTime, cancellationToken);
    }
}
