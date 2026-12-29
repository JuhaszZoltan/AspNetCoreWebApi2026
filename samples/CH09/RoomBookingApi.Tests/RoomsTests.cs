using System.Net;
using System.Net.Http.Json;
using RoomBookingApi.Dtos;

namespace RoomBookingApi.Tests;

// 9.1–9.3: a termek lekérdezéseinek tesztjei; az osztály tesztjei egy factoryn osztoznak.
public class RoomsTests(RoomBookingApiFactory factory)
    : IClassFixture<RoomBookingApiFactory>
{
    private readonly HttpClient client = factory.CreateClient();

    [Fact]
    public async Task GetRooms_ReturnsOk()
    {
        HttpResponseMessage response = await client.GetAsync("/api/rooms");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetRooms_ReturnsTenRoomsOrderedByName()
    {
        List<RoomDto>? rooms =
            await client.GetFromJsonAsync<List<RoomDto>>("/api/rooms");

        Assert.NotNull(rooms);
        Assert.Equal(10, rooms.Count);
        Assert.Equal("101", rooms[0].Name);
        // Az első és az utolsó elem a rendezést is ellenőrzi.
        Assert.Equal("Tornaterem", rooms[^1].Name);
    }

    [Theory]
    [InlineData(1, "Díszterem")]
    [InlineData(6, "Nyelvi labor")]
    [InlineData(7, "101")]
    public async Task GetRoom_ExistingId_ReturnsRoom(int id, string name)
    {
        RoomDto? room =
            await client.GetFromJsonAsync<RoomDto>($"/api/rooms/{id}");

        Assert.NotNull(room);
        Assert.Equal(id, room.Id);
        Assert.Equal(name, room.Name);
    }

    [Fact]
    public async Task GetRoom_UnknownId_ReturnsNotFound()
    {
        HttpResponseMessage response = await client.GetAsync("/api/rooms/99");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData("projektor", 6)]
    [InlineData("zongora", 1)]
    [InlineData("lézer", 0)]
    public async Task GetRooms_ByEquipment_ReturnsMatchingRooms(
        string equipment, int expectedCount)
    {
        List<RoomDto>? rooms = await client.GetFromJsonAsync<List<RoomDto>>(
            $"/api/rooms?equipment={equipment}");

        Assert.NotNull(rooms);
        Assert.Equal(expectedCount, rooms.Count);
        Assert.All(rooms, room => Assert.Contains(equipment, room.Equipment));
    }
}
