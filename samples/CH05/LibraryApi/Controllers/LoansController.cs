using LibraryApi.Data;
using LibraryApi.Dtos;
using LibraryApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers;

// 5.3–5.4: kölcsönzés és visszahozás.
[Route("api/[controller]")]
[ApiController]
public class LoansController(ApplicationDbContext context) : ControllerBase
{
    // A szabályok számai névvel, egy helyen.
    private const int LoanDays = 21;
    private const int MaxActiveLoans = 3;

    // GET: api/loans?memberId=3&active=true&overdue=true
    [HttpGet]
    public async Task<ActionResult<List<LoanDto>>> GetLoans(
        int? memberId, bool active = false, bool overdue = false)
    {
        DateOnly today = DateOnly.FromDateTime(DateTime.Today);
        IQueryable<Loan> loans = context.Loans;
        if (memberId is not null)
        {
            loans = loans.Where(l => l.MemberId == memberId);
        }
        if (active)
        {
            loans = loans.Where(l => l.ReturnDate == null);
        }
        if (overdue)
        {
            loans = loans.Where(l => l.ReturnDate == null && l.DueDate < today);
        }
        return await ToDtos(loans)
            .OrderByDescending(l => l.LoanDate)
            .ThenBy(l => l.Id)
            .ToListAsync();
    }

    // GET: api/loans/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<LoanDto>> GetLoan(int id)
    {
        LoanDto? loan = await ToDtos(context.Loans).FirstOrDefaultAsync(l => l.Id == id);
        if (loan is null)
        {
            return NotFound();
        }
        return loan;
    }

    // POST: api/loans
    [HttpPost]
    public async Task<ActionResult<LoanDto>> CreateLoan(LoanInputDto input)
    {
        Book? book = await context.Books.FindAsync(input.BookId);
        if (book is null)
        {
            ModelState.AddModelError("BookId", "Nincs ilyen azonosítójú könyv.");
            return ValidationProblem(ModelState);
        }
        Member? member = await context.Members.FindAsync(input.MemberId);
        if (member is null)
        {
            ModelState.AddModelError("MemberId", "Nincs ilyen azonosítójú tag.");
            return ValidationProblem(ModelState);
        }

        // A kint lévő példányok: amelyiknek még nincs visszahozási dátuma.
        int bookOut = await context.Loans
            .CountAsync(l => l.BookId == book.Id && l.ReturnDate == null);
        if (bookOut >= book.Copies)
        {
            return Problem(detail: "Ebből a könyvből nincs szabad példány.",
                statusCode: StatusCodes.Status409Conflict);
        }
        int memberOut = await context.Loans
            .CountAsync(l => l.MemberId == member.Id && l.ReturnDate == null);
        if (memberOut >= MaxActiveLoans)
        {
            return Problem(detail: $"Egy tagnál egyszerre legfeljebb {MaxActiveLoans} könyv lehet.",
                statusCode: StatusCodes.Status409Conflict);
        }

        DateOnly today = DateOnly.FromDateTime(DateTime.Today);
        Loan loan = new()
        {
            BookId = book.Id,
            MemberId = member.Id,
            LoanDate = today,
            DueDate = today.AddDays(LoanDays)
        };
        context.Loans.Add(loan);
        await context.SaveChangesAsync();

        // Újraolvassuk, hogy a válaszban a könyv címe és a tag neve is ott legyen.
        LoanDto created = await ToDtos(context.Loans).FirstAsync(l => l.Id == loan.Id);
        return CreatedAtAction(nameof(GetLoan), new { id = loan.Id }, created);
    }

    // PATCH: api/loans/5/return
    [HttpPatch("{id:int}/return")]
    public async Task<IActionResult> ReturnLoan(int id)
    {
        Loan? loan = await context.Loans.FindAsync(id);
        if (loan is null)
        {
            return NotFound();
        }
        if (loan.ReturnDate is not null)
        {
            return Problem(detail: "Ezt a könyvet már visszahozták.",
                statusCode: StatusCodes.Status409Conflict);
        }
        // A visszahozás nem törlés: a kölcsönzés megmarad, csak lezárul.
        loan.ReturnDate = DateOnly.FromDateTime(DateTime.Today);
        await context.SaveChangesAsync();
        return NoContent();
    }

    private static IQueryable<LoanDto> ToDtos(IQueryable<Loan> loans)
    {
        DateOnly today = DateOnly.FromDateTime(DateTime.Today);
        return loans.Select(l => new LoanDto
        {
            Id = l.Id,
            BookId = l.BookId,
            BookTitle = l.Book.Title,
            MemberId = l.MemberId,
            MemberName = l.Member.Name,
            LoanDate = l.LoanDate,
            DueDate = l.DueDate,
            ReturnDate = l.ReturnDate,
            IsOverdue = l.ReturnDate == null && l.DueDate < today
        });
    }
}
