using habitpalAPI.Models.DTOs;
using habitpalAPI.Models.Entities;
using habitpalAPI.Repositories.Interfaces;
using habitpalAPI.Services.Interfaces;

namespace habitpalAPI.Services;

public class BasketballService(IBasketballRepository repository) : IBasketballService
{
    public async Task<List<BasketballActivityDto>> GetActivitiesAsync(CancellationToken cancellationToken)
    {
        var activities = await repository.GetActivitiesAsync(cancellationToken);
        return activities.Select(ToDto).ToList();
    }

    public async Task<BasketballActivityDto> CreateActivityAsync(CreateBasketballActivityRequest request, CancellationToken cancellationToken)
    {
        // CreatedAt is left unset so the database fills it in.
        var activity = new BasketballActivity
        {
            ActivityType = request.Type.Trim(),
            Description = request.Drill.Trim(),
            ActivityDate = request.Date!.Value,
            Impact = request.Impact
        };

        return ToDto(await repository.AddActivityAsync(activity, cancellationToken));
    }

    public async Task<BasketballActivityDto?> UpdateActivityAsync(int id, UpdateBasketballActivityRequest request, CancellationToken cancellationToken)
    {
        var activity = await repository.UpdateActivityAsync(id, request.Type.Trim(), request.Drill.Trim(), request.Date!.Value, request.Impact, cancellationToken);
        return activity is null ? null : ToDto(activity);
    }

    private static BasketballActivityDto ToDto(BasketballActivity activity) =>
        new(activity.Id, activity.ActivityType, activity.Description, activity.ActivityDate, activity.Impact);
}
