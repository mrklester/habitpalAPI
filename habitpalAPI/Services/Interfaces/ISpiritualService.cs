using habitpalAPI.Models.DTOs;

namespace habitpalAPI.Services.Interfaces;

public interface ISpiritualService
{
    Task<List<SpiritualNoteDto>> GetNotesAsync(CancellationToken cancellationToken);

    Task<SpiritualNoteDto> CreateNoteAsync(CreateSpiritualNoteRequest request, CancellationToken cancellationToken);

    /// <summary>Returns null when the note doesn't exist.</summary>
    Task<SpiritualNoteDto?> UpdateNoteAsync(int id, UpdateSpiritualNoteRequest request, CancellationToken cancellationToken);
}
