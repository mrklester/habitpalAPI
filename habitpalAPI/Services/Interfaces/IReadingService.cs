using habitpalAPI.Models.DTOs;

namespace habitpalAPI.Services.Interfaces;

public interface IReadingService
{
    Task<List<BookDto>> GetBooksAsync(CancellationToken cancellationToken);

    Task<BookDto> CreateBookAsync(CreateBookRequest request, CancellationToken cancellationToken);

    /// <summary>Returns null when the book doesn't exist.</summary>
    Task<List<BookNoteDto>?> GetNotesAsync(int bookId, CancellationToken cancellationToken);

    /// <summary>Returns null when the book doesn't exist.</summary>
    Task<BookNoteDto?> CreateNoteAsync(int bookId, CreateBookNoteRequest request, CancellationToken cancellationToken);

    /// <summary>Returns null when the note doesn't exist.</summary>
    Task<BookNoteDto?> UpdateNoteAsync(int bookId, int id, UpdateBookNoteRequest request, CancellationToken cancellationToken);
}
