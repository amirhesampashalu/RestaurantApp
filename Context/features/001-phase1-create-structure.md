# 001 - Phase 1: Create Project Structure (Clean Architecture)

## Feature Name

Phase1 - ایجاد ساختار پروژه بر اساس معماری Clean

## Status

Completed

## Completion Date

2026-12-21

## Overview

در این Feature، ساختار اولیه پروژه بر اساس معماری Clean Architecture ایجاد شد.
هدف، ایجاد Solution و Projectهای موردنیاز و آمادهسازی ساختار پایه پروژه برای توسعه Featureهای بعدی بود.

## Implementation Details

### Projectها

| پروژه | TargetFramework | وابستگی |
|---|---|---|
| FoodOrderingPlatform.Domain | net9.0 | بدون وابستگی (هسته مستقل) |
| FoodOrderingPlatform.Application | net9.0 | → Domain |
| FoodOrderingPlatform.Infrastructure | net9.0 | → Domain + Application |
| FoodOrderingPlatform.Web | net9.0 (Microsoft.NET.Sdk.Web) | → Domain + Application + Infrastructure |

مسیر: `src/FoodOrderingPlatform.{Layer}/` — Solution: `FoodOrderingPlatform.slnx`

### Packageها (متمرکز در Directory.Build.props)

- **Infrastructure**: EF Core SqlServer 9.0.4، EF Core Tools 9.0.4، AspNetCore.Identity.EntityFrameworkCore 9.0.4، Newtonsoft.Json 13.0.3
- **Web**: Serilog.AspNetCore 8.0.0، Serilog.Sinks.Console 5.0.0، Serilog.Sinks.File 5.0.0، Serilog.Sinks.MSSqlServer 6.3.0، FluentValidation.AspNetCore 11.3.0، Mvc.Razor.RuntimeCompilation 9.0.4

### ساختار Folderها

- **Domain**: `Entities/`, `Enums/`, `Exceptions/`
- **Application**: `Abstractions/Repositories/`, `Abstractions/Services/`, `DTOs/`, `Services/`, `Common/Mappings/`, `Common/Helpers/`, `Common/Extensions/`
- **Infrastructure**: `Data/Configurations/`, `Repositories/`, `Identity/`, `Services/`, `Migrations/`, `Logging/`
- **Web**: `Controllers/`, `Views/` (Shared/_Layout + _ViewImports + _ViewStart)، `Areas/Customer|Admin|Staff` (Controllers + Views)، `ViewModels/`، `wwwroot/` (css/js/lib/bootstrap/jquery + `uploads/products|categories|banners|avatars`)
- پوشهها با فایلهای placeholder (`.gitkeep.cs`) حفظ شدند؛ Business Logic عمداً پیادهسازی نشد.

### فایلهای پایه Web

- `Program.cs`: Serilog Bootstrap Logger + ReadFrom.Configuration، AddControllersWithViews + AddRazorRuntimeCompilation، ExceptionHandler/HSTS در Production، UseAuthentication/UseAuthorization، Routing دوگانه (`areas` با `{area:exists}` + default)
- `appsettings.json`: ConnectionString (`FoodOrderingDb`)، Serilog (Console + File rolling روزانه، 30 روز نگهداری)، Identity Policy (Password 8 کاراکتر، Lockout 5 تلاش / 15 دقیقه)، FileUpload (Max 5MB، jpg/jpeg/png/gif/webp)، Cache Expiration
- `appsettings.Development.json`: LogLevel Debug برای Serilog
- `Properties/launchSettings.json`: پروفایلهای http (5000) / https (5001) / IIS Express
- `Controllers/HomeController.cs` + Views (Index، Error) + `_Layout.cshtml` با `dir="rtl" lang="fa"`

## تصمیمات مهم

- **.NET 9 بهجای .NET 10**: روی سیستم فقط SDK 9.0.203 نصب بود و طبق تصمیم کاربر («کل ساختار پروژه رو با دات نت 9 بنویسیم از این جا به بعد»)، کل ساختار با net9.0 و نسخه پکیجهای سازگار 9.x ایجاد شد. (انحراف آگاهانه از spec اولیه)
- **نسخه Serilog Sinks 5.0.0**: نسخه 4.2.0 برای Sinks Console/File روی NuGet موجود نبود (NU1603)؛ به 5.0.0 ارتقا یافت.
- **ErrorViewModel**: فایل قالب `Views/Shared/Error.cshtml` به `FoodOrderingPlatform.Web.Models.ErrorViewModel` نیاز داشت؛ با افزودن `@using FoodOrderingPlatform.Web.Models` به `_ViewImports.cshtml` حل شد.
- **AddRazorRuntimeCompilation**: باید روی `IMvcBuilder` زنجیر شود نه مستقیم روی `IServiceCollection`.

## Build Result

```
dotnet build FoodOrderingPlatform.slnx
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

## Completion Criteria - تأیید شده

- [x] Solution ایجاد شده باشد (FoodOrderingPlatform.slnx موجود و سالم)
- [x] تمام Projectهای تعریفشده ایجاد شده باشند (۴ پروژه)
- [x] Referenceهای بین Projectها مطابق معماری باشند (Domain مستقل؛ Web→Infrastructure→Application→Domain)
- [x] ساختار Folderها مطابق استاندارد پروژه باشد
- [x] Solution بدون خطا Build شود (0 Error / 0 Warning)

## References

- [create-structure.md](file:///d:/دوره%20های%20من/هوش%20مصنوعی/CodingWithAI-3e43d9d11e809818f35eaf389d661da93f98906f/Projects/FoodOrderingPlatform/Context/feature-specs/create-structure.md)
- [project-overview.md](file:///d:/دوره%20های%20من/هوش%20مصنوعی/CodingWithAI-3e43d9d11e809818f35eaf389d661da93f98906f/Projects/FoodOrderingPlatform/Context/project-overview.md)
