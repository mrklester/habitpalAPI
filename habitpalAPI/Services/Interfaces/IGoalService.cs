using habitpalAPI.Models.DTOs;

namespace habitpalAPI.Services.Interfaces;

public interface IGoalService
{
    /// <summary>The goals of all habits. Habits without a goal are left out.</summary>
    Task<List<HabitGoalDto>> GetGoalsAsync(CancellationToken cancellationToken);

    /// <summary>Adds the habit's goal, or replaces the one it has.</summary>
    Task<HabitGoalDto> SaveGoalAsync(string habitSlug, SaveHabitGoalRequest request, CancellationToken cancellationToken);
}
