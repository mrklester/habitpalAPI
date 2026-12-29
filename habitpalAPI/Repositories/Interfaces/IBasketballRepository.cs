using habitpalAPI.Models.Entities;

namespace habitpalAPI.Repositories.Interfaces;

public interface IBasketballRepository
{
    Task<List<BasketballActivity>> GetActivitiesAsync(CancellationToken cancellationToken);

    Task<BasketballActivity> AddActivityAsync(BasketballActivity activity, CancellationToken cancellationToken);
}
