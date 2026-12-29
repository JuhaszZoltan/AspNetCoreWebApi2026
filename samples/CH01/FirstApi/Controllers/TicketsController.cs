using FirstApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace FirstApi.Controllers;

// 1.6: mozijegy-kalkulátor, minden adat a query stringből jön.
[Route("api/[controller]")]
[ApiController]
public class TicketsController : ControllerBase
{
    private const int RegularPrice = 2600;
    private const int CinemaDayPrice = 1900;
    private const int Surcharge3D = 600;

    // GET: api/tickets/price?age=17&weekday=3&is3D=true
    [HttpGet("price")]
    public ActionResult<TicketPrice> GetPrice(int age, int weekday, bool is3D = false)
    {
        // Előbb az ellenőrzések, aztán a számolás: a lenti kód már csak jó adattal fut.
        if (age < 0 || age > 120)
        {
            return BadRequest("Az életkor 0 és 120 között lehet.");
        }
        if (weekday < 1 || weekday > 7)
        {
            return BadRequest("A nap 1 (hétfő) és 7 (vasárnap) között lehet.");
        }

        int basePrice = weekday == 3 ? CinemaDayPrice : RegularPrice;
        if (is3D)
        {
            basePrice += Surcharge3D;
        }

        // A kedvezmények sorrendje számít: az első igaz ág nyer.
        int discount = 0;
        if (age < 14)
        {
            discount = 30;
        }
        else if (age <= 23)
        {
            discount = 20;
        }
        else if (age >= 65)
        {
            discount = 40;
        }

        return new TicketPrice
        {
            Age = age,
            Weekday = weekday,
            Is3D = is3D,
            BasePrice = basePrice,
            DiscountPercent = discount,
            // Előbb a szorzás, aztán az osztás: egész számoknál fordítva 0 lenne a szorzó.
            FinalPrice = basePrice * (100 - discount) / 100
        };
    }
}
