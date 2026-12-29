using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportsDayApi.Data;
using SportsDayApi.Dtos;

namespace SportsDayApi.Controllers;

// „C” feladatsor: egy osztály eredményei (2 pont).
[Route("api/[controller]")]
[ApiController]
public class TeamsController(ApplicationDbContext context) : ControllerBase
{
    // GET: api/teams/1/results
    [HttpGet("{id:int}/results")]
    public async Task<ActionResult<List<ResultDto>>> GetTeamResults(int id)
    {
        // Nem létező osztály: 404. Eredmény nélküli osztály: üres lista.
        if (!await context.Teams.AnyAsync(t => t.Id == id))
        {
            return NotFound();
        }
        return await context.Results
            .Where(r => r.TeamId == id)
            .OrderBy(r => r.Event.Name).ThenBy(r => r.StudentName)
            .Select(r => new ResultDto
            {
                Id = r.Id,
                Event = r.Event.Name,
                StudentName = r.StudentName,
                ClassName = r.Team.ClassName,
                Score = r.Score,
                Unit = r.Event.Unit
            })
            .ToListAsync();
    }
}
