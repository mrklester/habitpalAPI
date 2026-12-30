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

    public virtual DbSet<BasketballActivity> BasketballActivities { get; set; }

    public virtual DbSet<Book> Books { get; set; }

    public virtual DbSet<BookNote> BookNotes { get; set; }

    public virtual DbSet<HabitActivity> HabitActivities { get; set; }

    public virtual DbSet<HabitGoal> HabitGoals { get; set; }

    public virtual DbSet<HabitNote> HabitNotes { get; set; }

    public virtual DbSet<ModelingActivity> ModelingActivities { get; set; }

    public virtual DbSet<SpiritualNote> SpiritualNotes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AiHabitNote>(entity =>
        {
            entity.Property(e => e.CreatedAt)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_AiHabitNotes_CreatedAt");
            entity.Property(e => e.Title).HasMaxLength(200);
        });

        modelBuilder.Entity<BasketballActivity>(entity =>
        {
            entity.Property(e => e.ActivityType).HasMaxLength(50);
            entity.Property(e => e.CreatedAt)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_BasketballActivities_CreatedAt");
            entity.Property(e => e.Description).HasMaxLength(200);
        });

        modelBuilder.Entity<Book>(entity =>
        {
            entity.Property(e => e.Author).HasMaxLength(100);
            entity.Property(e => e.CreatedAt)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_Books_CreatedAt");
            entity.Property(e => e.Title).HasMaxLength(200);
        });

        modelBuilder.Entity<BookNote>(entity =>
        {
            entity.HasIndex(e => e.BookId, "IX_BookNotes_BookId");

            entity.Property(e => e.CreatedAt)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_BookNotes_CreatedAt");
            entity.Property(e => e.Title).HasMaxLength(200);

            entity.HasOne(d => d.Book).WithMany(p => p.BookNotes)
                .HasForeignKey(d => d.BookId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BookNotes_Books");
        });

        modelBuilder.Entity<HabitActivity>(entity =>
        {
            entity.HasIndex(e => e.HabitSlug, "IX_HabitActivities_HabitSlug");

            entity.Property(e => e.ActivityType).HasMaxLength(50);
            entity.Property(e => e.CreatedAt)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_HabitActivities_CreatedAt");
            entity.Property(e => e.Description).HasMaxLength(200);
            entity.Property(e => e.HabitSlug).HasMaxLength(50);
        });

        modelBuilder.Entity<HabitGoal>(entity =>
        {
            entity.HasKey(e => e.HabitSlug);

            entity.Property(e => e.HabitSlug).HasMaxLength(50);
            entity.Property(e => e.Goal).HasMaxLength(200);
        });

        modelBuilder.Entity<HabitNote>(entity =>
        {
            entity.HasIndex(e => e.HabitSlug, "IX_HabitNotes_HabitSlug");

            entity.Property(e => e.Category).HasMaxLength(50);
            entity.Property(e => e.CreatedAt)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_HabitNotes_CreatedAt");
            entity.Property(e => e.HabitSlug).HasMaxLength(50);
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

        modelBuilder.Entity<SpiritualNote>(entity =>
        {
            entity.Property(e => e.Category).HasMaxLength(50);
            entity.Property(e => e.CreatedAt)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_SpiritualNotes_CreatedAt");
            entity.Property(e => e.Title).HasMaxLength(200);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
