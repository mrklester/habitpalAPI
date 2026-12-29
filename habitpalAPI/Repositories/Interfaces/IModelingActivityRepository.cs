using habitpalAPI.Models.Entities;

namespace habitpalAPI.Repositories.Interfaces;

public interface IModelingActivityRepository
{
    Task<List<ModelingActivity>> GetAllAsync(CancellationToken cancellationToken);

    Task<ModelingActivity> AddAsync(ModelingActivity activity, CancellationToken cancellationToken);
}
