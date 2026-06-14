using System;
using System.Collections.Generic;
using Job_Application_App.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Job_Application_App.Context;

public partial class MyDbContext : DbContext
{
    public MyDbContext(DbContextOptions<MyDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Jobapplication> Jobapplications { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Jobapplication>(entity =>
        {
            entity.HasKey(e => e.JobId).HasName("PRIMARY");

            entity.ToTable("jobapplications");

            entity.Property(e => e.JobId).HasColumnName("JobID");
            entity.Property(e => e.Company).HasMaxLength(100);
            entity.Property(e => e.ContactName).HasMaxLength(100);
            entity.Property(e => e.CoverLetter).HasMaxLength(1024);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.JobTitle).HasMaxLength(100);
            entity.Property(e => e.ResumeUsed).HasMaxLength(1024);
            entity.Property(e => e.SourceFound).HasMaxLength(50);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PRIMARY");

            entity.ToTable("users");

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.PasswordHash).HasMaxLength(25);
            entity.Property(e => e.Username).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
