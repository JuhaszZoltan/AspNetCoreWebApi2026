using Microsoft.EntityFrameworkCore;
using RoomBookingApi.Data;
using RoomBookingApi.Dtos;
using RoomBookingApi.Exceptions;
using RoomBookingApi.Models;

namespace RoomBookingApi.Services;

// 7.1 és 7.3: a termek lekérdezései és szabályai. HTTP-ről nem tud, hibánál kivételt dob.
public class RoomService(ApplicationDbContext context) : IRoomService
{
    public async Task<List<RoomV2Dto>> GetRoomsAsync(
        string? equipment, int? minCapacity)
    {
        IQueryable<Room> rooms = context.Rooms;
        if (equipment is not null)
        {
            rooms = rooms.Where(r =>
                r.Equipment.Any(e => e.Name == equipment));
        }
        if (minCapacity is not null)
        {
            rooms = rooms.Where(r => r.Capacity >= minCapacity);
        }
        return await ToDtos(rooms.OrderBy(r => r.Name)).ToListAsync();
    }

    public async Task<RoomV2Dto> GetRoomAsync(int id)
    {
        RoomV2Dto? room = await ToDtos(context.Rooms)
            .FirstOrDefaultAsync(r => r.Id == id);
        if (room is null)
        {
            throw new NotFoundException($"Nincs {id} azonosítójú terem.");
        }
        return room;
    }

    public async Task<RoomV2Dto> CreateRoomAsync(RoomInputDto input)
    {
        // Az egyedi index is megfogná, de abból 500 lenne; így érthető 409.
        if (await context.Rooms.AnyAsync(r => r.Name == input.Name))
        {
            throw new ConflictException("Ilyen nevű terem már van.");
        }
        Room room = new()
        {
            Name = input.Name,
            Floor = input.Floor,
            Capacity = input.Capacity!.Value
        };
        context.Rooms.Add(room);
        await context.SaveChangesAsync();
        return await ToDtos(context.Rooms).FirstAsync(r => r.Id == room.Id);
    }

    public async Task AddEquipmentAsync(int id, int equipmentId)
    {
        Room room = await FindRoomWithEquipmentAsync(id);
        Equipment equipment = await context.Equipment.FindAsync(equipmentId)
            ?? throw new NotFoundException(
                $"Nincs {equipmentId} azonosítójú felszerelés.");
        if (room.Equipment.Contains(equipment))
        {
            throw new ConflictException(
                "A teremben már megvan ez a felszerelés.");
        }
        room.Equipment.Add(equipment);
        await context.SaveChangesAsync();
    }

    public async Task RemoveEquipmentAsync(int id, int equipmentId)
    {
        Room room = await FindRoomWithEquipmentAsync(id);
        Equipment equipment = room.Equipment
            .FirstOrDefault(e => e.Id == equipmentId)
            ?? throw new NotFoundException(
                "A teremben nincs ilyen felszerelés.");
        room.Equipment.Remove(equipment);
        await context.SaveChangesAsync();
    }

    // Az N:M kapcsolat módosításához be kell tölteni a meglévő elemeket.
    private async Task<Room> FindRoomWithEquipmentAsync(int id)
    {
        return await context.Rooms
            .Include(r => r.Equipment)
            .FirstOrDefaultAsync(r => r.Id == id)
            ?? throw new NotFoundException($"Nincs {id} azonosítójú terem.");
    }

    // IQueryable-t ad vissza, így a hívó Where-je és OrderBy-ja is az SQL-be kerül.
    private static IQueryable<RoomV2Dto> ToDtos(IQueryable<Room> rooms) =>
        rooms.Select(r => new RoomV2Dto
        {
            Id = r.Id,
            Name = r.Name,
            Floor = r.Floor,
            Capacity = r.Capacity,
            HomeroomClass = r.HomeroomClass == null
                ? null
                : r.HomeroomClass.Name,
            HasPhoto = r.PhotoName != null,
            Equipment = r.Equipment
                .OrderBy(e => e.Name)
                .Select(e => new RoomEquipmentDto
                {
                    Id = e.Id,
                    Name = e.Name
                })
                .ToList()
        });
}
