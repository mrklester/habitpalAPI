using habitpalAPI.Models.DTOs;
using habitpalAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace habitpalAPI.Controllers;

[ApiController]
[Route("api/reading")]
public class ReadingController(IReadingService service) : ControllerBase
{
    [HttpGet("books")]
    public async Task<ActionResult<List<BookDto>>> GetBooks(CancellationToken cancellationToken) =>
        await service.GetBooksAsync(cancellationToken);

    [HttpPost("books")]
    public async Task<ActionResult<BookDto>> CreateBook(CreateBookRequest request, CancellationToken cancellationToken)
    {
        var book = await service.CreateBookAsync(request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, book);
    }

    [HttpGet("books/{bookId:int}/notes")]
    public async Task<ActionResult<List<BookNoteDto>>> GetNotes(int bookId, CancellationToken cancellationToken)
    {
        var notes = await service.GetNotesAsync(bookId, cancellationToken);
        return notes is null ? NotFound() : notes;
    }

    [HttpPost("books/{bookId:int}/notes")]
    public async Task<ActionResult<BookNoteDto>> CreateNote(int bookId, CreateBookNoteRequest request, CancellationToken cancellationToken)
    {
        var note = await service.CreateNoteAsync(bookId, request, cancellationToken);
        return note is null ? NotFound() : StatusCode(StatusCodes.Status201Created, note);
    }

    [HttpPut("books/{bookId:int}/notes/{id:int}")]
    public async Task<ActionResult<BookNoteDto>> UpdateNote(int bookId, int id, UpdateBookNoteRequest request, CancellationToken cancellationToken)
    {
        var note = await service.UpdateNoteAsync(bookId, id, request, cancellationToken);
        return note is null ? NotFound() : note;
    }
}
