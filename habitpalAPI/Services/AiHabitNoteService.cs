using habitpalAPI.Models.DTOs;
using habitpalAPI.Models.Entities;
using habitpalAPI.Repositories.Interfaces;
using habitpalAPI.Services.Interfaces;

namespace habitpalAPI.Services;

public class AiHabitNoteService(IAiHabitNoteRepository repository) : IAiHabitNoteService
{
    public async Task<List<AiHabitNoteDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        var notes = await repository.GetAllAsync(cancellationToken);
        return notes.Select(ToDto).ToList();
    }

    public async Task<AiHabitNoteDto> CreateAsync(CreateAiHabitNoteRequest request, CancellationToken cancellationToken)
    {
        // CreatedAt is left unset so the database fills it in.
        var note = new AiHabitNote
        {
            Title = request.Title.Trim(),
            Description = request.Description.Trim()
        };

        return ToDto(await repository.AddAsync(note, cancellationToken));
    }

    // SQL Server doesn't store the time zone, so mark the date as UTC for the frontend.
    private static AiHabitNoteDto ToDto(AiHabitNote note) =>
        new(note.Id, note.Title, note.Description, DateTime.SpecifyKind(note.CreatedAt, DateTimeKind.Utc));
}
