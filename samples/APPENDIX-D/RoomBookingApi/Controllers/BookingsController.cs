using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomBookingApi.Dtos;
using RoomBookingApi.Services;

namespace RoomBookingApi.Controllers;

// 6.5 és 7.4: a foglalások végpontjai.
[Route("api/[controller]")]
[ApiController]
[Produces("application/json")]
public class BookingsController(IBookingService bookingService)
    : ControllerBase
{
    /// <summary>A foglalások időrendben.</summary>
    /// <param name="date">Csak ennek a napnak a foglalásai.</param>
    /// <param name="roomId">Csak ennek a teremnek a foglalásai.</param>
    [HttpGet]
    public async Task<ActionResult<List<BookingDto>>> GetBookings(
        DateOnly? date, int? roomId)
    {
        return await bookingService.GetBookingsAsync(date, roomId);
    }

    /// <summary>Egy foglalás.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BookingDto>> GetBooking(int id)
    {
        return await bookingService.GetBookingAsync(id);
    }

    /// <summary>Új foglalás.</summary>
    /// <remarks>Ütköző foglalásnál 409, nyitvatartáson kívül 400.</remarks>
    [HttpPost]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<BookingDto>> CreateBooking(
        BookingInputDto input)
    {
        // 7.4: a controller csak a HTTP-vel foglalkozik, a szabályok a service-ben vannak.
        BookingDto created = await bookingService.CreateBookingAsync(input);
        return CreatedAtAction(nameof(GetBooking),
            new { id = created.Id }, created);
    }

    /// <summary>A foglalás törlése.</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteBooking(int id)
    {
        await bookingService.DeleteBookingAsync(id);
        return NoContent();
    }
}
