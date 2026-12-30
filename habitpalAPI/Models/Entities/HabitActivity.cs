using System;
using System.Collections.Generic;

namespace habitpalAPI.Models.Entities;

public partial class HabitActivity
{
    public int Id { get; set; }

    public string HabitSlug { get; set; } = null!;

    public string ActivityType { get; set; } = null!;

    public string Description { get; set; } = null!;

    public DateOnly ActivityDate { get; set; }

    public byte Impact { get; set; }

    public DateTime CreatedAt { get; set; }
}
