namespace FoodOrderingPlatform.Domain.Entities;

/// <summary>
/// منطقه درون شهر با هزینه ارسال مشخص
/// </summary>
public class Region : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public decimal DeliveryPrice { get; set; }
    public bool IsActive { get; set; } = true;
    public int CityId { get; set; }

    public City City { get; set; } = null!;
    public ICollection<CustomerAddress> Addresses { get; set; } = new List<CustomerAddress>();
}
