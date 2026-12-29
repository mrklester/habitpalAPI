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
}
