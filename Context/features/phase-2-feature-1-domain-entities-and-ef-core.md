# 002 - Phase 2: Domain Entities and EF Core

## Feature Name

Phase2 - Domain Entities and EF Core

## Status

Completed

## Completion Date

2026-12-22

## Overview

در این Feature، مدل دامنه پروژه (Domain Entities و Enumها) طبق Data Model تعریف شد و زیرساخت Entity Framework Core شامل `ApplicationDbContext`، Fluent API Configurations، Seed Data و Initial Migration پیاده‌سازی و روی SQL Server اعمال شد.

- Target Framework: `net9.0`
- EF Core: `Microsoft.EntityFrameworkCore.SqlServer 9.0.4` (+ Tools 9.0.4) و `Microsoft.AspNetCore.Identity.EntityFrameworkCore 9.0.4`
- Database: `RestaurantDB` روی `Server=.` با `Trusted_Connection=True`

## Implementation Details

### 1. Domain Entities

#### BaseEntity (پایه مشترک Audit)

| فیلد | نوع | توضیح |
|---|---|---|
| Id | int | کلید اصلی |
| CreatedDate | DateTime | تاریخ ایجاد |
| ModifiedDate | DateTime? | تاریخ آخرین تغییر |
| IsDeleted | bool | حذف نرم |

تمام موجودیت‌های زیر از `BaseEntity` ارث‌بری می‌کنند (به‌جز `User` و `Role`).

#### موجودیت‌های Identity

| Entity | پایه | فیلدهای اختصاصی |
|---|---|---|
| User | IdentityUser\<int\> | FullName, AvatarFileName, IsActive, RegisterDate |
| Role | IdentityRole\<int\> | Description |

#### موجودیت‌های دامنه (۱۸ مورد)

| Entity | فیلدهای کلیدی | Navigationها |
|---|---|---|
| Category | Name, Description, ImageFileName, DisplayOrder, IsActive | Products |
| Product | Name, Description, Price, DiscountPrice, PreparationTime, IsAvailable, IsFeatured, CategoryId | Category, Options, Files, CartItems, OrderItems, Reviews |
| ProductOption | Name, ExtraPrice, ProductId | Product, CartItemOptions, OrderItemOptions |
| FileManager | FileName, OriginalFileName, EntityType, EntityId, IsMain, FileSize, ContentType | (چندمنظوره) |
| City | Name, IsActive | Regions, Addresses |
| Region | Name, DeliveryPrice, IsActive, CityId | City, Addresses |
| CustomerAddress | Title, Address, Latitude, Longitude, IsDefault, UserId, CityId, RegionId | User, City, Region |
| Cart | UserId | User, Items |
| CartItem | Quantity, CartId, ProductId | Cart, Product, Options |
| CartItemOption | ExtraPrice, CartItemId, ProductOptionId | CartItem, ProductOption |
| Order | OrderNumber, OrderStatus, PaymentStatus, PaymentMethod, SubTotal, DiscountAmount, TaxAmount, DeliveryPrice, TotalPrice, CustomerNote, DeliveryAddress, DeliveredDate, UserId, CouponId | User, Coupon, Items, Payments |
| OrderItem | ProductName, UnitPrice, Quantity, OrderId, ProductId | Order, Product, Options |
| OrderItemOption | OptionName, ExtraPrice, OrderItemId, ProductOptionId | OrderItem, ProductOption |
| Payment | TrackingNumber, Amount, PaymentStatus, PaymentMethod, PaymentDate, OrderId | Order |
| Coupon | Code, DiscountType, DiscountValue, StartDate, EndDate, UsageLimit, UsedCount, IsActive | Orders |
| Review | Comment, Rate, IsApproved, UserId, ProductId | User, Product |

> نکته: `OrderItem` و `OrderItemOption` به‌عنوان snapshot هنگام ثبت سفارش، نام و قیمت محصول/گزینه را ذخیره می‌کنند.

### 2. Enums

| Enum | مقادیر |
|---|---|
| OrderStatus | Pending=1, Confirmed=2, Delivered=3, Returned=4, Canceled=5 |
| PaymentStatus | Pending=1, Paid=2, Failed=3, Refunded=4 |
| PaymentMethod | Cash=1, Online=2 |
| DiscountType | Percentage=1, FixedAmount=2 |
| EntityType | Product=1, Category=2, Banner=3, Avatar=4 |

