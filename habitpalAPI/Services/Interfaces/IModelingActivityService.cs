using habitpalAPI.Models.DTOs;

namespace habitpalAPI.Services.Interfaces;

public interface IModelingActivityService
{
    Task<List<ModelingActivityDto>> GetAllAsync(CancellationToken cancellationToken);

    Task<ModelingActivityDto> CreateAsync(CreateModelingActivityRequest request, CancellationToken cancellationToken);
}
