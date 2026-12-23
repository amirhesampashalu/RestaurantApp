using FoodOrderingPlatform.Domain.Enums;

namespace FoodOrderingPlatform.Domain.Entities;

/// <summary>
/// تراکنش پرداخت سفارش (نقدی یا آنلاین)
/// </summary>
public class Payment : BaseEntity
{
    public string? TrackingNumber { get; set; }
    public decimal Amount { get; set; }
    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;
    public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.Cash;
    public DateTime? PaymentDate { get; set; }
    public int OrderId { get; set; }

    public Order Order { get; set; } = null!;
}
