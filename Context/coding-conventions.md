# Coding Standards

این سند قوانین و استانداردهای کدنویسی پروژه را مشخص می‌کند.

این استانداردها باید در تمام کدهای جدید، Featureها، Bug Fixها، Refactoringها و تغییرات کد موجود رعایت شوند.

> **Scope:** این فایل مشخص می‌کند **کد چگونه باید نوشته شود**.
> اطلاعات مربوط به هدف پروژه، Technology Stack، ساختار کلی پروژه، Featureها و تصمیمات معماری در `project-overview.md` قرار دارند.

---

# 1. General Coding Principles

## Clean Code

* کد باید ساده، خوانا، قابل نگهداری و قابل تست باشد.
* هر Class باید یک مسئولیت مشخص داشته باشد.
* هر Method باید یک وظیفه مشخص انجام دهد.
* از Methodهای بسیار بزرگ و پیچیده خودداری کنید.
* از Duplicate Code جلوگیری کنید.
* از Magic Number و Magic String خودداری کنید.
* نام‌گذاری باید واضح و معنادار باشد.
* کد باید تا حد امکان Self-Documenting باشد.
* از Comment برای توضیح کد نامفهوم استفاده نکنید؛ ابتدا کد را خواناتر کنید.
* Comment فقط برای توضیح Business Rule یا تصمیم فنی غیر بدیهی استفاده شود.

## SOLID

اصول SOLID باید در طراحی و پیاده‌سازی رعایت شوند:

* Single Responsibility Principle
* Open/Closed Principle
* Liskov Substitution Principle
* Interface Segregation Principle
* Dependency Inversion Principle

از ایجاد Abstraction غیرضروری خودداری کنید.

## DRY

* منطق تکراری نباید در چند نقطه پیاده‌سازی شود.
* قبل از ایجاد Utility، Helper، Service یا Method جدید، قابلیت‌های موجود بررسی شوند.
* DRY نباید باعث ایجاد Abstraction پیچیده و غیرضروری شود.

## KISS

* برای مسائل ساده از راهکارهای پیچیده استفاده نکنید.
* ساده‌ترین راهکار قابل نگهداری را انتخاب کنید.

## YAGNI

* قابلیت‌هایی که در Requirement فعلی مورد نیاز نیستند پیاده‌سازی نشوند.
* از ایجاد Framework، Abstraction یا Extension صرفاً برای نیازهای احتمالی آینده خودداری شود.

---

# 2. Architecture Rules

پروژه از **Clean Architecture** استفاده می‌کند. ساختار و Technology Stack پروژه در `project-overview.md` تعریف شده است.

قوانین زیر باید رعایت شوند:

## Dependency Direction

* Dependencyها باید به سمت لایه‌های داخلی حرکت کنند.
* Domain نباید به Application، Infrastructure یا Presentation وابسته باشد.
* Application نباید به Implementationهای Infrastructure وابسته باشد.
* Infrastructure می‌تواند Interfaceهای تعریف‌شده در Application را پیاده‌سازی کند.
* Presentation نباید مستقیماً مسئول Business Logic باشد.

## Domain

* Business Rules مرتبط با Domain در Domain قرار گیرند.
* Domain نباید به ASP.NET Core یا EF Core وابسته باشد.
* Domain نباید به SQL Server یا جزئیات Database وابسته باشد.

## Application

* Use Caseها و Application Logic در Application قرار گیرند.
* Interfaceهای مورد نیاز Infrastructure در این Layer تعریف شوند.
* Application نباید مستقیماً به Database Implementation وابسته شود.

## Infrastructure

* Implementationهای مربوط به Database و External Services در Infrastructure قرار گیرند.
* جزئیات تکنولوژی Infrastructure نباید به Domain نشت کند.

## Presentation

* Controllerها باید Thin باشند.
* Business Logic داخل Controller قرار نگیرد.
* Presentation باید از Application برای اجرای Use Caseها استفاده کند.

---

