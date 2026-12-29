using Microsoft.AspNetCore.Mvc;
using RoomBookingApi.Dtos;
using RoomBookingApi.Services;

namespace RoomBookingApi.Controllers;

// 6.5 és 7.4: a foglalások végpontjai.
[Route("api/[controller]")]
[ApiController]
public class BookingsController(IBookingService bookingService)
    : ControllerBase
{
    // GET: api/bookings?date=2027-03-16&roomId=1
    [HttpGet]
    public async Task<ActionResult<List<BookingDto>>> GetBookings(
        DateOnly? date, int? roomId)
    {
        return await bookingService.GetBookingsAsync(date, roomId);
    }

    // GET: api/bookings/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookingDto>> GetBooking(int id)
    {
        return await bookingService.GetBookingAsync(id);
    }

    // POST: api/bookings
    [HttpPost]
    public async Task<ActionResult<BookingDto>> CreateBooking(
        BookingInputDto input)
    {
        // 7.4: a controller csak a HTTP-vel foglalkozik, a szabályok a service-ben vannak.
        BookingDto created = await bookingService.CreateBookingAsync(input);
        return CreatedAtAction(nameof(GetBooking),
            new { id = created.Id }, created);
    }

    // DELETE: api/bookings/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteBooking(int id)
    {
        await bookingService.DeleteBookingAsync(id);
        return NoContent();
    }
}
