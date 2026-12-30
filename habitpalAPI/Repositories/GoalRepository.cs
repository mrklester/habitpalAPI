using habitpalAPI.Data;
using habitpalAPI.Models.Entities;
using habitpalAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace habitpalAPI.Repositories;

public class GoalRepository(HabitPalDbContext context) : IGoalRepository
{
    public Task<List<HabitGoal>> GetGoalsAsync(CancellationToken cancellationToken) =>
        context.HabitGoals
            .AsNoTracking()
            .OrderBy(goal => goal.HabitSlug)
            .ToListAsync(cancellationToken);

    public async Task<HabitGoal> SaveGoalAsync(string habitSlug, string goal, CancellationToken cancellationToken)
    {
        var habitGoal = await context.HabitGoals.SingleOrDefaultAsync(item => item.HabitSlug == habitSlug, cancellationToken);
        if (habitGoal is null)
        {
            habitGoal = new HabitGoal { HabitSlug = habitSlug };
            context.HabitGoals.Add(habitGoal);
        }

        habitGoal.Goal = goal;
        await context.SaveChangesAsync(cancellationToken);
        return habitGoal;
    }
}
