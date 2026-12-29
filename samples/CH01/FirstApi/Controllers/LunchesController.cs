using FirstApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace FirstApi.Controllers;

// 1.3–1.5: a heti menü. A [controller] helyére a „lunches” kerül az útvonalban.
[Route("api/[controller]")]
[ApiController]
public class LunchesController : ControllerBase
{
    private static readonly List<Lunch> lunches =
    [
        new Lunch { Day = 1, DayName = "hétfő", Soup = "gulyásleves",
            MainCourse = "rántott csirkemell, rizs", Price = 1850 },
        new Lunch { Day = 2, DayName = "kedd", Soup = "paradicsomleves",
            MainCourse = "rakott krumpli", Price = 1650 },
        new Lunch { Day = 3, DayName = "szerda", Soup = "zöldborsóleves",
            MainCourse = "bolognai spagetti", Price = 1700 },
        new Lunch { Day = 4, DayName = "csütörtök", Soup = "húsleves",
            MainCourse = "paprikás csirke, galuska", Price = 1900 },
        new Lunch { Day = 5, DayName = "péntek", Soup = "gyümölcsleves",
            MainCourse = "túrós csusza", Price = 1550 },
    ];

    // GET: api/lunches  vagy  api/lunches?maxPrice=1700
    [HttpGet]
    public ActionResult<List<Lunch>> GetLunches(int? maxPrice)
    {
        // 1.5: a paraméter elhagyható (int?), ezért a null azt jelenti: nincs szűrés.
        if (maxPrice is null)
        {
            return lunches;
        }
        if (maxPrice < 0)
        {
            // A formailag jó, de értelmetlen érték a kliens hibája: 400.
            return BadRequest("A legmagasabb ár nem lehet negatív.");
        }
        return lunches.Where(item => item.Price <= maxPrice).ToList();
    }

    // GET: api/lunches/3
    [HttpGet("{day:int}")]
    public ActionResult<Lunch> GetLunch(int day)
    {
        // 1.4: a FirstOrDefault null-t ad, ha nincs ilyen nap.
        Lunch? lunch = lunches.FirstOrDefault(item => item.Day == day);
        if (lunch is null)
        {
            return NotFound();
        }
        return lunch;
    }
}
