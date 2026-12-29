using habitpalAPI.Models.Entities;

namespace habitpalAPI.Repositories.Interfaces;

public interface IModelingRepository
{
    Task<List<ModelingActivity>> GetActivitiesAsync(CancellationToken cancellationToken);

    Task<ModelingActivity> AddActivityAsync(ModelingActivity activity, CancellationToken cancellationToken);
}
