using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using RoomBookingApi.Data;

// A tesztosztályok egymás után fussanak: ugyanazt az adatbázist használják.
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace RoomBookingApi.Tests;

// 9.3: az API a memóriában indul el, saját tesztadatbázissal.
public class RoomBookingApiFactory : WebApplicationFactory<Program>
{
    // A tesztek saját adatbázisa: a fejlesztői adatbázishoz nem nyúlnak.
    private const string TestConnection =
        "Server=localhost;Port=3306;Database=room_booking_tests;" +
        "User=root;Password=;CharSet=utf8mb4";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:DefaultConnection",
            TestConnection);
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        IHost host = base.CreateHost(builder);
        // Minden tesztosztály tiszta adatbázissal indul:
        // törlés, a migrációk és a kezdőadatok (UseSeeding).
        using IServiceScope scope = host.Services.CreateScope();
        ApplicationDbContext context = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();
        context.Database.EnsureDeleted();
        context.Database.Migrate();
        return host;
    }
}
