using habitpalAPI.Models.DTOs;

namespace habitpalAPI.Services.Interfaces;

public interface IAiHabitNoteService
{
    Task<List<AiHabitNoteDto>> GetAllAsync(CancellationToken cancellationToken);

    Task<AiHabitNoteDto> CreateAsync(CreateAiHabitNoteRequest request, CancellationToken cancellationToken);
}
