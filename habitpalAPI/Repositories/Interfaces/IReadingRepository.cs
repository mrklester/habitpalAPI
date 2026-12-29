using habitpalAPI.Models.Entities;

namespace habitpalAPI.Repositories.Interfaces;

public interface IReadingRepository
{
    Task<List<Book>> GetBooksAsync(CancellationToken cancellationToken);

    Task<Book> AddBookAsync(Book book, CancellationToken cancellationToken);

    Task<bool> BookExistsAsync(int bookId, CancellationToken cancellationToken);

    Task<List<BookNote>> GetNotesAsync(int bookId, CancellationToken cancellationToken);

    Task<BookNote> AddNoteAsync(BookNote note, CancellationToken cancellationToken);

    /// <summary>Returns null when the note doesn't exist.</summary>
    Task<BookNote?> UpdateNoteAsync(int bookId, int id, string title, string description, byte impact, CancellationToken cancellationToken);
}
