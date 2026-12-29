namespace RoomBookingApi.Exceptions;

// A keresett elem nem létezik: 404.
public class NotFoundException(string message) : Exception(message);
