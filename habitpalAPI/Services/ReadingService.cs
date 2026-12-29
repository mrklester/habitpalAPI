using habitpalAPI.Models.DTOs;
using habitpalAPI.Models.Entities;
using habitpalAPI.Repositories.Interfaces;
using habitpalAPI.Services.Interfaces;

namespace habitpalAPI.Services;

public class ReadingService(IReadingRepository repository) : IReadingService
{
    public async Task<List<BookDto>> GetBooksAsync(CancellationToken cancellationToken)
    {
        var books = await repository.GetBooksAsync(cancellationToken);
        return books.Select(ToDto).ToList();
    }

    public async Task<BookDto> CreateBookAsync(CreateBookRequest request, CancellationToken cancellationToken)
    {
        // CreatedAt is left unset so the database fills it in.
        var book = new Book
        {
            Title = request.Title.Trim(),
            Author = request.Author.Trim(),
            LastPage = request.LastPage
        };

        return ToDto(await repository.AddBookAsync(book, cancellationToken));
    }

    public async Task<List<BookNoteDto>?> GetNotesAsync(int bookId, CancellationToken cancellationToken)
    {
        if (!await repository.BookExistsAsync(bookId, cancellationToken)) return null;

        var notes = await repository.GetNotesAsync(bookId, cancellationToken);
        return notes.Select(ToDto).ToList();
    }

    public async Task<BookNoteDto?> CreateNoteAsync(int bookId, CreateBookNoteRequest request, CancellationToken cancellationToken)
    {
        if (!await repository.BookExistsAsync(bookId, cancellationToken)) return null;

        // CreatedAt is left unset so the database fills it in.
        var note = new BookNote
        {
            BookId = bookId,
            Title = request.Title.Trim(),
            Description = request.Description.Trim()
        };

        return ToDto(await repository.AddNoteAsync(note, cancellationToken));
    }

    private static BookDto ToDto(Book book) => new(book.Id, book.Title, book.Author, book.LastPage);

    // SQL Server doesn't store the time zone, so mark the date as UTC for the frontend.
    private static BookNoteDto ToDto(BookNote note) =>
        new(note.Id, note.Title, note.Description, DateTime.SpecifyKind(note.CreatedAt, DateTimeKind.Utc));
}
