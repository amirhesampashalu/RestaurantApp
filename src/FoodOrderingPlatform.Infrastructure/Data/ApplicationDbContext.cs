using FoodOrderingPlatform.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FoodOrderingPlatform.Infrastructure.Data;

/// <summary>
/// DbContext اصلی پروژه - مبتنی بر ASP.NET Core Identity
/// </summary>
public class ApplicationDbContext : IdentityDbContext<User, Role, int>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<ProductOption> ProductOptions { get; set; }
    public DbSet<FileManager> FileManagers { get; set; }
    public DbSet<City> Cities { get; set; }
    public DbSet<Region> Regions { get; set; }
    public DbSet<CustomerAddress> CustomerAddresses { get; set; }
    public DbSet<Cart> Carts { get; set; }
    public DbSet<CartItem> CartItems { get; set; }
    public DbSet<CartItemOption> CartItemOptions { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<OrderItemOption> OrderItemOptions { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<Coupon> Coupons { get; set; }
    public DbSet<Review> Reviews { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // جدولهای Identity با نام بدون پیشوند AspNet
        modelBuilder.Entity<User>(b => b.ToTable("Users"));
        modelBuilder.Entity<Role>(b => b.ToTable("Roles"));
        modelBuilder.Entity<IdentityUserRole<int>>(b => b.ToTable("UserRoles"));
        modelBuilder.Entity<IdentityUserClaim<int>>(b => b.ToTable("UserClaims"));
        modelBuilder.Entity<IdentityUserLogin<int>>(b => b.ToTable("UserLogins"));
        modelBuilder.Entity<IdentityRoleClaim<int>>(b => b.ToTable("RoleClaims"));
        modelBuilder.Entity<IdentityUserToken<int>>(b => b.ToTable("UserTokens"));

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}
