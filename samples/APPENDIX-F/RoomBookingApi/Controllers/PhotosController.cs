using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomBookingApi.Services;

namespace RoomBookingApi.Controllers;

// F.4: a terem képe; két verzió miatt sem kell belőle kettő.
[Route("api/rooms/{roomId:int}/photo")]
[ApiVersionNeutral]
[ApiController]
public class PhotosController(PhotoService photos) : ControllerBase
{
    // PUT: api/rooms/5/photo (multipart/form-data, a mező neve: file)
    [HttpPut]
    [Authorize(Roles = "admin")]
    // A szerver már a feltöltés közben megszakítja a túl nagy kérést.
    [RequestSizeLimit(PhotoService.MaxBytes + 10_000)]
    public async Task<IActionResult> PutPhoto(int roomId, IFormFile file)
    {
        await photos.SaveAsync(roomId, file);
        return NoContent();
    }

    // GET: api/rooms/5/photo
    [HttpGet]
    public async Task<IActionResult> GetPhoto(int roomId)
    {
        PhotoFile photo = await photos.GetAsync(roomId);
        return PhysicalFile(photo.Path, photo.ContentType);
    }
}
