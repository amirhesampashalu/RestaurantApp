# Current Feature

## Feature Name

Phase2 - Domain Entities and EF Core

## Status

Completed

## Goals

در این Feature، Domain Entities و Enumهای پروژه طبق Data Model تعریف میشوند و زیرساخت EF Core شامل ApplicationDbContext، Fluent API Configurations، Seed Data و Initial Migration پیادهسازی و روی SQL Server اعمال میشود.

## Requirements

- پیادهسازی Domain Entities و Enumهای موردنیاز طبق Data Model در `project-overview.md`
- ایجاد و پیکربندی `ApplicationDbContext` و `DbSet`ها
- تعریف Fluent API Configurations و Relationships (PK/FK/Delete Behavior/MaxLength/Precision)
- تعریف Constraints و Indexes موردنیاز (Coupon.Code, User.Mobile, Product.CategoryId, Order.UserId, Order.OrderStatus)
- ایجاد Seed Data اولیه (Roles, Admin User, Categories, Cities, Regions)
- ایجاد Initial Migration و اجرای `Update-Database`

## Completion Criteria

- تمام Entityها و Enumهای موردنیاز پیادهسازی شده باشند.
- `ApplicationDbContext` و Configurationها ایجاد شده باشند.
- Relationships، Constraints و Indexes مطابق Data Model پیادهسازی شده باشند.
- Seed Data ایجاد شده باشد.
- Initial Migration با موفقیت ایجاد شده باشد.
- Database با موفقیت بهروزرسانی شده باشد.

## References

- [domain-foundation.md](file:///d:/دوره%20های%20من/هوش%20مصنوعی/CodingWithAI-3e43d9d11e809818f35eaf389d661da93f98906f/Projects/FoodOrderingPlatform/Context/feature-specs/domain-foundation.md)
- [project-overview.md](file:///d:/دوره%20های%20من/هوش%20مصنوعی/CodingWithAI-3e43d9d11e809818f35eaf389d661da93f98906f/Projects/FoodOrderingPlatform/Context/project-overview.md)
- [coding-conventions.md](file:///d:/دوره%20های%20من/هوش%20مصنوعی/CodingWithAI-3e43d9d11e809818f35eaf389d661da93f98906f/Projects/FoodOrderingPlatform/Context/coding-conventions.md)

## Completed Feature Archive

- [001-phase1-create-structure.md](file:///d:/دوره%20های%20من/هوش%20مصنوعی/CodingWithAI-3e43d9d11e809818f35eaf389d661da93f98906f/Projects/FoodOrderingPlatform/Context/features/001-phase1-create-structure.md)
- [phase-2-feature-1-domain-entities-and-ef-core.md](file:///d:/دوره%20های%20من/هوش%20مصنوعی/CodingWithAI-3e43d9d11e809818f35eaf389d661da93f98906f/Projects/FoodOrderingPlatform/Context/features/phase-2-feature-1-domain-entities-and-ef-core.md)
- [phase-3-feature-1-admin-layout-and-dashboard-ui.md](file:///d:/Camtasia/Coding%20With%20AI/%D9%85%D8%B3%D8%AA%D9%86%D8%AF%D8%A7%D8%AA/CodingWithAI/Projects/FoodOrderingPlatform/Context/features/phase-3-feature-1-admin-layout-and-dashboard-ui.md)
- [phase-4-feature-1-admin-authentication-authorization.md](file:///d:/Camtasia/Coding%20With%20AI/%D9%85%D8%B3%D8%AA%D9%86%D8%AF%D8%A7%D8%AA/CodingWithAI/Projects/FoodOrderingPlatform/Context/features/phase-4-feature-1-admin-authentication-authorization.md)

## Notes

- **2026-12-21**: فیچر Phase 1 با **.NET 9** (بهجای .NET 10 طبق تصمیم کاربر) پیادهسازی شد چون فقط SDK 9.0.203 روی سیستم نصب است. نسخه پکیجها مطابق SDK 9 بهروز شد (EF Core 9.0.4, Serilog Sinks 5.0.0).
- **2026-12-22**: اتصال دیتابیس روی SQL Server لوکال کاربر: `Server=.;Database=RestaurantDB;Trusted_Connection=True` (بدون User/Pass).

## Seed Users (Phase 4)

برای تست دسترسیها کاربران پیشفرض زیر Seed میشوند (هاش شده، Plain Text فقط برای تست):

| نقش      | Username      | Password          | FullName          | Email                   |
|----------|---------------|-------------------|-------------------|-------------------------|
| Admin    | admin         | Admin@12345       | مدیر سیستم        | admin@restaurant.local  |
| Staff    | staff         | Staff@12345       | کارمند رستوران    | staff@restaurant.local  |

## History

- **2026-08-28**: شروع Phase 4 Admin Authentication & Authorization. ساخت DbInitializer/IDbInitializer (Seed Roles Customer/Staff/Admin + RoleClaims 7+4 + 2 کاربر با PasswordHasher واقعی Identity روی دیتابیس 45.149.77.186,1433). ConfigureApplicationCookie با Login/Logout/AccessDenied pathهای Admin Area. 3 Policy سفارشی RequireAdminRole/RequireAdminOrStaff/AdminAreaAccess. دو MVC Convention (AdminAreaAuthorizationConvention + RequireAdminAreaAuthorizeFilter) برای AllowAnonymous روی Login/AccessDenied و Authorize خودکار روی بقیه Admin Controllers. AccountController 5 اکشن (Login GET/POST + Logout GET/POST + AccessDenied). View مستقل Login (Layout=null، Dark/Light Theme inline Toggle، Show/Hide Password، Loading State، Shake Animation، Inline Error، AntiForgeryToken، Responsive RTL). View مستقل AccessDenied (403 + Info Grid Username/Role/Required + 2 CTA). فعالسازی Authorize(Roles=Admin) روی AdminBaseController. _AdminLayout جدید با inject SignInManager/UserManager برای نمایش نام کاربری واقعی/حرف اول آواتار/Role Badge فارسی + Logout Form POST (با Confirm در admin.js بهروز شده). Build: 0 Error. Archive: phase-4-feature-1-admin-authentication-authorization.md. Integrated Browser Tests: Unauth→Login Redirect (returnUrl حفظ شد)، Staff→AccessDenied، Admin→Dashboard (83 node رندر کامل)، Logout→Login (cookie sign-out واقعی).
