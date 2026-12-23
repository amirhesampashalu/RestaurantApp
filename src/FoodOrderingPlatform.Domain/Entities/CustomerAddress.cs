namespace FoodOrderingPlatform.Domain.Entities;

/// <summary>
/// آدرس مشتری برای تحویل سفارش
/// </summary>
public class CustomerAddress : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public bool IsDefault { get; set; }
    public int UserId { get; set; }
    public int CityId { get; set; }
    public int RegionId { get; set; }

    public User User { get; set; } = null!;
    public City City { get; set; } = null!;
    public Region Region { get; set; } = null!;
}
