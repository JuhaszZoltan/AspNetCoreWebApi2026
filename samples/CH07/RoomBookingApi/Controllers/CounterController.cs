using Microsoft.AspNetCore.Mvc;
using RoomBookingApi.Services;

namespace RoomBookingApi.Controllers;

// 7.2: kísérlet az élettartamokkal; a kész programból a 8. fejezettől hiányzik.
[Route("api/[controller]")]
[ApiController]
public class CounterController(CallCounter first, CallCounter second)
    : ControllerBase
{
    // GET: api/counter
    [HttpGet]
    public IActionResult GetCounts()
    {
        // Transientnél 1 és 1, Scopednál 1 és 2, Singletonnál kérésről kérésre nő.
        return Ok(new { First = first.Next(), Second = second.Next() });
    }
}
