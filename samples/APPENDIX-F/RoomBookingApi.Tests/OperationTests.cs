using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using RoomBookingApi.Dtos;

namespace RoomBookingApi.Tests;

// F.2–F.5: sebességkorlát, verziók, képfeltöltés, ETag.
public class OperationTests(RoomBookingApiFactory factory)
    : IClassFixture<RoomBookingApiFactory>
{
    private static readonly byte[] png =
        [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 1, 2, 3];

    private readonly HttpClient client = factory.CreateClientWithRole("admin");

    [Theory]
    [InlineData("/api/rooms/1", JsonValueKind.String)]
    [InlineData("/api/v1/rooms/1", JsonValueKind.String)]
    [InlineData("/api/v2/rooms/1", JsonValueKind.Object)]
    public async Task Rooms_ShapeFollowsTheVersion(string url, JsonValueKind kind)
    {
        JsonElement room = await client.GetFromJsonAsync<JsonElement>(url);

        Assert.Equal(kind, room.GetProperty("equipment")[0].ValueKind);
    }

    [Fact]
    public async Task OldVersion_AnnouncesItsEnd()
    {
        HttpResponseMessage response = await client.GetAsync("/api/v1/rooms");

        Assert.Equal("1.0", response.Headers.GetValues("api-deprecated-versions").Single());
        Assert.Equal("2.0", response.Headers.GetValues("api-supported-versions").Single());
        Assert.Equal("Tue, 31 Aug 2027 00:00:00 GMT",
            response.Headers.GetValues("Sunset").Single());
    }

    [Fact]
    public async Task UnknownVersion_ReturnsError()
    {
        HttpResponseMessage response = await client.GetAsync("/api/v3/rooms");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData("/api/v1/rooms")]
    [InlineData("/api/v2/rooms")]
    public async Task CreateRoom_LocationKeepsTheVersion(string url)
    {
        RoomInputDto input = new() { Name = $"T{Guid.NewGuid():N}"[..20], Capacity = 10 };

        HttpResponseMessage response = await client.PostAsJsonAsync(url, input);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.StartsWith(url, response.Headers.Location!.AbsolutePath);
    }

    [Fact]
    public async Task Login_SixthInAMinute_ReturnsTooManyRequests()
    {
        HttpClient strict = factory.WithWebHostBuilder(builder =>
            builder.UseSetting("Limits:LoginsPerMinute", "5")).CreateClient();
        LoginDto wrong = new() { UserName = "admin", Password = "rossz" };

        List<HttpResponseMessage> responses = [];
        for (int i = 0; i < 6; i++)
        {
            responses.Add(await strict.PostAsJsonAsync("/api/auth/login", wrong));
        }

        Assert.All(responses[..5], r =>
            Assert.Equal(HttpStatusCode.Unauthorized, r.StatusCode));
        Assert.Equal(HttpStatusCode.TooManyRequests, responses[5].StatusCode);
        Assert.InRange(responses[5].Headers.RetryAfter!.Delta!.Value.TotalSeconds, 1, 60);
    }

    [Fact]
    public async Task Photo_IsStoredAndServed()
    {
        HttpResponseMessage saved = await PutPhotoAsync(2, png, "terem.exe");
        HttpResponseMessage photo = await client.GetAsync("/api/rooms/2/photo");

        Assert.Equal(HttpStatusCode.NoContent, saved.StatusCode);
        Assert.Equal("image/png", photo.Content.Headers.ContentType?.MediaType);
        Assert.Equal(png, await photo.Content.ReadAsByteArrayAsync());
    }

    [Theory]
    [InlineData("<svg onload=\"alert(1)\"/>", "terem.png")]
    [InlineData("", "terem.jpg")]
    public async Task Photo_NotAnImage_ReturnsBadRequest(string content, string name)
    {
        HttpResponseMessage response =
            await PutPhotoAsync(3, System.Text.Encoding.UTF8.GetBytes(content), name);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UpdateBooking_ChangedMeanwhile_ReturnsPreconditionFailed()
    {
        HttpResponseMessage loaded = await client.GetAsync("/api/bookings/1");
        string etag = loaded.Headers.ETag!.Tag;
        BookingInputDto input = (await loaded.Content.ReadFromJsonAsync<BookingInputDto>())!;

        input.Title = "Az első módosítás";
        HttpResponseMessage first = await PutBookingAsync(input, etag);
        input.Title = "A lassabb kolléga módosítása";
        HttpResponseMessage second = await PutBookingAsync(input, etag);
        HttpResponseMessage without = await PutBookingAsync(input, null);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.PreconditionFailed, second.StatusCode);
        Assert.Equal(HttpStatusCode.PreconditionRequired, without.StatusCode);
        Assert.NotEqual(etag, first.Headers.ETag!.Tag);
    }

    [Fact]
    public async Task UpdateBooking_TenAtOnce_OnlyOneWins()
    {
        HttpResponseMessage loaded = await client.GetAsync("/api/bookings/2");
        string etag = loaded.Headers.ETag!.Tag;
        BookingInputDto input = (await loaded.Content.ReadFromJsonAsync<BookingInputDto>())!;

        HttpResponseMessage[] responses = await Task.WhenAll(Enumerable.Range(0, 10)
            .Select(i => PutBookingAsync(input, etag, id: 2, title: $"Módosítás {i}")));

        Assert.Single(responses, r => r.IsSuccessStatusCode);
    }

    [Fact]
    public async Task GetBooking_Unchanged_ReturnsNotModified()
    {
        HttpResponseMessage first = await client.GetAsync("/api/bookings/3");
        HttpRequestMessage request = new(HttpMethod.Get, "/api/bookings/3");
        request.Headers.IfNoneMatch.Add(first.Headers.ETag!);

        HttpResponseMessage second = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.NotModified, second.StatusCode);
        Assert.Empty(await second.Content.ReadAsByteArrayAsync());
    }

    private Task<HttpResponseMessage> PutBookingAsync(BookingInputDto input,
        string? etag, int id = 1, string? title = null)
    {
        HttpRequestMessage request = new(HttpMethod.Put, $"/api/bookings/{id}")
        {
            Content = JsonContent.Create(new BookingInputDto
            {
                RoomId = input.RoomId,
                Date = input.Date,
                StartTime = input.StartTime,
                EndTime = input.EndTime,
                Title = title ?? input.Title,
                BookedBy = input.BookedBy
            })
        };
        if (etag is not null)
        {
            request.Headers.IfMatch.Add(new EntityTagHeaderValue(etag));
        }
        return client.SendAsync(request);
    }

    private Task<HttpResponseMessage> PutPhotoAsync(int roomId, byte[] bytes, string name)
    {
        MultipartFormDataContent form = new()
        {
            { new ByteArrayContent(bytes), "file", name }
        };
        return client.PutAsync($"/api/rooms/{roomId}/photo", form);
    }
}
