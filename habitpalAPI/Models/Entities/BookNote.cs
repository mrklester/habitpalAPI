using System;
using System.Collections.Generic;

namespace habitpalAPI.Models.Entities;

public partial class BookNote
{
    public int Id { get; set; }

    public int BookId { get; set; }

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public byte Impact { get; set; }

    public virtual Book Book { get; set; } = null!;
}