# 3. C# Standards

## Naming

از استانداردهای رایج C# استفاده کنید:

* Class: `PascalCase`
* Method: `PascalCase`
* Property: `PascalCase`
* Local Variable: `camelCase`
* Parameter: `camelCase`
* Interface: با `I` شروع شود.

مثال:

```csharp
public interface IOrderService
{
    Task<OrderDto> GetByIdAsync(int id);
}
```

## General

* از Nullable Reference Types استفاده شود.
* از `var` زمانی استفاده شود که Type از Context به‌وضوح مشخص باشد.
* برای مقادیر ثابت از `const` استفاده شود.
* از Magic Number و Magic String جلوگیری شود.
* Classها و Methodها باید تا حد امکان کوچک و متمرکز باشند.
* از Abstraction غیرضروری خودداری شود.

## Async/Await

* عملیات I/O مانند Database و HTTP باید Async باشند.
* از `.Result` و `.Wait()` استفاده نشود.
* از `async void` به‌جز Event Handlerها استفاده نشود.
* برای عملیات Async از APIهای Async واقعی استفاده شود.
* برای تبدیل عملیات Sync به Async صرفاً از `Task.Run` استفاده نکنید.

## Exception Handling

* Exception فقط در جایی Catch شود که امکان Handle کردن آن وجود دارد.
* Empty Catch Block ممنوع است.
* از Exception برای کنترل Flow عادی برنامه استفاده نشود.
* Exceptionهای غیرمنتظره باید Log شوند.
* اطلاعات حساس نباید در Exception Message یا Log قرار گیرند.

---

# 4. ASP.NET Core MVC Standards

* Controllerها باید Thin باشند.
* Business Logic داخل Controller قرار نگیرد.
* Use Caseها از طریق Application Layer اجرا شوند.
* Dependency Injection استفاده شود.
* Dependencyها از طریق Constructor Injection دریافت شوند.
* از Service Locator استفاده نشود.
* Entityهای Database مستقیماً به View ارسال نشوند.
* برای Viewها از ViewModel استفاده شود.
* Inputها باید Server-side Validation شوند.
* Actionهای I/O باید Async باشند.
* Configuration از Configuration System دریافت شود.
* Secretها و Connection Stringهای حساس Hard-code نشوند.

## Controller

Controller باید عمدتاً مسئول موارد زیر باشد:

1. دریافت Request
2. اعتبارسنجی ورودی
3. فراخوانی Application
4. آماده‌سازی Response/View

Business Logic نباید در Controller قرار گیرد.

---

# 5. Entity Framework Core Standards

EF Core باید مطابق ساختار معماری پروژه در Layer مربوط به Infrastructure استفاده شود.

## Query

* فقط داده‌های مورد نیاز دریافت شوند.
* از Query کردن غیرضروری Database خودداری شود.
* برای Queryهای Read-Only از `AsNoTracking()` استفاده شود.
* `Include()` فقط زمانی استفاده شود که Related Data واقعاً مورد نیاز باشد.
* از N+1 Query جلوگیری شود.
* از Materialization زودهنگام Query با `ToList()` یا روش‌های مشابه خودداری شود.
* تا حد امکان Filtering، Sorting و Projection در Database انجام شود.

## Projection

در صورت نیاز به تعداد محدودی از Propertyها، به‌جای دریافت Entity کامل، از Projection مناسب استفاده شود.

## Database Operations

* برای عملیات Database از Async APIها استفاده شود.
* از `SaveChangesAsync()` استفاده شود.
* Transaction فقط در صورت نیاز واقعی استفاده شود.
* Transactionها تا حد امکان کوتاه باشند.

## Migrations

* Migration فقط برای تغییرات واقعی Schema ایجاد شود.
* قبل از ایجاد Migration جدید، Migrationهای موجود بررسی شوند.
* Migration غیرمرتبط با Task فعلی ایجاد نشود.

---

# 6. SQL Server Standards

## Query

