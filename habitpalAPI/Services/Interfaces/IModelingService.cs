using habitpalAPI.Models.DTOs;

namespace habitpalAPI.Services.Interfaces;

public interface IModelingService
{
    Task<List<ModelingActivityDto>> GetActivitiesAsync(CancellationToken cancellationToken);

    Task<ModelingActivityDto> CreateActivityAsync(CreateModelingActivityRequest request, CancellationToken cancellationToken);
}
