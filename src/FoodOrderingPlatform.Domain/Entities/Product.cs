using FoodOrderingPlatform.Domain.Enums;

namespace FoodOrderingPlatform.Domain.Entities;

/// <summary>
/// محصول غذایی
/// </summary>
public class Product : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public decimal? DiscountPrice { get; set; }
    public int PreparationTime { get; set; }
    public bool IsAvailable { get; set; } = true;
    public bool IsFeatured { get; set; }
    public int CategoryId { get; set; }

    public Category Category { get; set; } = null!;
    public ICollection<ProductOption> Options { get; set; } = new List<ProductOption>();
    public ICollection<FileManager> Files { get; set; } = new List<FileManager>();
    public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}
