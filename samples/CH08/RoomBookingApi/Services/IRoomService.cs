using RoomBookingApi.Dtos;

namespace RoomBookingApi.Services;

// 7.1: a szerződés: a controller és a tesztek hamis service-e (9.5) is ezt ismeri.
public interface IRoomService
{
    Task<List<RoomDto>> GetRoomsAsync(string? equipment, int? minCapacity);

    Task<RoomDto> GetRoomAsync(int id);

    Task<RoomDto> CreateRoomAsync(RoomInputDto input);

    Task AddEquipmentAsync(int id, int equipmentId);

    Task RemoveEquipmentAsync(int id, int equipmentId);
}
