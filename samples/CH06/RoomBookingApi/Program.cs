using Microsoft.EntityFrameworkCore;
using RoomBookingApi.Data;

var builder = WebApplication.CreateBuilder(args);

string connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Nincs DefaultConnection kapcsolati szöveg.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString)
        // 6.4: az Update-Database a migrációk után meghívja, így az új adatbázis nem üres.
        .UseSeeding((context, _) => SeedData.Fill((ApplicationDbContext)context)));

builder.Services.AddControllers();
builder.Services.AddRouting(options => options.LowercaseUrls = true);

var app = builder.Build();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
