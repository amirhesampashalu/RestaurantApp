namespace FoodOrderingPlatform.Domain.Enums;

/// <summary>
/// وضعیت پرداخت سفارش
/// </summary>
public enum PaymentStatus
{
    Pending = 1,
    Paid = 2,
    Failed = 3,
    Refunded = 4
}
