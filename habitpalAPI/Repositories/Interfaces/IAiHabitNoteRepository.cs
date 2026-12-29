using habitpalAPI.Models.Entities;

namespace habitpalAPI.Repositories.Interfaces;

public interface IAiHabitNoteRepository
{
    Task<List<AiHabitNote>> GetAllAsync(CancellationToken cancellationToken);

    Task<AiHabitNote> AddAsync(AiHabitNote note, CancellationToken cancellationToken);
}
