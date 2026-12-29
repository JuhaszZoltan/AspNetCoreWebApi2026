using LibraryApi.Data;
using LibraryApi.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers;

// 5.3: a tagok listája.
[Route("api/[controller]")]
[ApiController]
public class MembersController(ApplicationDbContext context) : ControllerBase
{
    // GET: api/members
    [HttpGet]
    public async Task<ActionResult<List<MemberDto>>> GetMembers()
    {
        return await context.Members
            .OrderBy(m => m.Name)
            .Select(m => new MemberDto
            {
                Id = m.Id,
                Name = m.Name,
                ClassName = m.ClassName,
                Email = m.Email,
                // Az EF Core ebből allekérdezést készít, a kölcsönzések nem töltődnek be.
                ActiveLoanCount = m.Loans.Count(l => l.ReturnDate == null)
            })
            .ToListAsync();
    }
}
