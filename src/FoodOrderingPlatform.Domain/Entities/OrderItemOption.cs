namespace FoodOrderingPlatform.Domain.Entities;

/// <summary>
/// گزینههای انتخابشده برای آیتم سفارش (snapshot قیمت)
/// </summary>
public class OrderItemOption : BaseEntity
{
    public string OptionName { get; set; } = string.Empty;
    public decimal ExtraPrice { get; set; }
    public int OrderItemId { get; set; }
    public int ProductOptionId { get; set; }

    public OrderItem OrderItem { get; set; } = null!;
    public ProductOption ProductOption { get; set; } = null!;
}
