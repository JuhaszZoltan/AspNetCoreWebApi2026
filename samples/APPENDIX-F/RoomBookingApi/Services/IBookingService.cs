using RoomBookingApi.Dtos;

namespace RoomBookingApi.Services;

// 7.4: a foglalások service-ének szerződése.
public interface IBookingService
{
    Task<List<BookingDto>> GetBookingsAsync(DateOnly? date, int? roomId);

    Task<BookingDto> GetBookingAsync(int id);

    Task<BookingDto> CreateBookingAsync(BookingInputDto input);

    Task<BookingDto> UpdateBookingAsync(
        int id, BookingInputDto input, string etag);

    Task DeleteBookingAsync(int id);
}
