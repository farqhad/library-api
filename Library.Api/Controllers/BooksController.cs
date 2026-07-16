using Library.Api.Data;
using Library.Api.Dtos;
using Library.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Library.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly LibraryDbContext _context;

    public BooksController(LibraryDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<BookDto>>> GetAll(
        [FromQuery] int? authorId,
        [FromQuery] int? categoryId)
    {
        var query = _context.Books.AsNoTracking();

        if (authorId is not null)
            query = query.Where(b => b.AuthorId == authorId);

        if (categoryId is not null)
            query = query.Where(b => b.CategoryId == categoryId);

        return await query
            .OrderBy(b => b.Title)
            .Select(b => new BookDto
            {
                Id = b.Id,
                Title = b.Title,
                PublishedYear = b.PublishedYear,
                PageCount = b.PageCount,
                Price = b.Price,
                AuthorId = b.AuthorId,
                AuthorName = b.Author.FirstName + " " + b.Author.LastName,
                CategoryId = b.CategoryId,
                CategoryName = b.Category.Name,
                IsAvailable = !b.Loans.Any(l => !l.IsReturned)
            })
            .ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookDto>> GetById(int id)
    {
        var book = await _context.Books
            .AsNoTracking()
            .Where(b => b.Id == id)
            .Select(b => new BookDto
            {
                Id = b.Id,
                Title = b.Title,
                PublishedYear = b.PublishedYear,
                PageCount = b.PageCount,
                Price = b.Price,
                AuthorId = b.AuthorId,
                AuthorName = b.Author.FirstName + " " + b.Author.LastName,
                CategoryId = b.CategoryId,
                CategoryName = b.Category.Name,
                IsAvailable = !b.Loans.Any(l => !l.IsReturned)
            })
            .FirstOrDefaultAsync();

        if (book is null)
            return NotFound();

        return book;
    }
    [HttpGet("popular")]
    public async Task<ActionResult<List<PopularBookDto>>> GetPopular([FromQuery] int count = 5)
    {
        return await _context.Books
            .AsNoTracking()
            .Where(b => b.Loans.Any())
            .OrderByDescending(b => b.Loans.Count)
            .ThenBy(b => b.Title)
            .Take(count)
            .Select(b => new PopularBookDto
            {
                Id = b.Id,
                Title = b.Title,
                AuthorName = b.Author.FirstName + " " + b.Author.LastName,
                LoansCount = b.Loans.Count
            })
            .ToListAsync();
    }
    
    
    [HttpPost]
    public async Task<ActionResult<BookDto>> Create(BookInputDto dto)
    {
        if (!await _context.Authors.AnyAsync(a => a.Id == dto.AuthorId))
            return BadRequest($"Author with id {dto.AuthorId} not found.");

        if (!await _context.Categories.AnyAsync(c => c.Id == dto.CategoryId))
            return BadRequest($"Category with id {dto.CategoryId} not found.");

        var book = new Book
        {
            Title = dto.Title,
            PublishedYear = dto.PublishedYear,
            PageCount = dto.PageCount,
            Price = dto.Price,
            AuthorId = dto.AuthorId,
            CategoryId = dto.CategoryId
        };

        _context.Books.Add(book);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = book.Id }, await MapToDto(book.Id));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, BookInputDto dto)
    {
        var book = await _context.Books.FindAsync(id);
        if (book is null)
            return NotFound();

        if (!await _context.Authors.AnyAsync(a => a.Id == dto.AuthorId))
            return BadRequest($"Author with id {dto.AuthorId} not found.");

        if (!await _context.Categories.AnyAsync(c => c.Id == dto.CategoryId))
            return BadRequest($"Category with id {dto.CategoryId} not found.");

        book.Title = dto.Title;
        book.PublishedYear = dto.PublishedYear;
        book.PageCount = dto.PageCount;
        book.Price = dto.Price;
        book.AuthorId = dto.AuthorId;
        book.CategoryId = dto.CategoryId;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book is null)
            return NotFound();

        if (await _context.Loans.AnyAsync(l => l.BookId == id && !l.IsReturned))
            return Conflict("Can't delete a book that a reader has.");

        _context.Books.Remove(book);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    private async Task<BookDto> MapToDto(int id)
    {
        return await _context.Books
            .AsNoTracking()
            .Where(b => b.Id == id)
            .Select(b => new BookDto
            {
                Id = b.Id,
                Title = b.Title,
                PublishedYear = b.PublishedYear,
                PageCount = b.PageCount,
                Price = b.Price,
                AuthorId = b.AuthorId,
                AuthorName = b.Author.FirstName + " " + b.Author.LastName,
                CategoryId = b.CategoryId,
                CategoryName = b.Category.Name,
                IsAvailable = !b.Loans.Any(l => !l.IsReturned)
            })
            .FirstAsync();
    }
}