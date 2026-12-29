using habitpalAPI.Data;
using habitpalAPI.Models.Entities;
using habitpalAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace habitpalAPI.Repositories;

public class ReadingRepository(HabitPalDbContext context) : IReadingRepository
{
    public Task<List<Book>> GetBooksAsync(CancellationToken cancellationToken) =>
        context.Books
            .AsNoTracking()
            .OrderByDescending(book => book.CreatedAt)
            .ThenByDescending(book => book.Id)
            .ToListAsync(cancellationToken);

    public async Task<Book> AddBookAsync(Book book, CancellationToken cancellationToken)
    {
        context.Books.Add(book);
        await context.SaveChangesAsync(cancellationToken);
        return book;
    }

    public Task<bool> BookExistsAsync(int bookId, CancellationToken cancellationToken) =>
        context.Books.AnyAsync(book => book.Id == bookId, cancellationToken);

    public Task<List<BookNote>> GetNotesAsync(int bookId, CancellationToken cancellationToken) =>
        context.BookNotes
            .AsNoTracking()
            .Where(note => note.BookId == bookId)
            .OrderByDescending(note => note.CreatedAt)
            .ThenByDescending(note => note.Id)
            .ToListAsync(cancellationToken);

    public async Task<BookNote> AddNoteAsync(BookNote note, CancellationToken cancellationToken)
    {
        context.BookNotes.Add(note);
        await context.SaveChangesAsync(cancellationToken);
        return note;
    }

    public async Task<BookNote?> UpdateNoteAsync(int bookId, int id, string title, string description, byte impact, CancellationToken cancellationToken)
    {
        var note = await context.BookNotes.SingleOrDefaultAsync(item => item.Id == id && item.BookId == bookId, cancellationToken);
        if (note is null) return null;

        note.Title = title;
        note.Description = description;
        note.Impact = impact;
        await context.SaveChangesAsync(cancellationToken);
        return note;
    }
}
