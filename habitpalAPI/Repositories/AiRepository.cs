using habitpalAPI.Data;
using habitpalAPI.Models.Entities;
using habitpalAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace habitpalAPI.Repositories;

public class AiRepository(HabitPalDbContext context) : IAiRepository
{
    public Task<List<AiHabitNote>> GetNotesAsync(CancellationToken cancellationToken) =>
        context.AiHabitNotes
            .AsNoTracking()
            .OrderByDescending(note => note.CreatedAt)
            .ThenByDescending(note => note.Id)
            .ToListAsync(cancellationToken);

    public async Task<AiHabitNote> AddNoteAsync(AiHabitNote note, CancellationToken cancellationToken)
    {
        context.AiHabitNotes.Add(note);
        await context.SaveChangesAsync(cancellationToken);
        return note;
    }
}
