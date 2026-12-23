namespace FoodOrderingPlatform.Domain.Entities;

/// <summary>
/// آیتم داخل سبد خرید (محصول + تعداد)
/// </summary>
public class CartItem : BaseEntity
{
    public int Quantity { get; set; } = 1;
    public int CartId { get; set; }
    public int ProductId { get; set; }

    public Cart Cart { get; set; } = null!;
    public Product Product { get; set; } = null!;
    public ICollection<CartItemOption> Options { get; set; } = new List<CartItemOption>();
}