### 3. ApplicationDbContext

- ارث‌بری از `IdentityDbContext<User, Role, int>`
- `DbSet`ها: Categories, Products, ProductOptions, FileManagers, Cities, Regions, CustomerAddresses, Carts, CartItems, CartItemOptions, Orders, OrderItems, OrderItemOptions, Payments, Coupons, Reviews
- تغییر نام جدول‌های Identity (بدون پیشوند `AspNet`): Users, Roles, UserRoles, UserClaims, UserLogins, RoleClaims, UserTokens
- ثبت خودکار Configurationها با `modelBuilder.ApplyConfigurationsFromAssembly(...)`

### 4. Fluent API Configurations (۱۶ فایل)

هر Entity یک Configuration اختصاصی در `Data/Configurations/` دارد. خلاصه Indexها / Relationships / Delete Behavior:

| Configuration | Table | Indexها | Relationships (Delete Behavior) |
|---|---|---|---|
| CategoryConfiguration | Categories | DisplayOrder | — |
| ProductConfiguration | Products | CategoryId, IsFeatured, IsAvailable | Category → Restrict |
| ProductOptionConfiguration | ProductOptions | ProductId | Product → Cascade |
| FileManagerConfiguration | FileManagers | (EntityType, EntityId), EntityId | Product → Restrict (اختیاری) |
| CityConfiguration | Cities | — | — |
| RegionConfiguration | Regions | CityId | City → Cascade |
| CustomerAddressConfiguration | CustomerAddresses | UserId | User → Cascade, City → Restrict, Region → Restrict |
| CartConfiguration | Carts | UserId (Unique) | User → Cascade |
| CartItemConfiguration | CartItems | CartId, ProductId | Cart → Cascade, Product → Restrict |
| CartItemOptionConfiguration | CartItemOptions | CartItemId | CartItem → Cascade, ProductOption → Restrict |
| OrderConfiguration | Orders | OrderNumber (Unique), UserId, OrderStatus, PaymentStatus, CreatedDate | User → Restrict, Coupon → SetNull |
| OrderItemConfiguration | OrderItems | OrderId, ProductId | Order → Cascade, Product → Restrict |
| OrderItemOptionConfiguration | OrderItemOptions | OrderItemId | OrderItem → Cascade, ProductOption → Restrict |
| PaymentConfiguration | Payments | OrderId, PaymentStatus | Order → Cascade |
| CouponConfiguration | Coupons | Code (Unique), IsActive | — |
| ReviewConfiguration | Reviews | (UserId, ProductId) (Unique), ProductId, IsApproved | User → Cascade, Product → Cascade |

نکات مهم:
- تمام فیلدهای پولی با `HasPrecision(18, 2)` تعریف شدند؛ `Latitude`/`Longitude` با `HasPrecision(9, 6)`.
- رشته‌ها دارای `HasMaxLength` محدود شدند.
- `Product.PreparationTime` دارای `HasDefaultValue(15)` است.
- `Carts.UserId` یکتا (هر کاربر یک سبد فعال)، `Orders.OrderNumber` یکتا و `Coupons.Code` یکتا هستند.

### 5. Seed Data

از طریق `DbInitializer` (`Infrastructure/Identity/DbInitializer.cs`) و اینترفیس `IDbInitializer`:

- **Roles**: Admin، Staff، Customer
- **Users** (با PasswordHasher واقعی Identity):

| نقش | Username | Password | FullName |
|---|---|---|---|
| Admin | admin | Admin@12345 | مدیر سیستم |
| Staff | staff | Staff@12345 | کارمند رستوران |

- **Categories**: پیتزا، برگر، کباب، نوشیدنی (با DisplayOrder و ImageFileName)
- **Cities & Regions**: تهران (۳ منطقه با هزینه ارسال ۳۰/۳۵/۴۰ هزار) و مشهد (۲ منطقه با هزینه ارسال ۲۵/۳۰ هزار)

Seedها Idempotent هستند (قبل از درج، وجود داده بررسی می‌شود).

### 6. Migration و اعمال روی Database

