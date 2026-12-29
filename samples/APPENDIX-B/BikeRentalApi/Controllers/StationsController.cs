using BikeRentalApi.Data;
using BikeRentalApi.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BikeRentalApi.Controllers;

// „A” feladatsor: az állomás kerékpárjai (2 pont) és az összesítés (2 pont).
[Route("api/[controller]")]
[ApiController]
public class StationsController(ApplicationDbContext context) : ControllerBase
{
    // GET: api/stations/1/bikes
    [HttpGet("{id:int}/bikes")]
    public async Task<ActionResult<List<BikeDto>>> GetStationBikes(int id)
    {
        // Nem létező állomás: 404. Kerékpár nélküli állomás: üres lista.
        if (!await context.Stations.AnyAsync(s => s.Id == id))
        {
            return NotFound();
        }
        return await context.Bikes
            .Where(b => b.StationId == id)
            .OrderBy(b => b.Code)
            .Select(b => new BikeDto
            {
                Id = b.Id,
                Code = b.Code,
                BikeType = b.BikeType,
                Station = b.Station.Name,
                HourlyPrice = b.HourlyPrice,
                IsAvailable = b.IsAvailable
            })
            .ToListAsync();
    }

    // GET: api/stations/summary
    [HttpGet("summary")]
    public async Task<ActionResult<List<StationSummaryDto>>> GetSummary()
    {
        return await context.Stations
            .OrderBy(s => s.Name)
            .Select(s => new StationSummaryDto
            {
                Id = s.Id,
                Name = s.Name,
                District = s.District,
                // Az állomásokból indulunk, nem a kerékpárokból: így a 0 kerékpáros állomás is
                // szerepel.
                BikeCount = s.Bikes.Count,
                AvailableCount = s.Bikes.Count(b => b.IsAvailable)
            })
            .ToListAsync();
    }
}
