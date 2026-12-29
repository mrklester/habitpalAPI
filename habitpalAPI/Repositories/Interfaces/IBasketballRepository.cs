using habitpalAPI.Models.Entities;

namespace habitpalAPI.Repositories.Interfaces;

public interface IBasketballRepository
{
    Task<List<BasketballActivity>> GetActivitiesAsync(CancellationToken cancellationToken);

    Task<BasketballActivity> AddActivityAsync(BasketballActivity activity, CancellationToken cancellationToken);

    /// <summary>Returns null when the activity doesn't exist.</summary>
    Task<BasketballActivity?> UpdateActivityAsync(int id, string activityType, string description, DateOnly activityDate, byte impact, CancellationToken cancellationToken);
}
