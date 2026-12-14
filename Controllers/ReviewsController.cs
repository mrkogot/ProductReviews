using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductReviews.Data;
using ProductReviews.Models;

namespace ProductReviews.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReviewsController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    public ReviewsController(ApplicationDbContext db) => _db = db;

    [HttpGet("by-product/{productId:int}")]
    public async Task<IActionResult> ByProduct(int productId)
    {
        var list = await _db.Reviews
            .Where(r => r.ProductId == productId)
            .OrderByDescending(r => r.ReviewDate)
            .Select(r => new
            {
                r.ReviewId,
                r.ProductId,
                r.CustomerId,
                r.Rating,
                r.ReviewText,
                r.ReviewDate,
                Author = r.Customer != null ? r.Customer.FullName : "Аноним"
            })
            .ToListAsync();

        return Ok(list);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Review dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        if (dto.Rating < 1 || dto.Rating > 5)
            return BadRequest(new { message = "Оценка должна быть от 1 до 5" });

        dto.ReviewDate = DateOnly.FromDateTime(DateTime.Now);

        _db.Reviews.Add(dto);
        await _db.SaveChangesAsync();
        return Created($"/api/reviews/{dto.ReviewId}", dto);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var r = await _db.Reviews.FindAsync(id);
        if (r is null) return NotFound();
        _db.Reviews.Remove(r);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
