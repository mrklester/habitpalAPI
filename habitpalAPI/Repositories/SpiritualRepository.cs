using habitpalAPI.Data;
using habitpalAPI.Models.Entities;
using habitpalAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace habitpalAPI.Repositories;

public class SpiritualRepository(HabitPalDbContext context) : ISpiritualRepository
{
    public Task<List<SpiritualNote>> GetNotesAsync(CancellationToken cancellationToken) =>
        context.SpiritualNotes
            .AsNoTracking()
            .OrderByDescending(note => note.CreatedAt)
            .ThenByDescending(note => note.Id)
            .ToListAsync(cancellationToken);

    public async Task<SpiritualNote> AddNoteAsync(SpiritualNote note, CancellationToken cancellationToken)
    {
        context.SpiritualNotes.Add(note);
        await context.SaveChangesAsync(cancellationToken);
        return note;
    }
}
