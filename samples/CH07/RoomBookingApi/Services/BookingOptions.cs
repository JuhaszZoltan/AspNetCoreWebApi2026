namespace RoomBookingApi.Services;

// Az appsettings.json "Booking" szakasza.
public class BookingOptions
{
    public TimeOnly OpeningTime { get; set; }

    public TimeOnly ClosingTime { get; set; }
}
