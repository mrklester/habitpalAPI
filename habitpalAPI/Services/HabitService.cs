using habitpalAPI.Models.DTOs;
using habitpalAPI.Models.Entities;
using habitpalAPI.Repositories.Interfaces;
using habitpalAPI.Services.Interfaces;

namespace habitpalAPI.Services;

public class HabitService(IHabitRepository repository) : IHabitService
{
    public async Task<List<HabitNoteDto>> GetNotesAsync(string habitSlug, CancellationToken cancellationToken)
    {
        var notes = await repository.GetNotesAsync(habitSlug, cancellationToken);
        return notes.Select(ToDto).ToList();
    }

    public async Task<HabitNoteDto> CreateNoteAsync(string habitSlug, CreateHabitNoteRequest request, CancellationToken cancellationToken)
    {
        // CreatedAt is left unset so the database fills it in.
        var note = new HabitNote
        {
            HabitSlug = habitSlug,
            Category = request.Category?.Trim(),
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            Impact = request.Impact
        };

        return ToDto(await repository.AddNoteAsync(note, cancellationToken));
    }

    public async Task<HabitNoteDto?> UpdateNoteAsync(string habitSlug, int id, UpdateHabitNoteRequest request, CancellationToken cancellationToken)
    {
        var note = await repository.UpdateNoteAsync(habitSlug, id, request.Category?.Trim(), request.Title.Trim(), request.Description.Trim(), request.Impact, cancellationToken);
        return note is null ? null : ToDto(note);
    }

    public async Task<List<HabitActivityDto>> GetActivitiesAsync(string habitSlug, CancellationToken cancellationToken)
    {
        var activities = await repository.GetActivitiesAsync(habitSlug, cancellationToken);
        return activities.Select(ToDto).ToList();
    }

    public async Task<HabitActivityDto> CreateActivityAsync(string habitSlug, CreateHabitActivityRequest request, CancellationToken cancellationToken)
    {
        // CreatedAt is left unset so the database fills it in.
        var activity = new HabitActivity
        {
            HabitSlug = habitSlug,
            ActivityType = request.Type.Trim(),
            Description = request.Drill.Trim(),
            ActivityDate = request.Date!.Value,
            Impact = request.Impact
        };

        return ToDto(await repository.AddActivityAsync(activity, cancellationToken));
    }

    public async Task<HabitActivityDto?> UpdateActivityAsync(string habitSlug, int id, UpdateHabitActivityRequest request, CancellationToken cancellationToken)
    {
        var activity = await repository.UpdateActivityAsync(habitSlug, id, request.Type.Trim(), request.Drill.Trim(), request.Date!.Value, request.Impact, cancellationToken);
        return activity is null ? null : ToDto(activity);
    }

    // SQL Server doesn't store the time zone, so mark the date as UTC for the frontend.
    private static HabitNoteDto ToDto(HabitNote note) =>
        new(note.Id, note.Category, note.Title, note.Description, DateTime.SpecifyKind(note.CreatedAt, DateTimeKind.Utc), note.Impact);

    private static HabitActivityDto ToDto(HabitActivity activity) =>
        new(activity.Id, activity.ActivityType, activity.Description, activity.ActivityDate, activity.Impact);
}
