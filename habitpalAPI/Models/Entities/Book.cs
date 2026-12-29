using System;
using System.Collections.Generic;

namespace habitpalAPI.Models.Entities;

public partial class Book
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string Author { get; set; } = null!;

    public int LastPage { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<BookNote> BookNotes { get; set; } = new List<BookNote>();
}
