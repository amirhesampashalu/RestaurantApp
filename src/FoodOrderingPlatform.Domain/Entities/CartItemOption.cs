namespace FoodOrderingPlatform.Domain.Entities;

/// <summary>
/// گزینههای انتخابشده برای آیتم سبد خرید (snapshot قیمت)
/// </summary>
public class CartItemOption : BaseEntity
{
    public decimal ExtraPrice { get; set; }
    public int CartItemId { get; set; }
    public int ProductOptionId { get; set; }

    public CartItem CartItem { get; set; } = null!;
    public ProductOption ProductOption { get; set; } = null!;
}
