using FoodOrderingPlatform.Domain.Enums;

namespace FoodOrderingPlatform.Domain.Entities;

/// <summary>
/// فایل آپلودشده چندمنظوره (تصویر محصول/دستهبندی/Banner/آواتار)
/// </summary>
public class FileManager : BaseEntity
{
    public string FileName { get; set; } = string.Empty;
    public string OriginalFileName { get; set; } = string.Empty;
    public EntityType EntityType { get; set; }
    public int EntityId { get; set; }
    public bool IsMain { get; set; }
    public long FileSize { get; set; }
    public string ContentType { get; set; } = string.Empty;
}
