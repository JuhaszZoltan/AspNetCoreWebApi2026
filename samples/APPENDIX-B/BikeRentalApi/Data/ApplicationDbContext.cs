using System;
using System.Collections.Generic;
using BikeRentalApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BikeRentalApi.Data;

// 11.2: a Scaffold-DbContext generálta az adatbázisból.
public partial class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Bike> Bikes { get; set; }

    public virtual DbSet<Station> Stations { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Bike>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.HasOne(d => d.Station).WithMany(p => p.Bikes)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Bikes_Stations");
        });

        modelBuilder.Entity<Station>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
