using System.Globalization;
using System.Text;
using System.Threading.RateLimiting;
using Asp.Versioning;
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
builder.Services.AddScoped<PhotoService>();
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
builder.Services.AddScoped<SessionService>();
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
            RoleClaimType = "role",
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });
builder.Services.AddAuthorization();

// F.2: sebességkorlát; a tesztek a beállításból emelik meg.
int loginsPerMinute =
    builder.Configuration.GetValue("Limits:LoginsPerMinute", 5);
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    // Bejelentkezés: IP-címenként.
    options.AddPolicy("login", context =>
        RateLimitPartition.GetFixedWindowLimiter(GetAddress(context),
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = loginsPerMinute,
                Window = TimeSpan.FromMinutes(1)
            }));
    // Minden kérés: felhasználónként, token nélkül IP-címenként.
    options.GlobalLimiter =
        PartitionedRateLimiter.Create<HttpContext, string>(context =>
            RateLimitPartition.GetTokenBucketLimiter(
                context.User.FindFirst("sub")?.Value ?? GetAddress(context),
                _ => new TokenBucketRateLimiterOptions
                {
                    TokenLimit = 100,
                    TokensPerPeriod = 10,
                    ReplenishmentPeriod = TimeSpan.FromSeconds(1)
                }));
    options.OnRejected = async (rejected, cancellationToken) =>
    {
        HttpContext context = rejected.HttpContext;
        if (rejected.Lease.TryGetMetadata(
            MetadataName.RetryAfter, out TimeSpan wait))
        {
            context.Response.Headers.RetryAfter = Math.Ceiling(
                wait.TotalSeconds).ToString(CultureInfo.InvariantCulture);
        }
        await Results.Problem(detail: "Túl sok kérés. Várj egy kicsit.",
            statusCode: StatusCodes.Status429TooManyRequests)
            .ExecuteAsync(context);
    };
});

// F.3: a két verzió ugyanabban a programban fut.
builder.Services.AddApiVersioning(options =>
{
    // A verzió nélküli, régi címek az 1-est jelentik.
    options.DefaultApiVersion = new ApiVersion(1);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
    options.Policies.Sunset(1)
        .Effective(new DateTimeOffset(2027, 8, 31, 0, 0, 0, TimeSpan.Zero));
}).AddMvc().AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'V";
    options.SubstituteApiVersionInUrl = true;
}).AddOpenApi();

// 7.3: a saját kivételeinkből itt lesz 404, 409 vagy 400.
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddControllers();
// 8.1: ezekről a címekről hívhatja a böngésző az API-t.
builder.Services.AddCors(options =>
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins("http://127.0.0.1:5500", "http://localhost:5500")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials()));
builder.Services.AddRouting(options => options.LowercaseUrls = true);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().WithDocumentPerVersion();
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
// A hitelesítés után, hogy a felhasználót is lássa.
app.UseRateLimiter();
app.UseAuthorization();

app.MapControllers();

app.Run();

static string GetAddress(HttpContext context)
{
    return context.Connection.RemoteIpAddress?.ToString() ?? "";
}
