using ConcertsMinimalApi.Endpoints;
using ConcertsMinimalApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<ConcertStore>();
// C.1: a Minimal API-nál az attribútumok ellenőrzését külön be kell kapcsolni.
builder.Services.AddValidation();
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseHttpsRedirection();

app.MapConcertEndpoints();

app.Run();