* از `SELECT *` خودداری شود.
* فقط Columnهای مورد نیاز انتخاب شوند.
* Queryها باید Parameterized باشند.
* از SQL Injection جلوگیری شود.
* Queryهای پیچیده و کند باید از نظر Execution Plan بررسی شوند.

## Index

* Index برای Columnهایی که به‌صورت مکرر در `WHERE`، `JOIN` یا `ORDER BY` استفاده می‌شوند باید بر اساس نیاز واقعی بررسی شود.
* قبل از ایجاد Index جدید، Query و Execution Plan بررسی شود.
* از ایجاد Index غیرضروری خودداری شود.
* تعداد زیاد Index می‌تواند عملیات `INSERT`، `UPDATE` و `DELETE` را کند کند.

## Transactions

* Transactionها باید تا حد امکان کوتاه باشند.
* از Lock طولانی‌مدت جلوگیری شود.
* Isolation Level متناسب با نیاز انتخاب شود.

## Performance

* Performance باید بر اساس Measurement واقعی بررسی شود.
* برای Queryهای حجیم، Execution Plan بررسی شود.
* از N+1 Query جلوگیری شود.
* برای داده‌های حجیم از Pagination مناسب استفاده شود.
* از Cursor تا حد امکان اجتناب شود.

---

# 7. JavaScript Standards

* از Modern JavaScript و ES6+ استفاده شود.
* از `const` به‌صورت پیش‌فرض استفاده شود.
* در صورت نیاز به تغییر مقدار از `let` استفاده شود.
* از `var` استفاده نشود.
* از Global Variable غیرضروری خودداری شود.
* Functionها باید کوچک و دارای مسئولیت مشخص باشند.
* از Promise و `async/await` برای عملیات Async استفاده شود.
* از Callbackهای تو در تو و غیرضروری خودداری شود.

---

# 8. Fetch API Standards

برای ارتباط Client با Server از Fetch API استفاده شود.

قوانین:

* `response.ok` بررسی شود.
* HTTP Errorها باید Handle شوند.
* Network Errorها باید Handle شوند.
* برای عملیات Async از `async/await` استفاده شود.
* کدهای تکراری Fetch در Utility یا Service مناسب قرار گیرند.
* Response بر اساس Content Type مورد انتظار پردازش شود.
* اطلاعات حساس در JavaScript Hard-code نشود.

مثال:

```javascript
async function loadOrders() {
    const response = await fetch('/orders');

    if (!response.ok) {
        throw new Error('Failed to load orders.');
    }

    return await response.json();
}
```

---

# 9. HTML Standards

* از Semantic HTML استفاده شود.
* از عناصر مناسب مانند `header`، `nav`، `main`، `section`، `article` و `footer` استفاده شود.
* از `div` به‌عنوان جایگزین همه عناصر استفاده نشود.
* Formها باید Label مناسب داشته باشند.
* Accessibility رعایت شود.
* ساختار HTML باید خوانا و منظم باشد.
* Attributeهای HTML باید صحیح و معنادار باشند.

---

# 10. CSS Standards

* CSS باید سازمان‌یافته و قابل نگهداری باشد.
* از تکرار غیرضروری جلوگیری شود.
* Naming Convention ثابت استفاده شود.
* از `!important` تا حد امکان استفاده نشود.
* Inline Style فقط در موارد ضروری استفاده شود.
* از Selectorهای بیش از حد پیچیده خودداری شود.
* Responsive Design رعایت شود.
* Styleهای مربوط به Componentها تا حد امکان از یکدیگر جدا باشند.

---

# 11. Security Standards

امنیت باید در تمام بخش‌های Application در نظر گرفته شود.

## Input Validation

* تمام Inputهای User باید Validate شوند.
* به Client-side Validation اعتماد نشود.
* Server-side Validation الزامی است.

## SQL Injection

* از Parameterized Query استفاده شود.
* Input کاربر مستقیماً داخل SQL Query قرار نگیرد.

## Authentication & Authorization

