using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomBookingApi.Dtos;
using RoomBookingApi.Services;

namespace RoomBookingApi.Controllers;

// 6.2–7.1: a termek végpontjai.
[Route("api/[controller]")]
[ApiController]
public class RoomsController(IRoomService roomService) : ControllerBase
{
    // GET: api/rooms?equipment=projektor&minCapacity=30
    [HttpGet]
    public async Task<ActionResult<List<RoomDto>>> GetRooms(
        string? equipment, int? minCapacity)
    {
        return await roomService.GetRoomsAsync(equipment, minCapacity);
    }

    // GET: api/rooms/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<RoomDto>> GetRoom(int id)
    {
        // 7.3: a 404-et a service kivételéből az ApiExceptionHandler készíti.
        return await roomService.GetRoomAsync(id);
    }

    // POST: api/rooms
    [HttpPost]
    [Authorize(Roles = "admin")]
    public async Task<ActionResult<RoomDto>> CreateRoom(RoomInputDto input)
    {
        RoomDto created = await roomService.CreateRoomAsync(input);
        return CreatedAtAction(nameof(GetRoom),
            new { id = created.Id }, created);
    }

    // POST: api/rooms/5/equipment/2
    [HttpPost("{id:int}/equipment/{equipmentId:int}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> AddEquipment(int id, int equipmentId)
    {
        await roomService.AddEquipmentAsync(id, equipmentId);
        return NoContent();
    }

    // DELETE: api/rooms/5/equipment/2
    [HttpDelete("{id:int}/equipment/{equipmentId:int}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> RemoveEquipment(int id, int equipmentId)
    {
        await roomService.RemoveEquipmentAsync(id, equipmentId);
        return NoContent();
    }
}
