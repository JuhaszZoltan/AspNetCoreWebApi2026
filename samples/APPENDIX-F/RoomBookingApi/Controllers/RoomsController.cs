using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoomBookingApi.Dtos;
using RoomBookingApi.Services;

namespace RoomBookingApi.Controllers;

// 6.2–7.1: a termek végpontjai.
[Route("api/[controller]", Order = 1)]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion(1, Deprecated = true)]
[ApiVersion(2)]
[ApiController]
public class RoomsController(IRoomService roomService) : ControllerBase
{
    // GET: api/v1/rooms?equipment=projektor&minCapacity=30
    [HttpGet]
    [MapToApiVersion(1)]
    public async Task<ActionResult<List<RoomDto>>> GetRoomsV1(
        string? equipment, int? minCapacity)
    {
        List<RoomV2Dto> rooms =
            await roomService.GetRoomsAsync(equipment, minCapacity);
        // F.3: a régi alak az újból készül, a logika egy példányban van.
        return rooms.Select(RoomDto.From).ToList();
    }

    // GET: api/v2/rooms?equipment=projektor&minCapacity=30
    [HttpGet]
    [MapToApiVersion(2)]
    public async Task<ActionResult<List<RoomV2Dto>>> GetRooms(
        string? equipment, int? minCapacity)
    {
        return await roomService.GetRoomsAsync(equipment, minCapacity);
    }

    // GET: api/v1/rooms/5
    [HttpGet("{id:int}")]
    [MapToApiVersion(1)]
    public async Task<ActionResult<RoomDto>> GetRoomV1(int id)
    {
        return RoomDto.From(await roomService.GetRoomAsync(id));
    }

    // GET: api/v2/rooms/5
    [HttpGet("{id:int}")]
    [MapToApiVersion(2)]
    public async Task<ActionResult<RoomV2Dto>> GetRoom(int id)
    {
        return await roomService.GetRoomAsync(id);
    }

    // POST: api/v1/rooms
    [HttpPost]
    [MapToApiVersion(1)]
    [Authorize(Roles = "admin")]
    public async Task<ActionResult<RoomDto>> CreateRoomV1(RoomInputDto input)
    {
        RoomV2Dto created = await roomService.CreateRoomAsync(input);
        return CreatedAtAction(nameof(GetRoomV1),
            new { id = created.Id }, RoomDto.From(created));
    }

    // POST: api/v2/rooms
    [HttpPost]
    [MapToApiVersion(2)]
    [Authorize(Roles = "admin")]
    public async Task<ActionResult<RoomV2Dto>> CreateRoom(RoomInputDto input)
    {
        RoomV2Dto created = await roomService.CreateRoomAsync(input);
        return CreatedAtAction(nameof(GetRoom),
            new { id = created.Id }, created);
    }

    // POST: api/rooms/5/equipment/2 (mindkét verzióban ugyanaz)
    [HttpPost("{id:int}/equipment/{equipmentId:int}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> AddEquipment(int id, int equipmentId)
    {
        await roomService.AddEquipmentAsync(id, equipmentId);
        return NoContent();
    }

    // DELETE: api/rooms/5/equipment/2 (mindkét verzióban ugyanaz)
    [HttpDelete("{id:int}/equipment/{equipmentId:int}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> RemoveEquipment(int id, int equipmentId)
    {
        await roomService.RemoveEquipmentAsync(id, equipmentId);
        return NoContent();
    }
}
