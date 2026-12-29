using RoomBookingApi.Data;
using RoomBookingApi.Exceptions;
using RoomBookingApi.Models;

namespace RoomBookingApi.Services;

// F.4: a feltöltött képek mentése és visszaadása.
public record PhotoFile(string Path, string ContentType);

public class PhotoService(ApplicationDbContext context,
    IWebHostEnvironment environment)
{
    public const int MaxBytes = 2 * 1024 * 1024;

    // A wwwroot-on kívül: onnan kérdezés nélkül bárki letölthetné.
    private readonly string folder =
        Path.Combine(environment.ContentRootPath, "App_Data", "photos");

    public async Task SaveAsync(int roomId, IFormFile file)
    {
        Room room = await FindRoomAsync(roomId);
        if (file.Length > MaxBytes)
        {
            throw new InvalidInputException("File",
                "A kép legfeljebb 2 MB lehet.");
        }
        await using Stream input = file.OpenReadStream();
        string extension = await FindExtensionAsync(input)
            ?? throw new InvalidInputException("File",
                "Csak JPEG- vagy PNG-kép tölthető fel.");

        // A feltöltött fájl nevét nem használjuk, a miénk egyedi.
        string name = $"{Guid.NewGuid():N}{extension}";
        Directory.CreateDirectory(folder);
        await using (FileStream output =
            File.Create(Path.Combine(folder, name)))
        {
            await input.CopyToAsync(output);
        }
        string? oldName = room.PhotoName;
        room.PhotoName = name;
        await context.SaveChangesAsync();
        // A régi képet csak a sikeres mentés után töröljük.
        if (oldName is not null)
        {
            File.Delete(Path.Combine(folder, oldName));
        }
    }

    public async Task<PhotoFile> GetAsync(int roomId)
    {
        Room room = await FindRoomAsync(roomId);
        if (room.PhotoName is null)
        {
            throw new NotFoundException("Ehhez a teremhez nincs kép.");
        }
        return new PhotoFile(Path.Combine(folder, room.PhotoName),
            room.PhotoName.EndsWith(".png") ? "image/png" : "image/jpeg");
    }

    // A kiterjesztést és a Content-Type-ot a küldő írja, az első bájtokat
    // a fájl tartalma.
    private static async Task<string?> FindExtensionAsync(Stream input)
    {
        byte[] start = new byte[8];
        await input.ReadAtLeastAsync(start, start.Length,
            throwOnEndOfStream: false);
        input.Position = 0;
        return start switch
        {
            [0xFF, 0xD8, 0xFF, ..] => ".jpg",
            [0x89, 0x50, 0x4E, 0x47, ..] => ".png",
            _ => null
        };
    }

    private async Task<Room> FindRoomAsync(int id)
    {
        return await context.Rooms.FindAsync(id)
            ?? throw new NotFoundException($"Nincs {id} azonosítójú terem.");
    }
}
