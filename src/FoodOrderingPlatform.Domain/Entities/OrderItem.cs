namespace FoodOrderingPlatform.Domain.Entities;

/// <summary>
/// آیتم سفارش (snapshot محصول هنگام ثبت سفارش)
/// </summary>
public class OrderItem : BaseEntity
{
    public string ProductName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }

    public Order Order { get; set; } = null!;
    public Product Product { get; set; } = null!;
    public ICollection<OrderItemOption> Options { get; set; } = new List<OrderItemOption>();
}
