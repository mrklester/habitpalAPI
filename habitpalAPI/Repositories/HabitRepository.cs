using habitpalAPI.Data;
using habitpalAPI.Models.Entities;
using habitpalAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace habitpalAPI.Repositories;

public class HabitRepository(HabitPalDbContext context) : IHabitRepository
{
    public Task<List<HabitNote>> GetNotesAsync(string habitSlug, CancellationToken cancellationToken) =>
        context.HabitNotes
            .AsNoTracking()
            .Where(note => note.HabitSlug == habitSlug)
            .OrderByDescending(note => note.CreatedAt)
            .ThenByDescending(note => note.Id)
            .ToListAsync(cancellationToken);

    public async Task<HabitNote> AddNoteAsync(HabitNote note, CancellationToken cancellationToken)
    {
        context.HabitNotes.Add(note);
        await context.SaveChangesAsync(cancellationToken);
        return note;
    }

    public async Task<HabitNote?> UpdateNoteAsync(string habitSlug, int id, string? category, string title, string description, byte impact, CancellationToken cancellationToken)
    {
        var note = await context.HabitNotes.SingleOrDefaultAsync(item => item.Id == id && item.HabitSlug == habitSlug, cancellationToken);
        if (note is null) return null;

        note.Category = category;
        note.Title = title;
        note.Description = description;
        note.Impact = impact;
        await context.SaveChangesAsync(cancellationToken);
        return note;
    }

    public Task<List<HabitActivity>> GetActivitiesAsync(string habitSlug, CancellationToken cancellationToken) =>
        context.HabitActivities
            .AsNoTracking()
            .Where(activity => activity.HabitSlug == habitSlug)
            .OrderByDescending(activity => activity.ActivityDate)
            .ThenByDescending(activity => activity.Id)
            .ToListAsync(cancellationToken);

    public async Task<HabitActivity> AddActivityAsync(HabitActivity activity, CancellationToken cancellationToken)
    {
        context.HabitActivities.Add(activity);
        await context.SaveChangesAsync(cancellationToken);
        return activity;
    }

    public async Task<HabitActivity?> UpdateActivityAsync(string habitSlug, int id, string activityType, string description, DateOnly activityDate, byte impact, CancellationToken cancellationToken)
    {
        var activity = await context.HabitActivities.SingleOrDefaultAsync(item => item.Id == id && item.HabitSlug == habitSlug, cancellationToken);
        if (activity is null) return null;

        activity.ActivityType = activityType;
        activity.Description = description;
        activity.ActivityDate = activityDate;
        activity.Impact = impact;
        await context.SaveChangesAsync(cancellationToken);
        return activity;
    }
}
