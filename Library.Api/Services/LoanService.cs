using Library.Api.Data;
using Library.Api.Dtos;
using Library.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Library.Api.Services;

public class LoanService
{
    private readonly LibraryDbContext _context;

    public LoanService(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<(LoanError Error, LoanDto? Loan)> IssueAsync(LoanInputDto dto)
    {
        if (!await _context.Books.AnyAsync(b => b.Id == dto.BookId))
            return (LoanError.BookNotFound, null);

        if (!await _context.Readers.AnyAsync(r => r.Id == dto.ReaderId))
            return (LoanError.ReaderNotFound, null);

        if (await _context.Loans.AnyAsync(l => l.BookId == dto.BookId && !l.IsReturned))
            return (LoanError.BookAlreadyOnLoan, null);

        var loan = new Loan
        {
            BookId = dto.BookId,
            ReaderId = dto.ReaderId,
            LoanDate = DateTime.UtcNow,
            IsReturned = false
        };

        _context.Loans.Add(loan);
        await _context.SaveChangesAsync();

        return (LoanError.None, await GetDtoAsync(loan.Id));
    }

    public async Task<(LoanError Error, LoanDto? Loan)> ReturnAsync(int loanId)
    {
        var loan = await _context.Loans.FindAsync(loanId);
        if (loan is null)
            return (LoanError.LoanNotFound, null);

        if (loan.IsReturned)
            return (LoanError.AlreadyReturned, null);

        loan.IsReturned = true;
        loan.ReturnDate = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return (LoanError.None, await GetDtoAsync(loan.Id));
    }

    private async Task<LoanDto> GetDtoAsync(int loanId)
    {
        return await _context.Loans
            .AsNoTracking()
            .Where(l => l.Id == loanId)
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
            .FirstAsync();
    }
}