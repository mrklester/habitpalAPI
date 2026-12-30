namespace habitpalAPI.Models.DTOs;

/// <summary>A note from any habit. BookId and BookTitle are only set for book notes.</summary>
public record TodayNoteDto(string HabitSlug, int Id, string? Category, string Title, string Description, DateTime CreatedAt, byte Impact, int? BookId, string? BookTitle);
