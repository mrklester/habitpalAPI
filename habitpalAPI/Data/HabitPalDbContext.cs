using Microsoft.EntityFrameworkCore;

namespace habitpalAPI.Data;

public class HabitPalDbContext(DbContextOptions<HabitPalDbContext> options) : DbContext(options)
{
}
