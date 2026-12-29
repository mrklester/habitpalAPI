using habitpalAPI.Models.Entities;

namespace habitpalAPI.Repositories.Interfaces;

public interface IAiRepository
{
    Task<List<AiHabitNote>> GetNotesAsync(CancellationToken cancellationToken);

    Task<AiHabitNote> AddNoteAsync(AiHabitNote note, CancellationToken cancellationToken);

    /// <summary>Returns null when the note doesn't exist.</summary>
    Task<AiHabitNote?> UpdateNoteAsync(int id, string title, string description, byte impact, CancellationToken cancellationToken);
}
