using habitpalAPI.Models.DTOs;
using habitpalAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace habitpalAPI.Controllers;

/// <summary>The goal of each habit. A habit has one goal at a time.</summary>
[ApiController]
[Route("api/goals")]
public class GoalController(IGoalService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<HabitGoalDto>>> GetGoals(CancellationToken cancellationToken) =>
        await service.GetGoalsAsync(cancellationToken);

    [HttpPut("{habitSlug:maxlength(50)}")]
    public async Task<ActionResult<HabitGoalDto>> SaveGoal(string habitSlug, SaveHabitGoalRequest request, CancellationToken cancellationToken) =>
        await service.SaveGoalAsync(habitSlug, request, cancellationToken);
}
