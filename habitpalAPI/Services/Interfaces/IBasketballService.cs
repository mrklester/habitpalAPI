using habitpalAPI.Models.DTOs;

namespace habitpalAPI.Services.Interfaces;

public interface IBasketballService
{
    Task<List<BasketballActivityDto>> GetActivitiesAsync(CancellationToken cancellationToken);

    Task<BasketballActivityDto> CreateActivityAsync(CreateBasketballActivityRequest request, CancellationToken cancellationToken);

    /// <summary>Returns null when the activity doesn't exist.</summary>
    Task<BasketballActivityDto?> UpdateActivityAsync(int id, UpdateBasketballActivityRequest request, CancellationToken cancellationToken);
}
