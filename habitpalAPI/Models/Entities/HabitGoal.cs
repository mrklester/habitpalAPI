using System;
using System.Collections.Generic;

namespace habitpalAPI.Models.Entities;

public partial class HabitGoal
{
    public string HabitSlug { get; set; } = null!;

    public string Goal { get; set; } = null!;
}
