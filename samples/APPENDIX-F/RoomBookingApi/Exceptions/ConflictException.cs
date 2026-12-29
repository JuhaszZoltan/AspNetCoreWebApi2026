namespace RoomBookingApi.Exceptions;

// A kérés ütközik egy szabállyal vagy a meglévő adatokkal: 409.
public class ConflictException(string message) : Exception(message);
