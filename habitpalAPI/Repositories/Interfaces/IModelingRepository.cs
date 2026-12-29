using habitpalAPI.Models.Entities;

namespace habitpalAPI.Repositories.Interfaces;

public interface IModelingRepository
{
    Task<List<ModelingActivity>> GetActivitiesAsync(CancellationToken cancellationToken);

    Task<ModelingActivity> AddActivityAsync(ModelingActivity activity, CancellationToken cancellationToken);

    /// <summary>Returns null when the activity doesn't exist.</summary>
    Task<ModelingActivity?> UpdateActivityAsync(int id, string activityType, string description, DateOnly activityDate, byte impact, CancellationToken cancellationToken);
}
