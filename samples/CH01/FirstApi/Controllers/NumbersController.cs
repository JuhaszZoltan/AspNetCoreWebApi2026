using Microsoft.AspNetCore.Mvc;

namespace FirstApi.Controllers;

// A „Mit ad vissza?” feladatok végpontjai az 1. fejezet végén.
[Route("api/[controller]")]
[ApiController]
public class NumbersController : ControllerBase
{
    // A static lista a kérések között is megmarad: a controller minden kéréshez új példány.
    private static readonly List<int> numbers = [4, 8, 15, 16, 23, 42];

    [HttpGet]
    public List<int> GetAll()
    {
        return numbers;
    }

    [HttpGet("{index:int}")]
    public ActionResult<int> GetAt(int index)
    {
        // Hibás indexre 404: a kivételből 500 lenne, pedig a kérés a hibás.
        if (index < 0 || index >= numbers.Count)
        {
            return NotFound();
        }
        return numbers[index];
    }

    [HttpGet("sum")]
    public int GetSum(int from = 0)
    {
        return numbers.Where(n => n >= from).Sum();
    }
}
