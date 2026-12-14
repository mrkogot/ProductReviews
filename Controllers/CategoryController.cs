using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductReviews.Data;
using ProductReviews.Models;

namespace ProductReviews.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    public CategoriesController(ApplicationDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _db.Categories.AsNoTracking().ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var c = await _db.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.CategoryId == id);

        if (c is null)
            return NotFound(new { message = "Категория не найдена" });

        return Ok(c);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Category dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var nameExists = await _db.Categories
            .AnyAsync(c => c.Name == dto.Name);
        if (nameExists)
            return BadRequest(new { message = "Категория с таким названием уже существует" });

        _db.Categories.Add(dto);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = dto.CategoryId }, dto);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] Category dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var c = await _db.Categories.FindAsync(id);
        if (c is null) return NotFound();

        var nameExists = await _db.Categories
            .AnyAsync(x => x.Name == dto.Name && x.CategoryId != id);
        if (nameExists)
            return BadRequest(new { message = "Категория с таким названием уже существует" });

        c.Name = dto.Name;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var c = await _db.Categories.FindAsync(id);
        if (c is null) return NotFound();

        var hasProducts = await _db.Products.AnyAsync(p => p.CategoryId == id);
        if (hasProducts)
            return BadRequest(new { message = "Нельзя удалить категорию, в которой есть товары" });

        _db.Categories.Remove(c);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
