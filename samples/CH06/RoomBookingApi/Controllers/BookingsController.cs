using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoomBookingApi.Data;
using RoomBookingApi.Dtos;
using RoomBookingApi.Models;

namespace RoomBookingApi.Controllers;

// 6.5 és 7.4: a foglalások végpontjai.
[Route("api/[controller]")]
[ApiController]
public class BookingsController(ApplicationDbContext context) : ControllerBase
{
    // GET: api/bookings?date=2027-03-16&roomId=1
    [HttpGet]
    public async Task<ActionResult<List<BookingDto>>> GetBookings(DateOnly? date, int? roomId)
    {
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

    // GET: api/bookings/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookingDto>> GetBooking(int id)
    {
        BookingDto? booking = await ToDtos(context.Bookings).FirstOrDefaultAsync(b => b.Id == id);
        if (booking is null)
        {
            return NotFound();
        }
        return booking;
    }

    // POST: api/bookings
    [HttpPost]
    public async Task<ActionResult<BookingDto>> CreateBooking(BookingInputDto input)
    {
        if (!await context.Rooms.AnyAsync(r => r.Id == input.RoomId))
        {
            ModelState.AddModelError("RoomId", "Nincs ilyen azonosítójú terem.");
            return ValidationProblem(ModelState);
        }
        if (input.EndTime <= input.StartTime)
        {
            ModelState.AddModelError("EndTime", "A befejezés a kezdés után legyen.");
            return ValidationProblem(ModelState);
        }
        // Két időszak akkor fedi egymást, ha mindkettő a másik vége előtt kezdődik.
        bool overlaps = await context.Bookings.AnyAsync(b =>
            b.RoomId == input.RoomId
            && b.Date == input.Date
            && b.StartTime < input.EndTime
            && input.StartTime < b.EndTime);
        if (overlaps)
        {
            return Problem(detail: "A terem ebben az időszakban már foglalt.",
                statusCode: StatusCodes.Status409Conflict);
        }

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
        // Újraolvasás: a válaszhoz a terem neve is kell.
        BookingDto created = await ToDtos(context.Bookings).FirstAsync(b => b.Id == booking.Id);
        return CreatedAtAction(nameof(GetBooking), new { id = booking.Id }, created);
    }

    // DELETE: api/bookings/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteBooking(int id)
    {
        Booking? booking = await context.Bookings.FindAsync(id);
        if (booking is null)
        {
            return NotFound();
        }
        context.Bookings.Remove(booking);
        await context.SaveChangesAsync();
        return NoContent();
    }

    private static IQueryable<BookingDto> ToDtos(IQueryable<Booking> bookings) =>
        bookings.Select(b => new BookingDto
        {
            Id = b.Id,
            RoomId = b.RoomId,
            RoomName = b.Room.Name,
            Date = b.Date,
            StartTime = b.StartTime,
            EndTime = b.EndTime,
            Title = b.Title,
            BookedBy = b.BookedBy
        });
}
