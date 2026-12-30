using habitpalAPI.Models.DTOs;
using habitpalAPI.Repositories.Interfaces;
using habitpalAPI.Services.Interfaces;

namespace habitpalAPI.Services;

public class TodayService(ITodayRepository repository) : ITodayService
{
    public async Task<TodayDto> GetAsync(DateOnly date, DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken)
    {
        var notes = await repository.GetNotesAsync(fromUtc, toUtc, cancellationToken);
        var activities = await repository.GetActivitiesAsync(date, cancellationToken);

        return new TodayDto(
            // SQL Server doesn't store the time zone, so mark the date as UTC for the frontend.
            notes.OrderByDescending(note => note.CreatedAt)
                .ThenByDescending(note => note.Id)
                .Select(note => note with { CreatedAt = DateTime.SpecifyKind(note.CreatedAt, DateTimeKind.Utc) })
                .ToList(),
            // They all have the same date, so the newest is the one with the highest id.
            activities.OrderByDescending(activity => activity.Id).ToList());
    }
}
