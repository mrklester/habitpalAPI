namespace habitpalAPI.Models.DTOs;

public record AiHabitNoteDto(int Id, string Title, string Description, DateTime CreatedAt, byte Impact);
