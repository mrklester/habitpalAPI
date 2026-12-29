using habitpalAPI.Models.Entities;

namespace habitpalAPI.Repositories.Interfaces;

public interface ISpiritualRepository
{
    Task<List<SpiritualNote>> GetNotesAsync(CancellationToken cancellationToken);

    Task<SpiritualNote> AddNoteAsync(SpiritualNote note, CancellationToken cancellationToken);

    /// <summary>Returns null when the note doesn't exist.</summary>
    Task<SpiritualNote?> UpdateNoteAsync(int id, string category, string title, string description, byte impact, CancellationToken cancellationToken);
}
