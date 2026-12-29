namespace RoomBookingApi.Exceptions;

public class PreconditionFailedException()
    : Exception("Közben valaki módosította. Kérd le újra az adatokat.");
