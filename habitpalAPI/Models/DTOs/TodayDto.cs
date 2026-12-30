namespace habitpalAPI.Models.DTOs;

/// <summary>Everything recorded in one day, across all habits.</summary>
public record TodayDto(List<TodayNoteDto> Notes, List<TodayActivityDto> Activities);
