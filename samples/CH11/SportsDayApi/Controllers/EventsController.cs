using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportsDayApi.Data;
using SportsDayApi.Dtos;
using SportsDayApi.Models;

namespace SportsDayApi.Controllers;

// „C” feladatsor: a versenyszámok (2 pont) és a rangsor: irány (2), helyezések (2), üres lista
// és 404 (1).
[Route("api/[controller]")]
[ApiController]
public class EventsController(ApplicationDbContext context) : ControllerBase
{
    // GET: api/events
    [HttpGet]
    public async Task<ActionResult<List<EventDto>>> GetEvents()
    {
        return await context.Events
            .OrderBy(e => e.Name)
            .Select(e => new EventDto
            {
                Id = e.Id,
                Name = e.Name,
                Unit = e.Unit,
                HigherIsBetter = e.HigherIsBetter,
                ResultCount = e.Results.Count
            })
            .ToListAsync();
    }

    // GET: api/events/1/results
    [HttpGet("{id:int}/results")]
    public async Task<ActionResult<List<RankingDto>>> GetRanking(int id)
    {
        Event? ev = await context.Events.FindAsync(id);
        if (ev is null)
        {
            return NotFound();
        }
        IQueryable<Result> results = context.Results
            .Include(r => r.Team)
            .Where(r => r.EventId == id);
        // A versenyszám dönti el, melyik eredmény a jobb.
        results = ev.HigherIsBetter
            ? results.OrderByDescending(r => r.Score).ThenBy(r => r.StudentName)
            : results.OrderBy(r => r.Score).ThenBy(r => r.StudentName);
        List<Result> ordered = await results.ToListAsync();

        List<RankingDto> ranking = new();
        int place = 0;
        for (int i = 0; i < ordered.Count; i++)
        {
            // Holtversenyben azonos a helyezés, a következő kimarad.
            if (i == 0 || ordered[i].Score != ordered[i - 1].Score)
            {
                place = i + 1;
            }
            ranking.Add(new RankingDto
            {
                Place = place,
                StudentName = ordered[i].StudentName,
                ClassName = ordered[i].Team.ClassName,
                Score = ordered[i].Score
            });
        }
        return ranking;
    }
}
