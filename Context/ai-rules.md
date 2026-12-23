# AI Development Rules

این فایل قوانین عمومی و الزامی AI در توسعه پروژه را مشخص می‌کند.
این قوانین در تمام Phaseها و Featureهای پروژه معتبر هستند.

---

## 1. Context

قبل از شروع هر Feature، فایل‌های مرتبط زیر را مطالعه کن:

- `project-guide.md`
- `context/project-overview.md`
- `context/coding-conventions.md`
- `context/current-feature.md` → مشخص‌کننده Feature فعلی

در صورت نیاز، فایل Feature مربوطه را از مسیر زیر مطالعه کن:

- `context/feature-specs/` → محل نگهداری مستندات Featureهای تکمیل‌شده

- قبل از پیاده‌سازی، ساختار فعلی پروژه و کدهای موجود را بررسی کن.
---

## Current Feature

- فقط روی Current Feature تعریف‌شده در `context/current-feature.md` کار کن.
- بدون تکمیل Current Feature وارد Feature بعدی نشو.
- تغییرات خارج از Scope Current Feature انجام نده.
- پس از تکمیل Feature، وضعیت آن را در `current-feature.md` به `Completed` تغییر بده.

---

## 3. Architecture

- ساختار Clean Architecture پروژه را حفظ کن.
- Business Logic را داخل Controller قرار نده.
- Controllerها باید تا حد امکان Thin باشند.
- از Dependency Injection استفاده کن.
- Database Access مستقیماً از Controller انجام نشود.
- از ایجاد Layer، Pattern یا تکنولوژی جدید بدون نیاز واقعی خودداری کن.

---

## 4. Backend

- Backend با ASP.NET Core MVC و Razor Views پیاده‌سازی شود.
- Customer و Admin از ASP.NET Core MVC Areas استفاده کنند.
- Business Logic در Application Layer قرار گیرد.
- Entity Framework Core فقط در Infrastructure استفاده شود.
- DTOها برای انتقال داده بین لایه‌ها استفاده شوند.
- از Async/Await برای عملیات I/O استفاده کن.
- از `.Result` و `.Wait()` استفاده نکن.

---

## 5. Database

- تمام تغییرات Database فقط از طریق EF Core Migration انجام شوند.
- Database Schema را به‌صورت دستی تغییر نده.
- Connection String و Secretها را Hard-Code نکن.
- برای Queryهای Read-Only در صورت امکان از `AsNoTracking()` استفاده کن.
- از N+1 Query و Queryهای غیرضروری جلوگیری کن.

---

## 6. UI

- Admin و Customer UI مستقل از یکدیگر باشند.
- Admin UI با Tailwind CSS پیاده‌سازی شود.
- در Admin از Bootstrap استفاده نشود.
- Admin UI با Razor Views و Area پیاده‌سازی شود.
- تمام UIها RTL و Responsive باشند.
- قبل از ایجاد Component جدید، Componentهای موجود را بررسی و در صورت امکان Reuse کن.
- از Duplicate Markup و Styling غیرضروری جلوگیری کن.
- برای تعاملات Client-Side از ابزارهای تعریف‌شده پروژه مانند Fetch API، SweetAlert2 و Chart.js استفاده کن.

---

## 7. Code Quality

- قبل از ایجاد فایل یا Class جدید، ساختار موجود پروژه را بررسی کن.
- کد موجود را بدون دلیل تغییر نده.
- از Duplicate Code جلوگیری کن.
- از Complexity غیرضروری خودداری کن.
- Naming Convention پروژه را رعایت کن.
- از Magic Number و Magic String غیرضروری جلوگیری کن.
- Refactoring گسترده بدون درخواست انجام نده.

---

## 8. Security

- Authorization و Roleهای تعریف‌شده پروژه را رعایت کن.
- Validation سمت Server الزامی است.
- از AntiForgery برای فرم‌های مناسب استفاده کن.
- اطلاعات حساس مانند Password، Token و API Key را در کد یا Log قرار نده.
- File Uploadها باید از نظر Extension، MIME Type و Size اعتبارسنجی شوند.

---

## 9. Verification

پس از تغییرات مهم:

1. پروژه را Build کن.
2. خطاهای Build را برطرف کن.
3. Testهای مرتبط را اجرا کن.
4. در صورت تغییر UI، صفحه مربوطه را بررسی کن.
5. در صورت تغییر Database، Migration و Database State را بررسی کن.

Feature را فقط زمانی Completed در نظر بگیر که تمام Completion Criteria آن انجام شده باشد.

---

## 10. Scope Control

AI نباید صرفاً بر اساس سلیقه یا پیشنهاد خودش بخش دیگری از پروژه را تغییر دهد.

اگر تغییری خارج از Scope فعلی لازم به نظر می‌رسد:

> ابتدا دلیل و تأثیر آن را اعلام کن و بدون تأیید، آن تغییر را انجام نده.

---

## Final Rule

> **Context را بخوان، Current Feature را بررسی کن، Scope را حفظ کن، از معماری و Conventionهای پروژه پیروی کن، کد موجود را Reuse کن و فقط تغییرات لازم برای Feature فعلی را انجام بده.**