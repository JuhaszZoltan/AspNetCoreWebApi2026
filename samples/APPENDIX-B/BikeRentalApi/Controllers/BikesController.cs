using BikeRentalApi.Data;
using BikeRentalApi.Dtos;
using BikeRentalApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BikeRentalApi.Controllers;

// „A” feladatsor: GET /api/bikes (2 pont), a szűrések (2), GET /api/bikes/{id} (1), POST (2 + 1
// + 1).
[Route("api/[controller]")]
[ApiController]
public class BikesController(ApplicationDbContext context) : ControllerBase
{
    // GET: api/bikes?type=elektromos&available=true
    [HttpGet]
    public async Task<ActionResult<List<BikeDto>>> GetBikes(
        string? type, bool? available)
    {
        IQueryable<Bike> bikes = context.Bikes.Include(b => b.Station);
        // A két szűrő egymástól függetlenül működik, külön és együtt is.
        if (type is not null)
        {
            bikes = bikes.Where(b => b.BikeType == type);
        }
        if (available is not null)
        {
            bikes = bikes.Where(b => b.IsAvailable == available);
        }
        return await bikes.OrderBy(b => b.Code)
            .Select(b => ToDto(b))
            .ToListAsync();
    }

    // GET: api/bikes/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<BikeDto>> GetBike(int id)
    {
        Bike? bike = await context.Bikes.Include(b => b.Station)
            .FirstOrDefaultAsync(b => b.Id == id);
        if (bike is null)
        {
            return NotFound();
        }
        return ToDto(bike);
    }

    // POST: api/bikes
    [HttpPost]
    public async Task<ActionResult<BikeDto>> CreateBike(BikeInputDto input)
    {
        Station? station = await context.Stations.FindAsync(input.StationId);
        // A nem létező állomás a bemenet hibája: 400, a mező nevével.
        if (station is null)
        {
            ModelState.AddModelError("StationId", "Nincs ilyen állomás.");
            return ValidationProblem(ModelState);
        }
        // A foglalt kód ütközés a meglévő adatokkal: 409.
        if (await context.Bikes.AnyAsync(b => b.Code == input.Code))
        {
            return Problem(detail: "Ilyen kódú kerékpár már van.",
                statusCode: StatusCodes.Status409Conflict);
        }
        Bike bike = new()
        {
            Code = input.Code,
            BikeType = input.BikeType,
            Station = station,
            HourlyPrice = input.HourlyPrice!.Value,
            // A feladat kérése: az új kerékpár szabad.
            IsAvailable = true
        };
        context.Bikes.Add(bike);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetBike), new { id = bike.Id }, ToDto(bike));
    }

    private static BikeDto ToDto(Bike b) => new()
    {
        Id = b.Id,
        Code = b.Code,
        BikeType = b.BikeType,
        Station = b.Station.Name,
        HourlyPrice = b.HourlyPrice,
        IsAvailable = b.IsAvailable
    };
}
