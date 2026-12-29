namespace RoomBookingApi.Services;

// 7.2: megszámolja, hányszor hívták ezt a példányt.
public class CallCounter
{
    private int count;

    public int Next()
    {
        // Singletonként több kérés egyszerre hívhatja; a count++ ilyenkor elveszíthet egyet.
        return Interlocked.Increment(ref count);
    }
}
