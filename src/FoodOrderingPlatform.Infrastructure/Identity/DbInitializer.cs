using FoodOrderingPlatform.Domain.Entities;
using FoodOrderingPlatform.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FoodOrderingPlatform.Infrastructure.Identity;

/// <summary>
/// راهاندازی اولیه دیتابیس: Seed نقشها، کاربر Admin و دادههای پایه
/// </summary>
public interface IDbInitializer
{
    Task InitializeAsync(CancellationToken cancellationToken = default);
}

public class DbInitializer : IDbInitializer
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<User> _userManager;
    private readonly RoleManager<Role> _roleManager;
    private readonly ILogger<DbInitializer> _logger;

    public DbInitializer(
        ApplicationDbContext context,
        UserManager<User> userManager,
        RoleManager<Role> roleManager,
        ILogger<DbInitializer> logger)
    {
        _context = context;
        _userManager = userManager;
        _roleManager = roleManager;
        _logger = logger;
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        await SeedRolesAsync(cancellationToken);
        await SeedUsersAsync(cancellationToken);
        await SeedBaseDataAsync(cancellationToken);
    }

    private async Task SeedRolesAsync(CancellationToken cancellationToken)
    {
        var roles = new[]
        {
            new Role { Name = "Admin", Description = "مدیر سیستم" },
            new Role { Name = "Staff", Description = "کارمند رستوران" },
            new Role { Name = "Customer", Description = "مشتری" }
        };

        foreach (var role in roles)
        {
            if (!await _roleManager.RoleExistsAsync(role.Name!))
            {
                var result = await _roleManager.CreateAsync(role);
                LogResult(result, $"Role '{role.Name}' created", $"Failed to create role '{role.Name}'");
            }
        }
    }

    private async Task SeedUsersAsync(CancellationToken cancellationToken)
    {
        await SeedUserAsync("admin", "Admin@12345", "admin@restaurant.local", "مدیر سیستم", "09120000000", "Admin");
        await SeedUserAsync("staff", "Staff@12345", "staff@restaurant.local", "کارمند رستوران", "09121111111", "Staff");
    }

    private async Task SeedUserAsync(string userName, string password, string email, string fullName, string mobile, string roleName)
    {
        if (await _userManager.FindByNameAsync(userName) is not null)
        {
            return;
        }

        var user = new User
        {
            UserName = userName,
            Email = email,
            FullName = fullName,
            PhoneNumber = mobile,
            EmailConfirmed = true,
            RegisterDate = DateTime.Now
        };

        var result = await _userManager.CreateAsync(user, password);
        if (result.Succeeded)
        {
            await _userManager.AddToRoleAsync(user, roleName);
            _logger.LogInformation("User '{UserName}' created with role '{RoleName}'", userName, roleName);
        }
        else
        {
            _logger.LogError("Failed to create user '{UserName}': {Errors}", userName,
                string.Join(", ", result.Errors.Select(e => e.Description)));
        }
    }

    private async Task SeedBaseDataAsync(CancellationToken cancellationToken)
    {
        await SeedCategoriesAsync(cancellationToken);
        await SeedCitiesAndRegionsAsync(cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    private async Task SeedCategoriesAsync(CancellationToken cancellationToken)
    {
        if (await _context.Categories.AnyAsync(cancellationToken))
        {
            return;
        }

        var categories = new[]
        {
            new Category { Name = "پیتزا", Description = "انواع پیتزا", DisplayOrder = 1, ImageFileName = "pizza.jpg" },
            new Category { Name = "برگر", Description = "انواع برگر", DisplayOrder = 2, ImageFileName = "burger.jpg" },
            new Category { Name = "کباب", Description = "انواع کباب", DisplayOrder = 3, ImageFileName = "kebab.jpg" },
            new Category { Name = "نوشیدنی", Description = "نوشیدنیهای سرد و گرم", DisplayOrder = 4, ImageFileName = "drinks.jpg" }
        };

        await _context.Categories.AddRangeAsync(categories);
        _logger.LogInformation("Default categories seeded: {Count}", categories.Length);
    }

    private async Task SeedCitiesAndRegionsAsync(CancellationToken cancellationToken)
    {
        if (await _context.Cities.AnyAsync(cancellationToken))
        {
            return;
        }

        var tehran = new City { Name = "تهران" };
        tehran.Regions.Add(new Region { Name = "منطقه ۱", DeliveryPrice = 30000 });
        tehran.Regions.Add(new Region { Name = "منطقه ۲", DeliveryPrice = 35000 });
        tehran.Regions.Add(new Region { Name = "منطقه ۳", DeliveryPrice = 40000 });

        var mashhad = new City { Name = "مشهد" };
        mashhad.Regions.Add(new Region { Name = "منطقه ۱", DeliveryPrice = 25000 });
        mashhad.Regions.Add(new Region { Name = "منطقه ۲", DeliveryPrice = 30000 });

        await _context.Cities.AddRangeAsync(tehran, mashhad);
        _logger.LogInformation("Default cities and regions seeded");
    }

    private void LogResult(IdentityResult result, string successMessage, string errorMessage)
    {
        if (result.Succeeded)
        {
            _logger.LogInformation(successMessage);
        }
        else
        {
            _logger.LogError("{Error}: {Errors}", errorMessage,
                string.Join(", ", result.Errors.Select(e => e.Description)));
        }
    }
}
