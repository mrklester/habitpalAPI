using System;
using System.Collections.Generic;

namespace habitpalAPI.Models.Entities;

public partial class SpiritualNote
{
    public int Id { get; set; }

    public string Category { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public byte Impact { get; set; }
}
