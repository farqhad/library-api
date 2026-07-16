using Library.Api.Data;
using Library.Api.Dtos;
using Library.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Library.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthorsController : ControllerBase
{
    private readonly LibraryDbContext _context;

    public AuthorsController(LibraryDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<AuthorDto>>> GetAll()
    {
        return await _context.Authors
            .AsNoTracking()
            .OrderBy(a => a.LastName)
            .ThenBy(a => a.FirstName)
            .Select(a => new AuthorDto
            {
                Id = a.Id,
                FirstName = a.FirstName,
                LastName = a.LastName,
                BirthDate = a.BirthDate,
                Country = a.Country,
                BooksCount = a.Books.Count
            })
            .ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AuthorDto>> GetById(int id)
    {
        var author = await _context.Authors
            .AsNoTracking()
            .Where(a => a.Id == id)
            .Select(a => new AuthorDto
            {
                Id = a.Id,
                FirstName = a.FirstName,
                LastName = a.LastName,
                BirthDate = a.BirthDate,
                Country = a.Country,
                BooksCount = a.Books.Count
            })
            .FirstOrDefaultAsync();

        if (author is null)
            return NotFound();

        return author;
    }

    [HttpPost]
    public async Task<ActionResult<AuthorDto>> Create(AuthorInputDto dto)
    {
        var author = new Author
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            BirthDate = dto.BirthDate,
            Country = dto.Country
        };

        _context.Authors.Add(author);
        await _context.SaveChangesAsync();

        var result = new AuthorDto
        {
            Id = author.Id,
            FirstName = author.FirstName,
            LastName = author.LastName,
            BirthDate = author.BirthDate,
            Country = author.Country,
            BooksCount = 0
        };

        return CreatedAtAction(nameof(GetById), new { id = author.Id }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, AuthorInputDto dto)
    {
        var author = await _context.Authors.FindAsync(id);
        if (author is null)
            return NotFound();

        author.FirstName = dto.FirstName;
        author.LastName = dto.LastName;
        author.BirthDate = dto.BirthDate;
        author.Country = dto.Country;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var author = await _context.Authors.FindAsync(id);
        if (author is null)
            return NotFound();

        if (await _context.Books.AnyAsync(b => b.AuthorId == id))
            return Conflict("Can't delete an author with books.");

        _context.Authors.Remove(author);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}