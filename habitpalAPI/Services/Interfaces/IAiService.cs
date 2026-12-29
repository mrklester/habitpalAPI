using habitpalAPI.Models.DTOs;

namespace habitpalAPI.Services.Interfaces;

public interface IAiService
{
    Task<List<AiHabitNoteDto>> GetNotesAsync(CancellationToken cancellationToken);

    Task<AiHabitNoteDto> CreateNoteAsync(CreateAiHabitNoteRequest request, CancellationToken cancellationToken);

    /// <summary>Returns null when the note doesn't exist.</summary>
    Task<AiHabitNoteDto?> UpdateNoteAsync(int id, UpdateAiHabitNoteRequest request, CancellationToken cancellationToken);
}
