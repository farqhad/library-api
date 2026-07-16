using Library.Api.Data;
using Library.Api.Dtos;
using Library.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Library.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LoansController : ControllerBase
{
    private readonly LibraryDbContext _context;
    private readonly LoanService _loanService;

    public LoansController(LibraryDbContext context, LoanService loanService)
    {
        _context = context;
        _loanService = loanService;
    }

    [HttpGet]
    public async Task<ActionResult<List<LoanDto>>> GetAll(
        [FromQuery] int? bookId,
        [FromQuery] int? readerId,
        [FromQuery] bool? onlyActive)
    {
        var query = _context.Loans.AsNoTracking();

        if (bookId is not null)
            query = query.Where(l => l.BookId == bookId);

        if (readerId is not null)
            query = query.Where(l => l.ReaderId == readerId);

        if (onlyActive == true)
            query = query.Where(l => !l.IsReturned);

        return await query
            .OrderByDescending(l => l.LoanDate)
            .Select(l => new LoanDto
            {
                Id = l.Id,
                BookId = l.BookId,
                BookTitle = l.Book.Title,
                ReaderId = l.ReaderId,
                ReaderName = l.Reader.FirstName + " " + l.Reader.LastName,
                LoanDate = l.LoanDate,
                ReturnDate = l.ReturnDate,
                IsReturned = l.IsReturned
            })
            .ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<LoanDto>> GetById(int id)
    {
        var loan = await _context.Loans
            .AsNoTracking()
            .Where(l => l.Id == id)
            .Select(l => new LoanDto
            {
                Id = l.Id,
                BookId = l.BookId,
                BookTitle = l.Book.Title,
                ReaderId = l.ReaderId,
                ReaderName = l.Reader.FirstName + " " + l.Reader.LastName,
                LoanDate = l.LoanDate,
                ReturnDate = l.ReturnDate,
                IsReturned = l.IsReturned
            })
            .FirstOrDefaultAsync();

        if (loan is null)
            return NotFound();

        return loan;
    }

    [HttpPost]
    public async Task<ActionResult<LoanDto>> Issue(LoanInputDto dto)
    {
        var (error, loan) = await _loanService.IssueAsync(dto);

        switch (error)
        {
            case LoanError.BookNotFound:
                return BadRequest($"Book with id {dto.BookId} was not found.");
            case LoanError.ReaderNotFound:
                return BadRequest($"Reader with id {dto.ReaderId} was not found.");
            case LoanError.BookAlreadyOnLoan:
                return Conflict("This book is already on loan and has not been returned yet.");
        }

        return CreatedAtAction(nameof(GetById), new { id = loan!.Id }, loan);
    }

    [HttpPost("{id:int}/return")]
    public async Task<ActionResult<LoanDto>> Return(int id)
    {
        var (error, loan) = await _loanService.ReturnAsync(id);

        switch (error)
        {
            case LoanError.LoanNotFound:
                return NotFound();
            case LoanError.AlreadyReturned:
                return Conflict("This loan has already been returned.");
        }

        return Ok(loan);
    }
}