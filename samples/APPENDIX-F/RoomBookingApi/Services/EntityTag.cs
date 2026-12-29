namespace RoomBookingApi.Services;

// F.5: a sor verziójából készült ETag; bármelyik mező módosítása után más lesz.
public static class EntityTag
{
    // Az idézőjel is az ETag része.
    public static string Create(byte[] rowVersion)
    {
        return $"\"{Convert.ToBase64String(rowVersion)}\"";
    }
}
