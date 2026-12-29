using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportsDayApi.Data;
using SportsDayApi.Dtos;
using SportsDayApi.Models;

namespace SportsDayApi.Controllers;

// „C” feladatsor: egy eredmény lekérdezése és felvétele (2 pont), a hibák (2).
[Route("api/[controller]")]
[ApiController]
public class ResultsController(ApplicationDbContext context) : ControllerBase
{
    // GET: api/results/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ResultDto>> GetResult(int id)
    {
        Result? result = await context.Results
            .Include(r => r.Event)
            .Include(r => r.Team)
            .FirstOrDefaultAsync(r => r.Id == id);
        if (result is null)
        {
            return NotFound();
        }
        return ToDto(result);
    }

    // POST: api/results
    [HttpPost]
    public async Task<ActionResult<ResultDto>> CreateResult(ResultInputDto input)
    {
        Event? ev = await context.Events.FindAsync(input.EventId);
        if (ev is null)
        {
            ModelState.AddModelError("EventId", "Nincs ilyen versenyszám.");
        }
        Team? team = await context.Teams.FindAsync(input.TeamId);
        if (team is null)
        {
            ModelState.AddModelError("TeamId", "Nincs ilyen osztály.");
        }
        // Mindkét hibát összegyűjtjük, a válaszban egyszerre látszanak.
        if (ev is null || team is null)
        {
            return ValidationProblem(ModelState);
        }
        // A fölösleges szóköz miatt ne kerülhessen be kétszer ugyanaz a tanuló.
        string name = input.StudentName.Trim();
        if (await context.Results.AnyAsync(r => r.EventId == ev.Id
                                             && r.StudentName == name))
        {
            return Problem(
                detail: "Ez a tanuló már szerepel ebben a versenyszámban.",
                statusCode: StatusCodes.Status409Conflict);
        }
        Result result = new()
        {
            Event = ev,
            Team = team,
            StudentName = name,
            Score = input.Score!.Value
        };
        context.Results.Add(result);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetResult), new { id = result.Id }, ToDto(result));
    }

    private static ResultDto ToDto(Result r) => new()
    {
        Id = r.Id,
        Event = r.Event.Name,
        StudentName = r.StudentName,
        ClassName = r.Team.ClassName,
        Score = r.Score,
        Unit = r.Event.Unit
    };
}
