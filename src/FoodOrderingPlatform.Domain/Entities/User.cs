using Microsoft.AspNetCore.Identity;

namespace FoodOrderingPlatform.Domain.Entities;

/// <summary>
/// کاربر سیستم - ارثبری از IdentityUser برای استفاده از ASP.NET Core Identity
/// </summary>
public class User : IdentityUser<int>
{
    public string FullName { get; set; } = string.Empty;
    public string? AvatarFileName { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime RegisterDate { get; set; }
}
