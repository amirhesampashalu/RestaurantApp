# Phase 4 - Admin Authentication & Authorization

## Overview

پیاده‌سازی سیستم Authentication و Authorization برای پنل مدیریت با استفاده از ASP.NET Core Identity و Cookie Authentication.

در این فاز دسترسی به Admin Area فقط برای کاربران مجاز امکان‌پذیر خواهد بود و زیرساخت Authentication و Authorization به‌گونه‌ای ایجاد می‌شود که در Phaseهای بعدی قابلیت توسعه به Role و Permissionهای مختلف را داشته باشد.

این فاز باید بدون وابستگی به Business Featureهای پنل Admin پیاده‌سازی شود.

## Goals

* ایجاد Login برای Admin
* محافظت از تمام صفحات Admin
* جلوگیری از دسترسی کاربران غیرمجاز به Admin Area
* پیاده‌سازی Logout
* مدیریت Session و Authentication Cookie
* ایجاد Role پایه برای Admin
* آماده‌سازی Authorization برای توسعه Permissionهای آینده
* نمایش پیام مناسب برای خطاهای Authentication و Authorization

## Requirements

### Authentication

* استفاده از ASP.NET Core Identity در صورت وجود Identity در پروژه
* استفاده از Cookie Authentication برای Admin Panel
* ایجاد صفحه Login مستقل برای Admin
* امکان ورود با Username  مطابق ساختار User موجود
* اعتبارسنجی اطلاعات ورود
* نمایش پیام مناسب در صورت ورود ناموفق
* ایجاد Authentication Cookie پس از ورود موفق
* Redirect کاربر پس از Login موفق به Admin Dashboard
* جلوگیری از دسترسی مستقیم کاربر غیرمجاز به صفحات Admin
* Logout امن کاربر
* حذف Authentication Cookie هنگام Logout
* مدیریت Expiration و Security مربوط به Cookie مطابق تنظیمات پروژه

### Admin Login UI

ایجاد صفحه Login مستقل از Admin Layout اصلی.

صفحه Login شامل:

* Logo / Brand
* Username 
* Password
* Login Button
* نمایش Validation Error
* نمایش Authentication Error
* Loading State هنگام ارسال فرم
* Responsive Design
* RTL
* Dark Mode مطابق Theme اصلی پروژه

Login Page نباید Sidebar و Topbar مربوط به Admin Layout را نمایش دهد.

### Authorization

* محافظت از Admin Area با `[Authorize]`
* کاربران Unauthenticated نباید بتوانند صفحات Admin را مشاهده کنند.
* کاربران Authenticated بدون Role مناسب نباید به صفحات Admin دسترسی داشته باشند.
* ایجاد Role پایه `Admin`
* اختصاص Role مناسب به Admin User
* تعریف Authorization Policy در صورت نیاز
* آماده‌سازی ساختار برای Permissionهای آینده

### Admin Role

در این فاز حداقل Role زیر وجود داشته باشد:

```text
Admin
```

ساختار باید به‌گونه‌ای باشد که در آینده امکان اضافه شدن Roleهای دیگر وجود داشته باشد:

```text
Admin
Manager
Operator
```

در صورت نیاز آینده.

### Access Flow

```text
User
  ↓
/Admin
  ↓
Authenticated?
  ├── No → /Admin/Login
  │
  └── Yes
        ↓
      Admin Role?
        ├── No → Access Denied
        │
        └── Yes → Admin Dashboard
```

### Unauthorized / Access Denied

برای کاربران Authenticated که Role مناسب ندارند:

* ایجاد صفحه Access Denied
* نمایش پیام مناسب
* عدم نمایش اطلاعات حساس
* امکان بازگشت به صفحه مناسب

برای کاربران Unauthenticated:

* Redirect به Admin Login

### Security

