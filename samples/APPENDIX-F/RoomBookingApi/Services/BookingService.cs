using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using RoomBookingApi.Data;
using RoomBookingApi.Dtos;
using RoomBookingApi.Exceptions;
using RoomBookingApi.Models;

namespace RoomBookingApi.Services;

// 7.4–7.5: a foglalás szabályai, napló és beállítások.
public class BookingService(
    ApplicationDbContext context,
    ILogger<BookingService> logger,
    IOptions<BookingOptions> options) : IBookingService
{
    public async Task<List<BookingDto>> GetBookingsAsync(
        DateOnly? date, int? roomId)
    {
        // A Debug szint csak akkor látszik, ha az appsettings bekapcsolja.
        logger.LogDebug("Lekérdezés: dátum {Date:yyyy-MM-dd}, terem {RoomId}",
            date, roomId);
        IQueryable<Booking> bookings = context.Bookings;
        if (date is not null)
        {
            bookings = bookings.Where(b => b.Date == date);
        }
        if (roomId is not null)
        {
            bookings = bookings.Where(b => b.RoomId == roomId);
        }
        return await ToDtos(bookings
                .OrderBy(b => b.Date)
                .ThenBy(b => b.StartTime)
                .ThenBy(b => b.Room.Name))
            .ToListAsync();
    }

    public async Task<BookingDto> GetBookingAsync(int id)
    {
        BookingDto? booking = await ToDtos(context.Bookings)
            .FirstOrDefaultAsync(b => b.Id == id);
        if (booking is null)
        {
            throw new NotFoundException($"Nincs {id} azonosítójú foglalás.");
        }
        return booking;
    }

    private async Task CheckAsync(BookingInputDto input, int? ownId = null)
    {
        // Az ellenőrzések sorrendje: előbb a bemenet hibái (400), a végén az ütközés (409).
        if (!await context.Rooms.AnyAsync(r => r.Id == input.RoomId))
        {
            throw new InvalidInputException("RoomId",
                "Nincs ilyen azonosítójú terem.");
        }
        if (input.EndTime <= input.StartTime)
        {
            throw new InvalidInputException("EndTime",
                "A befejezés a kezdés után legyen.");
        }
        // 7.5: a nyitvatartás az appsettings.json "Booking" szakaszából.
        TimeOnly opening = options.Value.OpeningTime;
        TimeOnly closing = options.Value.ClosingTime;
        if (input.StartTime < opening)
        {
            throw new InvalidInputException("StartTime",
                $"A foglalás legkorábban {opening:HH:mm}-kor kezdődhet.");
        }
        if (input.EndTime > closing)
        {
            throw new InvalidInputException("EndTime",
                $"A foglalás legkésőbb {closing:HH:mm}-kor érhet véget.");
        }
        // Két időszak akkor fedi egymást, ha mindkettő a másik vége előtt kezdődik.
        bool overlaps = await context.Bookings.AnyAsync(b =>
            b.Id != ownId
            && b.RoomId == input.RoomId
            && b.Date == input.Date
            && b.StartTime < input.EndTime
            && input.StartTime < b.EndTime);
        if (overlaps)
        {
            // A {RoomId} nem szövegbe illesztés: a napló külön mezőként tárolja.
            logger.LogWarning(
                "Ütközés: terem {RoomId}, {Date:yyyy-MM-dd} {Start:HH:mm}",
                input.RoomId, input.Date, input.StartTime);
            throw new ConflictException(
                "A terem ebben az időszakban már foglalt.");
        }
    }

    public async Task<BookingDto> CreateBookingAsync(BookingInputDto input)
    {
        await CheckAsync(input);
        Booking booking = new()
        {
            RoomId = input.RoomId!.Value,
            Date = input.Date!.Value,
            StartTime = input.StartTime!.Value,
            EndTime = input.EndTime!.Value,
            Title = input.Title,
            BookedBy = input.BookedBy
        };
        context.Bookings.Add(booking);
        await context.SaveChangesAsync();
        logger.LogInformation("Új foglalás: {BookingId}, terem {RoomId}",
            booking.Id, booking.RoomId);
        return await ToDtos(context.Bookings)
            .FirstAsync(b => b.Id == booking.Id);
    }

    public async Task<BookingDto> UpdateBookingAsync(
        int id, BookingInputDto input, string etag)
    {
        Booking booking = await context.Bookings.FindAsync(id)
            ?? throw new NotFoundException(
                $"Nincs {id} azonosítójú foglalás.");
        if (EntityTag.Create(booking.RowVersion) != etag)
        {
            throw new PreconditionFailedException();
        }
        await CheckAsync(input, ownId: id);
        booking.RoomId = input.RoomId!.Value;
        booking.Date = input.Date!.Value;
        booking.StartTime = input.StartTime!.Value;
        booking.EndTime = input.EndTime!.Value;
        booking.Title = input.Title;
        booking.BookedBy = input.BookedBy;
        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            // Az összevetés és a mentés között változott meg.
            throw new PreconditionFailedException();
        }
        return await GetBookingAsync(id);
    }

    public async Task DeleteBookingAsync(int id)
    {
        Booking booking = await context.Bookings.FindAsync(id)
            ?? throw new NotFoundException(
                $"Nincs {id} azonosítójú foglalás.");
        context.Bookings.Remove(booking);
        await context.SaveChangesAsync();
        logger.LogInformation("Foglalás törölve: {BookingId}", id);
    }

    private static IQueryable<BookingDto> ToDtos(
        IQueryable<Booking> bookings) =>
        bookings.Select(b => new BookingDto
        {
            Id = b.Id,
            RoomId = b.RoomId,
            RoomName = b.Room.Name,
            Date = b.Date,
            StartTime = b.StartTime,
            EndTime = b.EndTime,
            Title = b.Title,
            BookedBy = b.BookedBy,
            RowVersion = b.RowVersion
        });
}