- Migration: `20261222090911_InitialCreate` (همراه با `ApplicationDbContextModelSnapshot`)
- تعداد جدول‌های ساخته‌شده: **۲۳** (۱۶ جدول دامنه + ۷ جدول Identity)
- اعمال Migration و Seed در `Program.cs` هنگام Startup انجام می‌شود:
  - `context.Database.MigrateAsync()` سپس `IDbInitializer.InitializeAsync()`
- Connection String در `appsettings.json`:

```
Server=.;Database=RestaurantDB;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true
```

## تصمیمات مهم

- **Identity با کلید int**: `User`/`Role` از `IdentityUser<int>` / `IdentityRole<int>` ارث‌بری می‌کنند و `ApplicationDbContext` از `IdentityDbContext<User, Role, int>` مشتق شده است.
- **جدول‌های Identity بدون پیشوند AspNet**: با `ToTable(...)` در `OnModelCreating` نام‌گذاری شدند (Users, Roles, …).
- **Cart.UserId یکتا**: طبق قاعده «هر کاربر فقط یک سبد خرید فعال» با Index یکتا پیاده‌سازی شد.
- **حذف نرم**: فیلد `IsDeleted` در `BaseEntity` لحاظ شد (Global Query Filter در این فاز فعال نشد).
- **FileManager چندمنظوره**: ارتباط FK فقط برای `EntityType.Product` تعریف شد (اختیاری) و Index ترکیبی `(EntityType, EntityId)` برای سایر انواع فایل‌ها استفاده می‌شود.
- **حذف Cascade محافظه‌کارانه**: FKهای مربوط به `Product` و `User` در Orders/Carts با `Restrict` تعریف شدند تا از حذف ناخواسته داده‌های سفارش جلوگیری شود.

## Verification

### Build

```
dotnet build FoodOrderingPlatform.slnx
Build succeeded.
    0 Error(s)
```

### Database State (از Log اجرای برنامه)

- `No migrations were applied. The database is already up to date.` → Migration اعمال شده است.
- `Role 'Admin' created` ، `Role 'Staff' created` ، `Role 'Customer' created`
- `User 'admin' created with role 'Admin'` ، `User 'staff' created with role 'Staff'`
- `Default categories seeded: 4`
- `Default cities and regions seeded`
- `Now listening on: http://localhost:5000` (Application started بدون خطا)

## Completion Criteria - تأیید شده

- [x] تمام Entityها و Enumهای موردنیاز پیاده‌سازی شده باشند (۱۸ Entity + ۲ Identity + ۵ Enum)
- [x] `ApplicationDbContext` و Configurationها ایجاد شده باشند (۱۶ Configuration)
- [x] Relationships، Constraints و Indexes مطابق Data Model پیاده‌سازی شده باشند
- [x] Seed Data ایجاد شده باشد (Roles، Users، Categories، Cities، Regions)
- [x] Initial Migration با موفقیت ایجاد شده باشد (`20261222090911_InitialCreate`)
- [x] Database با موفقیت به‌روزرسانی شده باشد (اعمال Migration + Seed روی `RestaurantDB`)

## References

- [domain-foundation.md](file:///d:/دوره%20های%20من/هوش%20مصنوعی/CodingWithAI-3e43d9d11e809818f35eaf389d661da93f98906f/Projects/FoodOrderingPlatform/Context/feature-specs/domain-foundation.md)
- [project-overview.md](file:///d:/دوره%20های%20من/هوش%20مصنوعی/CodingWithAI-3e43d9d11e809818f35eaf389d661da93f98906f/Projects/FoodOrderingPlatform/Context/project-overview.md)
- [coding-conventions.md](file:///d:/دوره%20های%20من/هوش%20مصنوعی/CodingWithAI-3e43d9d11e809818f35eaf389d661da93f98906f/Projects/FoodOrderingPlatform/Context/coding-conventions.md)
- [ApplicationDbContext.cs](file:///d:/دوره%20های%20من/هوش%20مصنوعی/CodingWithAI-3e43d9d11e809818f35eaf389d661da93f98906f/Projects/FoodOrderingPlatform/src/FoodOrderingPlatform.Infrastructure/Data/ApplicationDbContext.cs)
- [DbInitializer.cs](file:///d:/دوره%20های%20من/هوش%20مصنوعی/CodingWithAI-3e43d9d11e809818f35eaf389d661da93f98906f/Projects/FoodOrderingPlatform/src/FoodOrderingPlatform.Infrastructure/Identity/DbInitializer.cs)
