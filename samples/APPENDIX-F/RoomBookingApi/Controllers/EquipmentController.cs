using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoomBookingApi.Data;
using RoomBookingApi.Dtos;

namespace RoomBookingApi.Controllers;

// 6.4: a felszerelések; egyetlen lekérdezéshez nem készült külön service.
[Route("api/[controller]")]
[ApiVersionNeutral]
[ApiController]
public class EquipmentController(ApplicationDbContext context) : ControllerBase
{
    // GET: api/equipment
    [HttpGet]
    public async Task<ActionResult<List<EquipmentDto>>> GetEquipment()
    {
        return await context.Equipment
            .OrderBy(e => e.Name)
            .Select(e => new EquipmentDto
            {
                Id = e.Id,
                Name = e.Name,
                RoomCount = e.Rooms.Count
            })
            .ToListAsync();
    }
}
