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
            Description = request.Description.Trim(),
            Impact = request.Impact
        };

        return ToDto(await repository.AddNoteAsync(note, cancellationToken));
    }

    public async Task<SpiritualNoteDto?> UpdateNoteAsync(int id, UpdateSpiritualNoteRequest request, CancellationToken cancellationToken)
    {
        var note = await repository.UpdateNoteAsync(id, request.Category.Trim(), request.Title.Trim(), request.Description.Trim(), request.Impact, cancellationToken);
        return note is null ? null : ToDto(note);
    }

    // SQL Server doesn't store the time zone, so mark the date as UTC for the frontend.
    private static SpiritualNoteDto ToDto(SpiritualNote note) =>
        new(note.Id, note.Category, note.Title, note.Description, DateTime.SpecifyKind(note.CreatedAt, DateTimeKind.Utc), note.Impact);
}
