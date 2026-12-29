using ConcertsApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
// A generált URL-ek (például a Location fejléc) kisbetűsek legyenek.
builder.Services.AddRouting(options => options.LowercaseUrls = true);
// Egyetlen tároló az alkalmazás teljes futása alatt.
builder.Services.AddSingleton<ConcertStore>();

var app = builder.Build();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
