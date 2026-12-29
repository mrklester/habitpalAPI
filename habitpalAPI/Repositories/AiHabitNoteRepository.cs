using habitpalAPI.Data;
using habitpalAPI.Models.Entities;
using habitpalAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace habitpalAPI.Repositories;

public class AiHabitNoteRepository(HabitPalDbContext context) : IAiHabitNoteRepository
{
    public Task<List<AiHabitNote>> GetAllAsync(CancellationToken cancellationToken) =>
        context.AiHabitNotes
            .AsNoTracking()
            .OrderByDescending(note => note.CreatedAt)
            .ThenByDescending(note => note.Id)
            .ToListAsync(cancellationToken);

    public async Task<AiHabitNote> AddAsync(AiHabitNote note, CancellationToken cancellationToken)
    {
        context.AiHabitNotes.Add(note);
        await context.SaveChangesAsync(cancellationToken);
        return note;
    }
}
