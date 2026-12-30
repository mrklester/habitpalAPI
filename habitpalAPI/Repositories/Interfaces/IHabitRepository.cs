using habitpalAPI.Models.Entities;

namespace habitpalAPI.Repositories.Interfaces;

/// <summary>Notes and activities of the habits that share the HabitNotes and HabitActivities tables.</summary>
public interface IHabitRepository
{
    Task<List<HabitNote>> GetNotesAsync(string habitSlug, CancellationToken cancellationToken);

    Task<HabitNote> AddNoteAsync(HabitNote note, CancellationToken cancellationToken);

    /// <summary>Returns null when the habit has no such note.</summary>
    Task<HabitNote?> UpdateNoteAsync(string habitSlug, int id, string? category, string title, string description, byte impact, CancellationToken cancellationToken);

    Task<List<HabitActivity>> GetActivitiesAsync(string habitSlug, CancellationToken cancellationToken);

    Task<HabitActivity> AddActivityAsync(HabitActivity activity, CancellationToken cancellationToken);

    /// <summary>Returns null when the habit has no such activity.</summary>
    Task<HabitActivity?> UpdateActivityAsync(string habitSlug, int id, string activityType, string description, DateOnly activityDate, byte impact, CancellationToken cancellationToken);
}
