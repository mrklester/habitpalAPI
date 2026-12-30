using habitpalAPI.Models.DTOs;
using habitpalAPI.Models.Entities;
using habitpalAPI.Repositories.Interfaces;
using habitpalAPI.Services.Interfaces;

namespace habitpalAPI.Services;

public class GoalService(IGoalRepository repository) : IGoalService
{
    public async Task<List<HabitGoalDto>> GetGoalsAsync(CancellationToken cancellationToken)
    {
        var goals = await repository.GetGoalsAsync(cancellationToken);
        return goals.Select(ToDto).ToList();
    }

    public async Task<HabitGoalDto> SaveGoalAsync(string habitSlug, SaveHabitGoalRequest request, CancellationToken cancellationToken) =>
        ToDto(await repository.SaveGoalAsync(habitSlug, request.Goal.Trim(), cancellationToken));

    private static HabitGoalDto ToDto(HabitGoal goal) => new(goal.HabitSlug, goal.Goal);
}