* عدم ذخیره Password به‌صورت Plain Text
* استفاده از Password Hashing ارائه‌شده توسط ASP.NET Core Identity
* فعال بودن HTTPS در Production
* استفاده از Anti-Forgery Token برای فرم Login و Logout در صورت نیاز
* عدم نمایش جزئیات داخلی Authentication Error به کاربر
* جلوگیری از Open Redirect در ReturnUrl
* اعتبارسنجی و Sanitization ورودی‌ها
* رعایت تنظیمات مناسب Cookie Security
* عدم قرار دادن اطلاعات حساس Authentication در Client-side Code

### Admin Area Protection

تمام Controllerهای Admin باید به‌صورت پیش‌فرض محافظت شوند.

نمونه:

```csharp
[Area("Admin")]
[Authorize(Roles = "Admin")]
public class DashboardController : Controller
{
}
```

ساختار Authorization باید طوری طراحی شود که در Phaseهای بعدی نیاز به تکرار یا تغییر گسترده در Controllerها نباشد.

## Architecture

Authentication و Authorization باید در Layer مناسب پروژه قرار بگیرند.

مسئولیت‌ها باید از هم جدا باشند:

```text
Admin Area
    ↓
Controller
    ↓
Application
    ↓
Identity / Infrastructure
```

Controller نباید مسئول پیاده‌سازی منطق Authentication باشد.

Business Logic مربوط به User و Authentication نباید مستقیماً داخل Razor View قرار بگیرد.

## Routing

مسیرهای Admin به‌صورت مشخص تعریف شوند.

نمونه:

```text
/Admin
/Admin/Login
/Admin/Logout
/Admin/AccessDenied
/Admin/Dashboard
```

مسیر دقیق می‌تواند مطابق Routing Convention پروژه تغییر کند.

## Error Handling

موارد زیر باید مدیریت شوند:

* Username/Email نامعتبر
* Password نامعتبر
* User غیرفعال
* User بدون Role مناسب
* Session/Authentication Cookie منقضی‌شده
* Access Denied
* خطای داخلی Authentication

پیام‌های نمایش داده‌شده به کاربر نباید اطلاعات حساس سیستم را افشا کنند.


## Out of Scope

موارد زیر در این فاز پیاده‌سازی نشوند مگر اینکه زیرساخت فعلی پروژه برای آن‌ها ضروری باشد:

* مدیریت کاربران Admin
* CRUD کاربران
* مدیریت Roleها از طریق UI
* Permission Management UI
* Two-Factor Authentication
* Password Reset UI
* Email Verification
* Customer Authentication
* Customer Authorization
* Social Login
* Business Featureهای Admin

این موارد می‌توانند در Phaseهای آینده اضافه شوند.

## Completion Criteria

* صفحه Admin Login پیاده‌سازی شده باشد.
* Login با Authentication واقعی کار کند.
* Authentication Cookie پس از Login موفق ایجاد شود.
* Logout به‌درستی کار کند.
* کاربران Unauthenticated به Login هدایت شوند.
* کاربران بدون Role مناسب به Admin Area دسترسی نداشته باشند.
* Role `Admin` ایجاد و قابل استفاده باشد.
* Admin Dashboard فقط برای Admin قابل دسترسی باشد.
* Access Denied Page وجود داشته باشد.
* Login Page مستقل از Admin Layout باشد.
* RTL به‌صورت کامل رعایت شود.
* Responsive Design رعایت شود.
* Dark/Light Mode مطابق ساختار Phase 1 عمل کند.
* Validation و Error State پیاده‌سازی شده باشد.
* Anti-Forgery و Cookie Security مطابق استاندارد پروژه تنظیم شده باشد.
* Passwordها به‌صورت Plain Text ذخیره نشوند.
* هیچ Business Logic در Controller یا View قرار نگرفته باشد.
* ساختار Authorization برای Permissionهای آینده قابل توسعه باشد.
* پروژه بدون Error با موفقیت Build و Run شود.
* هیچ وابستگی به Bootstrap ایجاد نشده باشد.

## References

* [Project Overview](../project-overview.md)
* [Coding Conventions](../coding-conventions.md)
* [Phase 3 - Admin Layout & Dashboard UI](./admin-dashboard-phase3.md)
