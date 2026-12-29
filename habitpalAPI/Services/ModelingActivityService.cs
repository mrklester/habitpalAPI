using habitpalAPI.Models.DTOs;
using habitpalAPI.Models.Entities;
using habitpalAPI.Repositories.Interfaces;
using habitpalAPI.Services.Interfaces;

namespace habitpalAPI.Services;

public class ModelingActivityService(IModelingActivityRepository repository) : IModelingActivityService
{
    public async Task<List<ModelingActivityDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        var activities = await repository.GetAllAsync(cancellationToken);
        return activities.Select(ToDto).ToList();
    }

    public async Task<ModelingActivityDto> CreateAsync(CreateModelingActivityRequest request, CancellationToken cancellationToken)
    {
        // CreatedAt is left unset so the database fills it in.
        var activity = new ModelingActivity
        {
            ActivityType = request.Type.Trim(),
            Description = request.Drill.Trim(),
            ActivityDate = request.Date!.Value
        };

        return ToDto(await repository.AddAsync(activity, cancellationToken));
    }

    private static ModelingActivityDto ToDto(ModelingActivity activity) =>
        new(activity.Id, activity.ActivityType, activity.Description, activity.ActivityDate);
}
