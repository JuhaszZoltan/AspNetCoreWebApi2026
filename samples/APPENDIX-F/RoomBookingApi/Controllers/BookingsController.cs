using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomBookingApi.Dtos;
using RoomBookingApi.Services;

namespace RoomBookingApi.Controllers;

// 6.5 és 7.4: a foglalások végpontjai.
[Route("api/[controller]")]
[ApiVersionNeutral]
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
    [ProducesResponseType(StatusCodes.Status304NotModified)]
    public async Task<ActionResult<BookingDto>> GetBooking(int id)
    {
        BookingDto booking = await bookingService.GetBookingAsync(id);
        string etag = EntityTag.Create(booking.RowVersion);
        Response.Headers.ETag = etag;
        if (Request.Headers.IfNoneMatch == etag)
        {
            return StatusCode(StatusCodes.Status304NotModified);
        }
        return booking;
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
        BookingDto created = await bookingService.CreateBookingAsync(input);
        return CreatedAtAction(nameof(GetBooking),
            new { id = created.Id }, created);
    }

    /// <summary>A foglalás módosítása.</summary>
    /// <param name="id">A foglalás azonosítója.</param>
    /// <param name="input">Az új adatok.</param>
    /// <param name="etag">A lekérdezéskor kapott ETag.</param>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status412PreconditionFailed)]
    [ProducesResponseType(StatusCodes.Status428PreconditionRequired)]
    public async Task<ActionResult<BookingDto>> UpdateBooking(int id,
        BookingInputDto input, [FromHeader(Name = "If-Match")] string? etag)
    {
        if (etag is null)
        {
            return Problem(
                statusCode: StatusCodes.Status428PreconditionRequired,
                detail: "Küldd el az If-Match fejlécben a kapott ETag-et.");
        }
        BookingDto updated =
            await bookingService.UpdateBookingAsync(id, input, etag);
        Response.Headers.ETag = EntityTag.Create(updated.RowVersion);
        return updated;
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
