using habitpalAPI.Models.Entities;

namespace habitpalAPI.Repositories.Interfaces;

public interface ISpiritualRepository
{
    Task<List<SpiritualNote>> GetNotesAsync(CancellationToken cancellationToken);

    Task<SpiritualNote> AddNoteAsync(SpiritualNote note, CancellationToken cancellationToken);
}
