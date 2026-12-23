namespace FoodOrderingPlatform.Domain.Entities;

/// <summary>
/// دستهبندی محصولات (مثلاً پیتزا، برگر، نوشیدنی)
/// </summary>
public class Category : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImageFileName { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Product> Products { get; set; } = new List<Product>();
}
