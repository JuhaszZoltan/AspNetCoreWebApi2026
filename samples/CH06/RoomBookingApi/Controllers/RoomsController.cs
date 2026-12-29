using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoomBookingApi.Data;
using RoomBookingApi.Dtos;
using RoomBookingApi.Models;

namespace RoomBookingApi.Controllers;

// 6.2–7.1: a termek végpontjai.
[Route("api/[controller]")]
[ApiController]
public class RoomsController(ApplicationDbContext context) : ControllerBase
{
    // GET: api/rooms?equipment=projektor&minCapacity=30
    [HttpGet]
    public async Task<ActionResult<List<RoomDto>>> GetRooms(string? equipment, int? minCapacity)
    {
        // A két szűrő egymástól függetlenül elhagyható.
        IQueryable<Room> rooms = context.Rooms;
        if (equipment is not null)
        {
            rooms = rooms.Where(r => r.Equipment.Any(e => e.Name == equipment));
        }
        if (minCapacity is not null)
        {
            rooms = rooms.Where(r => r.Capacity >= minCapacity);
        }
        return await ToDtos(rooms.OrderBy(r => r.Name)).ToListAsync();
    }

    // GET: api/rooms/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<RoomDto>> GetRoom(int id)
    {
        RoomDto? room = await ToDtos(context.Rooms).FirstOrDefaultAsync(r => r.Id == id);
        if (room is null)
        {
            return NotFound();
        }
        return room;
    }

    // POST: api/rooms
    [HttpPost]
    public async Task<ActionResult<RoomDto>> CreateRoom(RoomInputDto input)
    {
        // Az egyedi index is megfogná, de abból 500 lenne; így érthető 409.
        if (await context.Rooms.AnyAsync(r => r.Name == input.Name))
        {
            return Problem(detail: "Ilyen nevű terem már van.",
                statusCode: StatusCodes.Status409Conflict);
        }
        Room room = new()
        {
            Name = input.Name,
            Floor = input.Floor,
            Capacity = input.Capacity!.Value
        };
        context.Rooms.Add(room);
        await context.SaveChangesAsync();
        RoomDto created = await ToDtos(context.Rooms).FirstAsync(r => r.Id == room.Id);
        return CreatedAtAction(nameof(GetRoom), new { id = room.Id }, created);
    }

    // POST: api/rooms/5/equipment/2
    [HttpPost("{id:int}/equipment/{equipmentId:int}")]
    public async Task<IActionResult> AddEquipment(int id, int equipmentId)
    {
        Room? room = await context.Rooms
            // Az N:M kapcsolat módosításához be kell tölteni a meglévő elemeket.
            .Include(r => r.Equipment)
            .FirstOrDefaultAsync(r => r.Id == id);
        Equipment? equipment = await context.Equipment.FindAsync(equipmentId);
        if (room is null || equipment is null)
        {
            return NotFound();
        }
        if (room.Equipment.Contains(equipment))
        {
            return Problem(detail: "A teremben már megvan ez a felszerelés.",
                statusCode: StatusCodes.Status409Conflict);
        }
        room.Equipment.Add(equipment);
        await context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/rooms/5/equipment/2
    [HttpDelete("{id:int}/equipment/{equipmentId:int}")]
    public async Task<IActionResult> RemoveEquipment(int id, int equipmentId)
    {
        Room? room = await context.Rooms
            .Include(r => r.Equipment)
            .FirstOrDefaultAsync(r => r.Id == id);
        Equipment? equipment = room?.Equipment.FirstOrDefault(e => e.Id == equipmentId);
        if (room is null || equipment is null)
        {
            return NotFound();
        }
        room.Equipment.Remove(equipment);
        await context.SaveChangesAsync();
        return NoContent();
    }

    // IQueryable-t ad vissza, így a hívó Where-je és OrderBy-ja is az SQL-be kerül.
    private static IQueryable<RoomDto> ToDtos(IQueryable<Room> rooms) =>
        rooms.Select(r => new RoomDto
        {
            Id = r.Id,
            Name = r.Name,
            Floor = r.Floor,
            Capacity = r.Capacity,
            HomeroomClass = r.HomeroomClass == null ? null : r.HomeroomClass.Name,
            Equipment = r.Equipment.OrderBy(e => e.Name).Select(e => e.Name).ToList()
        });
}
