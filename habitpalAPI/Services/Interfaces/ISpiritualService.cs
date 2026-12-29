using habitpalAPI.Models.DTOs;

namespace habitpalAPI.Services.Interfaces;

public interface ISpiritualService
{
    Task<List<SpiritualNoteDto>> GetNotesAsync(CancellationToken cancellationToken);

    Task<SpiritualNoteDto> CreateNoteAsync(CreateSpiritualNoteRequest request, CancellationToken cancellationToken);
}
