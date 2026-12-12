using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductReviews.Models;

[Table("reviews")]
public class Review
{
    [Key]
    [Column("review_id")]
    public int ReviewId { get; set; }

    // nullable: при удалении пользователя здесь будет NULL (ON DELETE SET NULL)
    [Column("customer_id")]
    public int? CustomerId { get; set; }

    [Column("product_id")]
    public int ProductId { get; set; }

    [Column("review_text")]
    public string? ReviewText { get; set; }

    [Column("review_date")]
    public DateOnly ReviewDate { get; set; }

    [Column("rating")]
    public int Rating { get; set; }

    public Product Product { get; set; } = null!;
    public Customer? Customer { get; set; }
}
