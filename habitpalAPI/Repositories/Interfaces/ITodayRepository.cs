using habitpalAPI.Models.DTOs;

namespace habitpalAPI.Repositories.Interfaces;

/// <summary>Reads one day's notes and activities from every habit's table.</summary>
public interface ITodayRepository
{
    /// <summary>Notes created from fromUtc up to, but not including, toUtc. Not sorted.</summary>
    Task<List<TodayNoteDto>> GetNotesAsync(DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken);

    /// <summary>Activities done on the date. Not sorted.</summary>
    Task<List<TodayActivityDto>> GetActivitiesAsync(DateOnly date, CancellationToken cancellationToken);
}
