namespace FoodOrderingPlatform.Domain.Entities;

/// <summary>
/// نظر و امتیاز مشتری روی محصول
/// </summary>
public class Review : BaseEntity
{
    public string Comment { get; set; } = string.Empty;
    public byte Rate { get; set; }
    public bool IsApproved { get; set; }
    public int UserId { get; set; }
    public int ProductId { get; set; }

    public User User { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
