using Library.Api.Data;
using Library.Api.Dtos;
using Library.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Library.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReadersController : ControllerBase
{
    private readonly LibraryDbContext _context;

    public ReadersController(LibraryDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<ReaderDto>>> GetAll()
    {
        return await _context.Readers
            .AsNoTracking()
            .OrderBy(r => r.LastName)
            .ThenBy(r => r.FirstName)
            .Select(r => new ReaderDto
            {
                Id = r.Id,
                FirstName = r.FirstName,
                LastName = r.LastName,
                Email = r.Email,
                Phone = r.Phone,
                RegistrationDate = r.RegistrationDate,
                ActiveLoansCount = r.Loans.Count(l => !l.IsReturned)
            })
            .ToListAsync();
    }

    [HttpGet]
    public async Task<ActionResult<List<ReaderDto>>> GetAll([FromQuery] bool? withActiveLoans)
    {
        var query = _context.Readers.AsNoTracking();

        if (withActiveLoans == true)
            query = query.Where(r => r.Loans.Any(l => !l.IsReturned));

        return await query
            .OrderBy(r => r.LastName)
            .ThenBy(r => r.FirstName)
            .Select(r => new ReaderDto
            {
                Id = r.Id,
                FirstName = r.FirstName,
                LastName = r.LastName,
                Email = r.Email,
                Phone = r.Phone,
                RegistrationDate = r.RegistrationDate,
                ActiveLoansCount = r.Loans.Count(l => !l.IsReturned)
            })
            .ToListAsync();
    }
    
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ReaderDto>> GetById(int id)
    {
        var reader = await _context.Readers
            .AsNoTracking()
            .Where(r => r.Id == id)
            .Select(r => new ReaderDto
            {
                Id = r.Id,
                FirstName = r.FirstName,
                LastName = r.LastName,
                Email = r.Email,
                Phone = r.Phone,
                RegistrationDate = r.RegistrationDate,
                ActiveLoansCount = r.Loans.Count(l => !l.IsReturned)
            })
            .FirstOrDefaultAsync();

        if (reader is null)
            return NotFound();

        return reader;
    }

    [HttpPost]
    public async Task<ActionResult<ReaderDto>> Create(ReaderInputDto dto)
    {
        if (await _context.Readers.AnyAsync(r => r.Email == dto.Email))
            return Conflict($"Reader with email \"{dto.Email}\" already exists.");

        var reader = new Reader
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            Phone = dto.Phone,
            RegistrationDate = DateTime.UtcNow
        };

        _context.Readers.Add(reader);
        await _context.SaveChangesAsync();

        var result = new ReaderDto
        {
            Id = reader.Id,
            FirstName = reader.FirstName,
            LastName = reader.LastName,
            Email = reader.Email,
            Phone = reader.Phone,
            RegistrationDate = reader.RegistrationDate,
            ActiveLoansCount = 0
        };

        return CreatedAtAction(nameof(GetById), new { id = reader.Id }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ReaderInputDto dto)
    {
        var reader = await _context.Readers.FindAsync(id);
        if (reader is null)
            return NotFound();

        if (await _context.Readers.AnyAsync(r => r.Email == dto.Email && r.Id != id))
            return Conflict($"reader with email \"{dto.Email}\" already exists.");

        reader.FirstName = dto.FirstName;
        reader.LastName = dto.LastName;
        reader.Email = dto.Email;
        reader.Phone = dto.Phone;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var reader = await _context.Readers.FindAsync(id);
        if (reader is null)
            return NotFound();

        if (await _context.Loans.AnyAsync(l => l.ReaderId == id && !l.IsReturned))
            return Conflict("Can't delete a reader with books.");

        _context.Readers.Remove(reader);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}