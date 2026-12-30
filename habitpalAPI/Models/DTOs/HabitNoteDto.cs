namespace habitpalAPI.Models.DTOs;

public record HabitNoteDto(int Id, string? Category, string Title, string Description, DateTime CreatedAt, byte Impact);
