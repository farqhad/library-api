using Library.Api.Data;
using Library.Api.Dtos;
using Library.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Library.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly LibraryDbContext _context;

    public CategoriesController(LibraryDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<CategoryDto>>> GetAll()
    {
        return await _context.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description
            })
            .ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CategoryDto>> GetById(int id)
    {
        var category = await _context.Categories
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description
            })
            .FirstOrDefaultAsync();

        if (category is null)
            return NotFound();

        return category;
    }
    
    [HttpGet("stats")]
    public async Task<ActionResult<List<CategoryStatsDto>>> GetStats()
    {
        return await _context.Categories
            .AsNoTracking()
            .OrderByDescending(c => c.Books.Count)
            .ThenBy(c => c.Name)
            .Select(c => new CategoryStatsDto
            {
                Id = c.Id,
                Name = c.Name,
                BooksCount = c.Books.Count
            })
            .ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<CategoryDto>> Create(CategoryInputDto dto)
    {
        if (await _context.Categories.AnyAsync(c => c.Name == dto.Name))
            return Conflict($"Category \"{dto.Name}\" already exists.");

        var category = new Category
        {
            Name = dto.Name,
            Description = dto.Description
        };

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        var result = new CategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description
        };

        return CreatedAtAction(nameof(GetById), new { id = category.Id }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, CategoryInputDto dto)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category is null)
            return NotFound();

        if (await _context.Categories.AnyAsync(c => c.Name == dto.Name && c.Id != id))
            return Conflict($"Category \"{dto.Name}\" already exists.");

        category.Name = dto.Name;
        category.Description = dto.Description;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category is null)
            return NotFound();

        if (await _context.Books.AnyAsync(b => b.CategoryId == id))
            return Conflict("Can't delete an empty category.");

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}