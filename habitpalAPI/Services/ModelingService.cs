using habitpalAPI.Models.DTOs;
using habitpalAPI.Models.Entities;
using habitpalAPI.Repositories.Interfaces;
using habitpalAPI.Services.Interfaces;

namespace habitpalAPI.Services;

public class ModelingService(IModelingRepository repository) : IModelingService
{
    public async Task<List<ModelingActivityDto>> GetActivitiesAsync(CancellationToken cancellationToken)
    {
        var activities = await repository.GetActivitiesAsync(cancellationToken);
        return activities.Select(ToDto).ToList();
    }

    public async Task<ModelingActivityDto> CreateActivityAsync(CreateModelingActivityRequest request, CancellationToken cancellationToken)
    {
        // CreatedAt is left unset so the database fills it in.
        var activity = new ModelingActivity
        {
            ActivityType = request.Type.Trim(),
            Description = request.Drill.Trim(),
            ActivityDate = request.Date!.Value,
            Impact = request.Impact
        };

        return ToDto(await repository.AddActivityAsync(activity, cancellationToken));
    }

    public async Task<ModelingActivityDto?> UpdateActivityAsync(int id, UpdateModelingActivityRequest request, CancellationToken cancellationToken)
    {
        var activity = await repository.UpdateActivityAsync(id, request.Type.Trim(), request.Drill.Trim(), request.Date!.Value, request.Impact, cancellationToken);
        return activity is null ? null : ToDto(activity);
    }

    private static ModelingActivityDto ToDto(ModelingActivity activity) =>
        new(activity.Id, activity.ActivityType, activity.Description, activity.ActivityDate, activity.Impact);
}
