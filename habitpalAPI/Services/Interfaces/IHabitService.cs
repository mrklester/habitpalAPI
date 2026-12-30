using habitpalAPI.Models.DTOs;

namespace habitpalAPI.Services.Interfaces;

/// <summary>Notes and activities of the habits that share the HabitNotes and HabitActivities tables.</summary>
public interface IHabitService
{
    Task<List<HabitNoteDto>> GetNotesAsync(string habitSlug, CancellationToken cancellationToken);

    Task<HabitNoteDto> CreateNoteAsync(string habitSlug, CreateHabitNoteRequest request, CancellationToken cancellationToken);

    /// <summary>Returns null when the habit has no such note.</summary>
    Task<HabitNoteDto?> UpdateNoteAsync(string habitSlug, int id, UpdateHabitNoteRequest request, CancellationToken cancellationToken);

    Task<List<HabitActivityDto>> GetActivitiesAsync(string habitSlug, CancellationToken cancellationToken);

    Task<HabitActivityDto> CreateActivityAsync(string habitSlug, CreateHabitActivityRequest request, CancellationToken cancellationToken);

    /// <summary>Returns null when the habit has no such activity.</summary>
    Task<HabitActivityDto?> UpdateActivityAsync(string habitSlug, int id, UpdateHabitActivityRequest request, CancellationToken cancellationToken);
}
