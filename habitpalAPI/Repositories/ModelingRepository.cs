using habitpalAPI.Data;
using habitpalAPI.Models.Entities;
using habitpalAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace habitpalAPI.Repositories;

public class ModelingRepository(HabitPalDbContext context) : IModelingRepository
{
    public Task<List<ModelingActivity>> GetActivitiesAsync(CancellationToken cancellationToken) =>
        context.ModelingActivities
            .AsNoTracking()
            .OrderByDescending(activity => activity.ActivityDate)
            .ThenByDescending(activity => activity.Id)
            .ToListAsync(cancellationToken);

    public async Task<ModelingActivity> AddActivityAsync(ModelingActivity activity, CancellationToken cancellationToken)
    {
        context.ModelingActivities.Add(activity);
        await context.SaveChangesAsync(cancellationToken);
        return activity;
    }

    public async Task<ModelingActivity?> UpdateActivityAsync(int id, string activityType, string description, DateOnly activityDate, byte impact, CancellationToken cancellationToken)
    {
        var activity = await context.ModelingActivities.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (activity is null) return null;

        activity.ActivityType = activityType;
        activity.Description = description;
        activity.ActivityDate = activityDate;
        activity.Impact = impact;
        await context.SaveChangesAsync(cancellationToken);
        return activity;
    }
}
