using habitpalAPI.Data;
using habitpalAPI.Models.Entities;
using habitpalAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace habitpalAPI.Repositories;

public class BasketballRepository(HabitPalDbContext context) : IBasketballRepository
{
    public Task<List<BasketballActivity>> GetActivitiesAsync(CancellationToken cancellationToken) =>
        context.BasketballActivities
            .AsNoTracking()
            .OrderByDescending(activity => activity.ActivityDate)
            .ThenByDescending(activity => activity.Id)
            .ToListAsync(cancellationToken);

    public async Task<BasketballActivity> AddActivityAsync(BasketballActivity activity, CancellationToken cancellationToken)
    {
        context.BasketballActivities.Add(activity);
        await context.SaveChangesAsync(cancellationToken);
        return activity;
    }

    public async Task<BasketballActivity?> UpdateActivityAsync(int id, string activityType, string description, DateOnly activityDate, byte impact, CancellationToken cancellationToken)
    {
        var activity = await context.BasketballActivities.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (activity is null) return null;

        activity.ActivityType = activityType;
        activity.Description = description;
        activity.ActivityDate = activityDate;
        activity.Impact = impact;
        await context.SaveChangesAsync(cancellationToken);
        return activity;
    }
}
