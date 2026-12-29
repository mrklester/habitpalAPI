using habitpalAPI.Models.DTOs;
using habitpalAPI.Models.Entities;
using habitpalAPI.Repositories.Interfaces;
using habitpalAPI.Services.Interfaces;

namespace habitpalAPI.Services;

public class SpiritualService(ISpiritualRepository repository) : ISpiritualService
{
    public async Task<List<SpiritualNoteDto>> GetNotesAsync(CancellationToken cancellationToken)
    {
        var notes = await repository.GetNotesAsync(cancellationToken);
        return notes.Select(ToDto).ToList();
    }

    public async Task<SpiritualNoteDto> CreateNoteAsync(CreateSpiritualNoteRequest request, CancellationToken cancellationToken)
    {
        // CreatedAt is left unset so the database fills it in.
        var note = new SpiritualNote
        {
            Category = request.Category.Trim(),
            Title = request.Title.Trim(),
            Description = request.Description.Trim()
        };

        return ToDto(await repository.AddNoteAsync(note, cancellationToken));
    }

    // SQL Server doesn't store the time zone, so mark the date as UTC for the frontend.
    private static SpiritualNoteDto ToDto(SpiritualNote note) =>
        new(note.Id, note.Category, note.Title, note.Description, DateTime.SpecifyKind(note.CreatedAt, DateTimeKind.Utc));
}
