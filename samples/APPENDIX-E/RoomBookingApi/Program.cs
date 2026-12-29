using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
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

JwtOptions jwt = builder.Configuration.GetSection("Jwt").Get<JwtOptions>()
    ?? throw new InvalidOperationException("Nincs Jwt szakasz.");
// D.3: hiányzó kulccsal el se induljon a program.
if (jwt.Key.Length < 32)
{
    throw new InvalidOperationException(
        "A Jwt:Key beállítás hiányzik, vagy rövidebb 32 karakternél.");
}
builder.Services.Configure<JwtOptions>(
    builder.Configuration.GetSection("Jwt"));
builder.Services.AddSingleton<TokenService>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        // A claimek neve marad: sub, name, role.
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = jwt.Issuer,
            ValidAudience = jwt.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwt.Key)),
            NameClaimType = "name",
            RoleClaimType = "role"
        };
    });
builder.Services.AddAuthorization();

// 7.3: a saját kivételeinkből itt lesz 404, 409 vagy 400.
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddControllers();
// 8.4: az API leírása a /openapi/v1.json címen.
builder.Services.AddOpenApi();
// A kliens címei az appsettings.json "Cors:Origins" tömbjéből.
string[] origins =
    builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? [];
// 8.1: ezekről a címekről hívhatja a böngésző az API-t.
builder.Services.AddCors(options =>
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins(origins)
            .AllowAnyHeader()
            .AllowAnyMethod()));
builder.Services.AddRouting(options => options.LowercaseUrls = true);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Az elején áll, hogy a mögötte lévő lépések hibáit is elkapja.
app.UseExceptionHandler();

app.UseHttpsRedirection();

// 8.2: a / címre az index.html; a UseStaticFiles előtt kell állnia.
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseCors("Frontend");

// D.3: előbb kiderül, ki vagy, utána az, hogy mit szabad.
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
