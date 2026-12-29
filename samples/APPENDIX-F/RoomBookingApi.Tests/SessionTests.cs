using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RoomBookingApi.Data;
using RoomBookingApi.Dtos;

namespace RoomBookingApi.Tests;

// F.1: a frissítő token és a kijelentkezés.
public class SessionTests(RoomBookingApiFactory factory)
    : IClassFixture<RoomBookingApiFactory>
{
    private readonly HttpClient client = factory.CreateClient(new()
    {
        HandleCookies = false
    });

    [Fact]
    public async Task Login_SetsAProtectedCookie()
    {
        HttpResponseMessage response = await LoginAsync();

        string cookie = response.Headers.GetValues("Set-Cookie").Single();
        Assert.Contains("httponly", cookie);
        Assert.Contains("secure", cookie);
        Assert.Contains("samesite=strict", cookie);
        Assert.Contains("path=/api/auth", cookie);
    }

    [Fact]
    public async Task Refresh_GivesANewTokenAndANewCookie()
    {
        string first = ReadCookie(await LoginAsync());

        HttpResponseMessage response = await RefreshAsync(first);

        TokenDto? token = await response.Content.ReadFromJsonAsync<TokenDto>();
        Assert.Equal("admin", token?.UserName);
        Assert.NotEqual(first, ReadCookie(response));
    }

    // Az ellopott, de már felhasznált token a tolvajt is, a gazdáját is kizárja.
    [Fact]
    public async Task Refresh_UsedToken_EndsTheSession()
    {
        string stolen = ReadCookie(await LoginAsync());
        string current = ReadCookie(await RefreshAsync(stolen));

        HttpResponseMessage thief = await RefreshAsync(stolen);
        HttpResponseMessage owner = await RefreshAsync(current);

        Assert.Equal(HttpStatusCode.Unauthorized, thief.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, owner.StatusCode);
    }

    [Fact]
    public async Task Refresh_TenAtOnce_OnlyOneWins()
    {
        string cookie = ReadCookie(await LoginAsync());

        HttpResponseMessage[] responses = await Task.WhenAll(
            Enumerable.Range(0, 10).Select(_ => RefreshAsync(cookie)));

        Assert.InRange(responses.Count(r => r.IsSuccessStatusCode), 0, 1);
    }

    [Fact]
    public async Task Refresh_Expired_ReturnsUnauthorized()
    {
        string cookie = ReadCookie(await LoginAsync());
        await using AsyncServiceScope scope = factory.Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<ApplicationDbContext>()
            .Sessions.ExecuteUpdateAsync(set => set.SetProperty(
                s => s.ExpiresAt, DateTime.UtcNow.AddSeconds(-1)));

        HttpResponseMessage response = await RefreshAsync(cookie);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Logout_EndsTheSession()
    {
        string cookie = ReadCookie(await LoginAsync());

        await SendAsync("/api/auth/logout", cookie);
        HttpResponseMessage response = await RefreshAsync(cookie);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("masik=1")]
    [InlineData("refresh=akarmi")]
    [InlineData("refresh=3f2504e0-4f89-11d3-9a0c-0305e82c3301.ABC")]
    public async Task Refresh_Garbage_ReturnsUnauthorized(string cookie)
    {
        HttpResponseMessage response = await RefreshAsync(cookie);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private Task<HttpResponseMessage> LoginAsync()
    {
        return client.PostAsJsonAsync("/api/auth/login",
            new LoginDto { UserName = "admin", Password = "Admin123!" });
    }

    private Task<HttpResponseMessage> RefreshAsync(string cookie)
    {
        return SendAsync("/api/auth/refresh", cookie);
    }

    private Task<HttpResponseMessage> SendAsync(string url, string cookie)
    {
        HttpRequestMessage request = new(HttpMethod.Post, url);
        request.Headers.Add("Cookie", cookie);
        return client.SendAsync(request);
    }

    private static string ReadCookie(HttpResponseMessage response)
    {
        return response.Headers.GetValues("Set-Cookie").Single().Split(';')[0];
    }
}
