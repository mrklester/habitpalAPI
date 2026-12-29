using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using habitpalAPI.Models.Entities;

namespace habitpalAPI.Data;

public partial class HabitPalDbContext : DbContext
{
    public HabitPalDbContext(DbContextOptions<HabitPalDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AiHabitNote> AiHabitNotes { get; set; }

    public virtual DbSet<ModelingActivity> ModelingActivities { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AiHabitNote>(entity =>
        {
            entity.Property(e => e.CreatedAt)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_AiHabitNotes_CreatedAt");
            entity.Property(e => e.Title).HasMaxLength(200);
        });

        modelBuilder.Entity<ModelingActivity>(entity =>
        {
            entity.Property(e => e.ActivityType).HasMaxLength(50);
            entity.Property(e => e.CreatedAt)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_ModelingActivities_CreatedAt");
            entity.Property(e => e.Description).HasMaxLength(200);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
