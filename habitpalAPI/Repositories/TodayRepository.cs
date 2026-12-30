using habitpalAPI.Data;
using habitpalAPI.Models.DTOs;
using habitpalAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace habitpalAPI.Repositories;

public class TodayRepository(HabitPalDbContext context) : ITodayRepository
{
    // These habits have their own tables without a slug column. The slugs must match the ones in the frontend.
    private const string AiSlug = "ai";
    private const string SpiritualSlug = "spiritual";
    private const string ReadingSlug = "reading";
    private const string BasketballSlug = "basketball";
    private const string ModelingSlug = "modeling";

    // The queries run one at a time because a DbContext can't run them in parallel.
    public async Task<List<TodayNoteDto>> GetNotesAsync(DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken)
    {
        var habitNotes = await context.HabitNotes
            .AsNoTracking()
            .Where(note => note.CreatedAt >= fromUtc && note.CreatedAt < toUtc)
            .Select(note => new TodayNoteDto(note.HabitSlug, note.Id, note.Category, note.Title, note.Description, note.CreatedAt, note.Impact, null, null))
            .ToListAsync(cancellationToken);

        var aiNotes = await context.AiHabitNotes
            .AsNoTracking()
            .Where(note => note.CreatedAt >= fromUtc && note.CreatedAt < toUtc)
            .Select(note => new TodayNoteDto(AiSlug, note.Id, null, note.Title, note.Description, note.CreatedAt, note.Impact, null, null))
            .ToListAsync(cancellationToken);

        var spiritualNotes = await context.SpiritualNotes
            .AsNoTracking()
            .Where(note => note.CreatedAt >= fromUtc && note.CreatedAt < toUtc)
            .Select(note => new TodayNoteDto(SpiritualSlug, note.Id, note.Category, note.Title, note.Description, note.CreatedAt, note.Impact, null, null))
            .ToListAsync(cancellationToken);

        var bookNotes = await context.BookNotes
            .AsNoTracking()
            .Where(note => note.CreatedAt >= fromUtc && note.CreatedAt < toUtc)
            .Select(note => new TodayNoteDto(ReadingSlug, note.Id, null, note.Title, note.Description, note.CreatedAt, note.Impact, note.BookId, note.Book.Title))
            .ToListAsync(cancellationToken);

        return [.. habitNotes, .. aiNotes, .. spiritualNotes, .. bookNotes];
    }

    public async Task<List<TodayActivityDto>> GetActivitiesAsync(DateOnly date, CancellationToken cancellationToken)
    {
        var habitActivities = await context.HabitActivities
            .AsNoTracking()
            .Where(activity => activity.ActivityDate == date)
            .Select(activity => new TodayActivityDto(activity.HabitSlug, activity.Id, activity.ActivityType, activity.Description, activity.ActivityDate, activity.Impact))
            .ToListAsync(cancellationToken);

        var basketballActivities = await context.BasketballActivities
            .AsNoTracking()
            .Where(activity => activity.ActivityDate == date)
            .Select(activity => new TodayActivityDto(BasketballSlug, activity.Id, activity.ActivityType, activity.Description, activity.ActivityDate, activity.Impact))
            .ToListAsync(cancellationToken);

        var modelingActivities = await context.ModelingActivities
            .AsNoTracking()
            .Where(activity => activity.ActivityDate == date)
            .Select(activity => new TodayActivityDto(ModelingSlug, activity.Id, activity.ActivityType, activity.Description, activity.ActivityDate, activity.Impact))
            .ToListAsync(cancellationToken);

        return [.. habitActivities, .. basketballActivities, .. modelingActivities];
    }
}
