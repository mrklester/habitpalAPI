namespace habitpalAPI.Models.DTOs;

public record BookNoteDto(int Id, string Title, string Description, DateTime CreatedAt, byte Impact);
