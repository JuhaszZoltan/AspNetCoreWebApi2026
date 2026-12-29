using System.Net.Http.Headers;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using RoomBookingApi.Dtos;
using RoomBookingApi.Models;
using RoomBookingApi.Services;

namespace RoomBookingApi.Tests;

// D.7: bejelentkezett kliens a tesztekhez.
public static class TestTokens
{
    // A kliens minden kérése egy ilyen szerepkörű felhasználó tokenjét viszi.
    // A tokent az API saját TokenService-e készíti, bejelentkezés nélkül.
    public static HttpClient CreateClientWithRole(
        this WebApplicationFactory<Program> factory, string role)
    {
        HttpClient client = factory.CreateClient();
        TokenDto token = factory.Services
            .GetRequiredService<TokenService>()
            .CreateToken(new AppUser { Id = 1, UserName = "teszt",
                Role = role });
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token.Token);
        return client;
    }
}
