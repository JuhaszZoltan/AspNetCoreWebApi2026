using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using RoomBookingApi.Dtos;
using RoomBookingApi.Services;

namespace RoomBookingApi.Tests;

// 9.5: csak a controllert és a hibaválaszokat teszteli, adatbázis nélkül.
public class RoomsWithFakeServiceTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    // Az API az IRoomService helyett a FakeRoomService-t kapja.
    private readonly HttpClient client = factory
        .WithWebHostBuilder(builder => builder.ConfigureTestServices(
            services => services.AddScoped<IRoomService, FakeRoomService>()))
        .CreateClientWithRole("admin");

    [Fact]
    public async Task GetRooms_FakeService_ReturnsFakeRoom()
    {
        List<RoomDto>? rooms =
            await client.GetFromJsonAsync<List<RoomDto>>("/api/rooms");

        Assert.NotNull(rooms);
        Assert.Equal("Próbaterem", Assert.Single(rooms).Name);
    }

    [Fact]
    public async Task GetRoom_ServiceThrowsNotFound_ReturnsNotFoundProblem()
    {
        HttpResponseMessage response = await client.GetAsync("/api/rooms/5");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        ProblemDetails? problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal("Nincs 5 azonosítójú terem.", problem?.Detail);
    }

    [Fact]
    public async Task CreateRoom_ServiceThrowsConflict_ReturnsConflict()
    {
        RoomInputDto input = new() { Name = "Díszterem", Capacity = 50 };

        HttpResponseMessage response =
            await client.PostAsJsonAsync("/api/rooms", input);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task CreateRoom_EmptyName_ReturnsBadRequest()
    {
        // A modellellenőrzés a service hívása előtt megállítja a kérést.
        RoomInputDto input = new() { Name = "", Capacity = 50 };

        HttpResponseMessage response =
            await client.PostAsJsonAsync("/api/rooms", input);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
