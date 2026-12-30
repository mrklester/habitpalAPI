using habitpalAPI.Models.DTOs;

namespace habitpalAPI.Services.Interfaces;

public interface ITodayService
{
    /// <summary>Everything recorded in one day, newest first. The user's day runs from fromUtc up to, but not including, toUtc.</summary>
    Task<TodayDto> GetAsync(DateOnly date, DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken);
}
