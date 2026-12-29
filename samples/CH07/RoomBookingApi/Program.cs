using Microsoft.EntityFrameworkCore;
using RoomBookingApi.Data;
using RoomBookingApi.Exceptions;
using RoomBookingApi.Services;

var builder = WebApplication.CreateBuilder(args);

string connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Nincs DefaultConnection kapcsolati szöveg.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString)
        // 6.4: az Update-Database a migrációk után meghívja, így az új adatbázis nem üres.
        .UseSeeding((context, _) =>
            SeedData.Fill((ApplicationDbContext)context)));

// 7.1: aki IRoomService-t kér, RoomService-t kap; kérésenként egyet, mint a DbContextből.
builder.Services.AddScoped<IRoomService, RoomService>();
builder.Services.AddScoped<IBookingService, BookingService>();
// 7.5: a nyitvatartás az appsettings.json-ból jön, nem a kódból.
builder.Services.Configure<BookingOptions>(
    builder.Configuration.GetSection("Booking"));
// 7.2: az élettartam cseréjével (Transient, Scoped, Singleton) változik a számláló.
builder.Services.AddScoped<CallCounter>();

// 7.3: a saját kivételeinkből itt lesz 404, 409 vagy 400.
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddControllers();
builder.Services.AddRouting(options => options.LowercaseUrls = true);

var app = builder.Build();

// Az elején áll, hogy a mögötte lévő lépések hibáit is elkapja.
app.UseExceptionHandler();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
