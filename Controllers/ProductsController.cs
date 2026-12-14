using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductReviews.Data;
using ProductReviews.Models;

namespace ProductReviews.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    public ProductsController(ApplicationDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? categoryId,
                                            [FromQuery] string? sort)
    {
        var query = _db.Products
            .Include(p => p.Category)
            .AsNoTracking()
            .AsQueryable();

        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId);

        var list = await query
            .Select(p => new
            {
                p.ProductId,
                p.Name,
                p.Description,
                p.Price,
                p.CategoryId,
                CategoryName = p.Category!.Name,
                ReviewsCount = p.Reviews.Count,
                AvgRating = p.Reviews.Any()
                    ? Math.Round(p.Reviews.Average(r => (double)r.Rating), 2)
                    : (double?)null
            })
            .ToListAsync();

        if (sort == "rating")
            list = list.OrderByDescending(x => x.AvgRating ?? 0).ToList();
        else if (sort == "price")
            list = list.OrderBy(x => x.Price).ToList();

        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var p = await _db.Products
            .Include(x => x.Category)
            .Include(x => x.Reviews).ThenInclude(r => r.Customer)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ProductId == id);

        if (p is null)
            return NotFound(new { message = "Товар не найден" });

        return Ok(new
        {
            p.ProductId,
            p.Name,
            p.Description,
            p.Price,
            CategoryName = p.Category?.Name,
            Reviews = p.Reviews.Select(r => new
            {
                r.ReviewId,
                r.Rating,
                r.ReviewText,
                r.ReviewDate,
                Author = r.Customer?.FullName ?? "Аноним"
            })
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Product dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var categoryExists = await _db.Categories
            .AnyAsync(c => c.CategoryId == dto.CategoryId);
        if (!categoryExists)
            return BadRequest(new { message = "Категория не найдена" });

        _db.Products.Add(dto);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = dto.ProductId }, dto);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] Product dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var p = await _db.Products.FindAsync(id);
        if (p is null) return NotFound();

        p.Name = dto.Name;
        p.Description = dto.Description;
        p.Price = dto.Price;
        p.CategoryId = dto.CategoryId;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var p = await _db.Products.FindAsync(id);
        if (p is null) return NotFound();
        _db.Products.Remove(p);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
