using habitpalAPI.Models.Entities;

namespace habitpalAPI.Repositories.Interfaces;

public interface IGoalRepository
{
    Task<List<HabitGoal>> GetGoalsAsync(CancellationToken cancellationToken);

    /// <summary>Adds the habit's goal, or replaces the one it has.</summary>
    Task<HabitGoal> SaveGoalAsync(string habitSlug, string goal, CancellationToken cancellationToken);
}
