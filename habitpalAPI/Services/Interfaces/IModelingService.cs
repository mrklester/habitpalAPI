using habitpalAPI.Models.DTOs;

namespace habitpalAPI.Services.Interfaces;

public interface IModelingService
{
    Task<List<ModelingActivityDto>> GetActivitiesAsync(CancellationToken cancellationToken);

    Task<ModelingActivityDto> CreateActivityAsync(CreateModelingActivityRequest request, CancellationToken cancellationToken);

    /// <summary>Returns null when the activity doesn't exist.</summary>
    Task<ModelingActivityDto?> UpdateActivityAsync(int id, UpdateModelingActivityRequest request, CancellationToken cancellationToken);
}
