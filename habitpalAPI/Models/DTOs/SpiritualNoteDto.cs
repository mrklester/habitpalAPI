namespace habitpalAPI.Models.DTOs;

public record SpiritualNoteDto(int Id, string Category, string Title, string Description, DateTime CreatedAt, byte Impact);
