using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using RoomBookingApi.Dtos;

namespace RoomBookingApi.Tests;

// 9.4: írás tesztelése. Minden teszt más napra foglal, hogy ne zavarják egymást.
public class BookingsTests(RoomBookingApiFactory factory)
    : IClassFixture<RoomBookingApiFactory>
{
    private readonly HttpClient client = factory.CreateClientWithRole("admin");

    private static BookingInputDto NewBooking(
        string date, string start, string end) => new()
    {
        RoomId = 2,
        Date = DateOnly.Parse(date),
        StartTime = TimeOnly.Parse(start),
        EndTime = TimeOnly.Parse(end),
        Title = "Teszt",
        BookedBy = "Teszt Elek"
    };

    [Fact]
    public async Task CreateBooking_WithoutToken_ReturnsUnauthorized()
    {
        HttpClient anonymous = factory.CreateClient();
        BookingInputDto input = NewBooking("2027-04-02", "10:00", "11:00");

        HttpResponseMessage response =
            await anonymous.PostAsJsonAsync("/api/bookings", input);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task DeleteBooking_UserRole_ReturnsForbidden()
    {
        HttpClient user = factory.CreateClientWithRole("user");

        HttpResponseMessage response =
            await user.DeleteAsync("/api/bookings/1");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task CreateBooking_ValidInput_ReturnsCreatedWithLocation()
    {
        BookingInputDto input = NewBooking("2027-04-01", "10:00", "11:00");

        HttpResponseMessage response =
            await client.PostAsJsonAsync("/api/bookings", input);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        BookingDto? created =
            await response.Content.ReadFromJsonAsync<BookingDto>();
        Assert.NotNull(created);
        Assert.Equal("Könyvtár", created.RoomName);
        Assert.Equal($"/api/bookings/{created.Id}",
            response.Headers.Location?.AbsolutePath);
    }

    [Fact]
    public async Task CreateBooking_EndBeforeStart_ReturnsBadRequest()
    {
        BookingInputDto input = NewBooking("2027-04-02", "12:00", "11:00");

        HttpResponseMessage response =
            await client.PostAsJsonAsync("/api/bookings", input);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        ValidationProblemDetails? problem = await response.Content
            .ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.NotNull(problem);
        Assert.True(problem.Errors.ContainsKey("EndTime"));
    }

    [Fact]
    public async Task CreateBooking_OverlapsExisting_ReturnsConflict()
    {
        // A kezdőadatokban a Könyvtár 2027-03-15-én 14:00–16:00-ig foglalt.
        BookingInputDto input = NewBooking("2027-03-15", "15:00", "17:00");

        HttpResponseMessage response =
            await client.PostAsJsonAsync("/api/bookings", input);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        ProblemDetails? problem = await response.Content
            .ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal("A terem ebben az időszakban már foglalt.",
            problem?.Detail);
    }

    [Fact]
    public async Task DeleteBooking_Existing_ReturnsNoContentThenNotFound()
    {
        BookingInputDto input = NewBooking("2027-04-03", "10:00", "11:00");
        HttpResponseMessage created =
            await client.PostAsJsonAsync("/api/bookings", input);
        // A Location címét hívjuk vissza: így az is kiderül, hogy a fejléc jó helyre mutat.
        Uri location = created.Headers.Location!;

        HttpResponseMessage deleted = await client.DeleteAsync(location);
        HttpResponseMessage afterDelete = await client.GetAsync(location);

        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, afterDelete.StatusCode);
    }
}
