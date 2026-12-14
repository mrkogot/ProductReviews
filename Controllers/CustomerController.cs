using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductReviews.Data;
using ProductReviews.Models;

namespace ProductReviews.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    public CustomersController(ApplicationDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var list = await _db.Customers
            .AsNoTracking()
            .Select(c => new
            {
                c.CustomerId,
                c.FullName,
                c.Email,
                c.Phone,
                ReviewsCount = c.Reviews.Count
            })
            .ToListAsync();

        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var c = await _db.Customers
            .AsNoTracking()
            .Where(x => x.CustomerId == id)
            .Select(x => new
            {
                x.CustomerId,
                x.FullName,
                x.Email,
                x.Phone,
                Reviews = x.Reviews.Select(r => new
                {
                    r.ReviewId,
                    r.ProductId,
                    r.Rating,
                    r.ReviewText,
                    r.ReviewDate
                })
            })
            .FirstOrDefaultAsync();

        if (c is null)
            return NotFound(new { message = "Пользователь не найден" });

        return Ok(c);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Customer dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var emailExists = await _db.Customers
            .AnyAsync(c => c.Email == dto.Email);
        if (emailExists)
            return BadRequest(new { message = "Пользователь с таким email уже существует" });

        if (!string.IsNullOrWhiteSpace(dto.Phone))
        {
            var phoneExists = await _db.Customers
                .AnyAsync(c => c.Phone == dto.Phone);
            if (phoneExists)
                return BadRequest(new { message = "Пользователь с таким телефоном уже существует" });
        }

        _db.Customers.Add(dto);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = dto.CustomerId }, dto);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] Customer dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var c = await _db.Customers.FindAsync(id);
        if (c is null) return NotFound();

        var emailExists = await _db.Customers
            .AnyAsync(x => x.Email == dto.Email && x.CustomerId != id);
        if (emailExists)
            return BadRequest(new { message = "Пользователь с таким email уже существует" });

        if (!string.IsNullOrWhiteSpace(dto.Phone))
        {
            var phoneExists = await _db.Customers
                .AnyAsync(x => x.Phone == dto.Phone && x.CustomerId != id);
            if (phoneExists)
                return BadRequest(new { message = "Пользователь с таким телефоном уже существует" });
        }

        c.FullName = dto.FullName;
        c.Email = dto.Email;
        c.Phone = dto.Phone;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var c = await _db.Customers.FindAsync(id);
        if (c is null) return NotFound();
        _db.Customers.Remove(c);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