* Authorization باید در Server enforce شود.
* به مخفی کردن Elementهای UI برای جلوگیری از دسترسی غیرمجاز اعتماد نشود.
* هر Operation حساس باید Authorization مناسب داشته باشد.

## Secrets

موارد زیر نباید در Source Code قرار گیرند:

* Password
* API Key
* Token
* Secret
* Connection String حساس

---

# 12. Performance Standards

Performance Optimization باید بر اساس Measurement انجام شود.

فرآیند:

```text
Measure
   ↓
Identify Bottleneck
   ↓
Optimize
   ↓
Measure Again
```

* از Premature Optimization خودداری شود.
* قبل از Optimization، Bottleneck شناسایی شود.
* داده بیشتر از نیاز دریافت نشود.
* Query غیرضروری ایجاد نشود.
* از Async I/O استفاده شود.
* در صورت نیاز از Caching مناسب استفاده شود.
* Performance نباید صرفاً بر اساس حدس ارزیابی شود.

---

# 13. Testing Standards

کد باید Testable طراحی شود.

## Unit Test

برای Business Logic و رفتارهای مستقل از Infrastructure از Unit Test استفاده شود.

## Integration Test

برای بررسی تعامل واقعی بین Componentها، مانند Application، Database و Infrastructure، از Integration Test استفاده شود.

## Testability

* Dependencyها باید قابل جایگزینی باشند.
* Business Logic نباید مستقیماً به Infrastructure وابسته باشد.
* Methodها و Classها باید مسئولیت مشخص داشته باشند.
* از ایجاد Static Dependency غیرضروری خودداری شود.

---

# 14. Git & Code Changes

* هر تغییر باید Scope مشخص داشته باشد.
* تغییرات غیرمرتبط با Task انجام نشود.
* از تغییرات بزرگ و غیرضروری خودداری شود.
* Commitها باید کوچک و معنادار باشند.
* قبل از Commit، Build و Test مناسب اجرا شود.
* Debug Code و Temporary Code نباید Commit شوند.
* فایل و Dependency غیرضروری ایجاد نشود.
* قبل از تغییر کد موجود، Implementation فعلی بررسی شود.
* کد سالم بدون دلیل Rewrite نشود.
* Refactoring نباید بدون نیاز واقعی Scope یک Feature را افزایش دهد.

---

# 15. AI Development Rules

هنگام استفاده از AI برای توسعه پروژه:

1. ابتدا `project-overview.md` و Contextهای مرتبط را بررسی کن.
2. ساختار فعلی پروژه را قبل از تغییر بررسی کن.
3. فایل‌های مرتبط با Task را شناسایی کن.
4. قبل از ایجاد Class، Service، Helper یا Utility جدید، Implementationهای موجود را بررسی کن.
5. استانداردهای این فایل را رعایت کن.
6. Architecture موجود را بدون دلیل تغییر نده.
7. از Duplicate Code جلوگیری کن.
8. از Design Pattern فقط زمانی استفاده کن که واقعاً مناسب مسئله باشد.
9. برای مسئله ساده، راهکار پیچیده ایجاد نکن.
10. Dependency جدید فقط در صورت نیاز واقعی اضافه کن.
11. تغییرات را در Scope مربوط به Task نگه دار.
12. کدهای غیرمرتبط با Task را تغییر نده.
13. پس از پیاده‌سازی، Build و Test مناسب را اجرا کن.
14. Build Error، Test Failure و Warningهای مهم را بررسی کن.
15. قبل از اعلام اتمام Task، Implementation را با این Coding Standards تطبیق بده.

---

# 16. Priority

در صورت وجود تعارض بین استانداردها، اولویت به ترتیب زیر است:

1. Security
2. Correctness
3. Architecture
4. Maintainability
5. Testability
6. Performance
7. Simplicity
8. Coding Style

این استانداردها باید در تمام Featureها، Bug Fixها، Refactoringها و تغییرات کد پروژه رعایت شوند.
