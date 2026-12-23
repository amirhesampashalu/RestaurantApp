using Microsoft.AspNetCore.Identity;

namespace FoodOrderingPlatform.Domain.Entities;

/// <summary>
/// نقش کاربر - ارثبری از IdentityRole
/// </summary>
public class Role : IdentityRole<int>
{
    public string? Description { get; set; }
}
