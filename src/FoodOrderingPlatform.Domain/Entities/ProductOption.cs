namespace FoodOrderingPlatform.Domain.Entities;

/// <summary>
/// گزینه افزوده محصول (مثلاً پنیر اضافه با قیمت اضافی)
/// </summary>
public class ProductOption : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public decimal ExtraPrice { get; set; }
    public int ProductId { get; set; }

    public Product Product { get; set; } = null!;
    public ICollection<CartItemOption> CartItemOptions { get; set; } = new List<CartItemOption>();
    public ICollection<OrderItemOption> OrderItemOptions { get; set; } = new List<OrderItemOption>();
}
