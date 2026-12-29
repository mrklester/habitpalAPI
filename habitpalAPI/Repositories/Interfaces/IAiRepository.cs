using habitpalAPI.Models.Entities;

namespace habitpalAPI.Repositories.Interfaces;

public interface IAiRepository
{
    Task<List<AiHabitNote>> GetNotesAsync(CancellationToken cancellationToken);

    Task<AiHabitNote> AddNoteAsync(AiHabitNote note, CancellationToken cancellationToken);
}
