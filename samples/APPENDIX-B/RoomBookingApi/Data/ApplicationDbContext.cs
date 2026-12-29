using Microsoft.EntityFrameworkCore;
using RoomBookingApi.Models;

namespace RoomBookingApi.Data;

// 6.2–6.3: itt a C#-osztályok a kiindulópont, az adatbázis ezekből készül.
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : DbContext(options)
{
    public DbSet<Room> Rooms { get; set; }

    public DbSet<Booking> Bookings { get; set; }

    public DbSet<Equipment> Equipment { get; set; }

    public DbSet<SchoolClass> SchoolClasses { get; set; }

    protected override void ConfigureConventions(
        ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateOnly>()
            .HaveConversion<DateOnlyConverter>().HaveColumnType("date");
        configurationBuilder.Properties<TimeOnly>()
            .HaveConversion<TimeOnlyConverter>().HaveColumnType("time");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Booking>(entity =>
        {
            entity.ToTable(t => t.HasCheckConstraint(
                // Az adatbázis is őrzi a szabályt, nem csak az API.
                "CK_Bookings_EndAfterStart", "EndTime > StartTime"));
            entity.HasOne(b => b.Room)
                .WithMany(r => r.Bookings)
                // Foglalt termet ne lehessen a foglalásaival együtt, észrevétlenül törölni.
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
