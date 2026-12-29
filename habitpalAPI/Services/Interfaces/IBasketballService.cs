using habitpalAPI.Models.DTOs;

namespace habitpalAPI.Services.Interfaces;

public interface IBasketballService
{
    Task<List<BasketballActivityDto>> GetActivitiesAsync(CancellationToken cancellationToken);

    Task<BasketballActivityDto> CreateActivityAsync(CreateBasketballActivityRequest request, CancellationToken cancellationToken);
}
