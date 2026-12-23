namespace FoodOrderingPlatform.Domain.Entities;

/// <summary>
/// شهر (برای آدرس مشتری)
/// </summary>
public class City : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public ICollection<Region> Regions { get; set; } = new List<Region>();
    public ICollection<CustomerAddress> Addresses { get; set; } = new List<CustomerAddress>();
}
