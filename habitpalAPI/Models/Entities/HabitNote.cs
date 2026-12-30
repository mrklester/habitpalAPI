using System;
using System.Collections.Generic;

namespace habitpalAPI.Models.Entities;

public partial class HabitNote
{
    public int Id { get; set; }

    public string HabitSlug { get; set; } = null!;

    public string? Category { get; set; }

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public byte Impact { get; set; }

    public DateTime CreatedAt { get; set; }
}
