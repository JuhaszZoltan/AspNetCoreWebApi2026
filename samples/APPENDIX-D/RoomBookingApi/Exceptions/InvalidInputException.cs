namespace RoomBookingApi.Exceptions;

// A bemenet egyik mezője hibás: 400, a mező nevével.
public class InvalidInputException(string field, string message)
    : Exception(message)
{
    public string Field { get; } = field;
}
