namespace FoodOrderingPlatform.Domain.Enums;

/// <summary>
/// وضعیت سفارش در چرخه حیات آن
/// </summary>
public enum OrderStatus
{
    Pending = 1,
    Confirmed = 2,
    Delivered = 3,
    Returned = 4,
    Canceled = 5
}
