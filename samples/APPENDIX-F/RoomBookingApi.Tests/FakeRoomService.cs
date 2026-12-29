using RoomBookingApi.Dtos;
using RoomBookingApi.Exceptions;
using RoomBookingApi.Services;

namespace RoomBookingApi.Tests;

// Hamis service: adatbázis nélkül, mindig ugyanazt válaszolja.
public class FakeRoomService : IRoomService
{
    public Task<List<RoomV2Dto>> GetRoomsAsync(
        string? equipment, int? minCapacity)
    {
        List<RoomV2Dto> rooms = new()
        {
            new() { Id = 1, Name = "Próbaterem", Floor = 0, Capacity = 10 }
        };
        return Task.FromResult(rooms);
    }

    public Task<RoomV2Dto> GetRoomAsync(int id)
    {
        throw new NotFoundException($"Nincs {id} azonosítójú terem.");
    }

    public Task<RoomV2Dto> CreateRoomAsync(RoomInputDto input)
    {
        throw new ConflictException("Ilyen nevű terem már van.");
    }

    public Task AddEquipmentAsync(int id, int equipmentId)
    {
        throw new NotImplementedException();
    }

    public Task RemoveEquipmentAsync(int id, int equipmentId)
    {
        throw new NotImplementedException();
    }
}
