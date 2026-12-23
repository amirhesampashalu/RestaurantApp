# برنامه پیاده‌سازی سیستم سفارش‌دهی رستوران (Food Ordering System)

## ۱. جمع‌بندی مشخصات پروژه

**وضعیت فعلی پروژه**: Greenfield (پوشه پروژه کاملاً خالی است)
**معماری**: Clean Architecture با لایه‌های Domain / Application / Infrastructure / Web
**استک فنی**:
- Backend: ASP.NET Core MVC (.NET 10) + EF Core 10 (Code First)
- Frontend: Razor Views + Tailwind CSS + Fetch API + SweetAlert2 + Chart.js
- احراز هویت: ASP.NET Core Identity
- دیتابیس: SQL Server
- Logging: Serilog
- Caching: IMemoryCache
- استقرار: IIS / Windows Server

---

## ۲. ساختار لایه‌های معماری (Solution & Project Structure)

```
FoodOrderingPlatform.sln
├── src/
│   ├── FoodOrderingPlatform.Domain/          (کلاس‌های Entities, Enums, Exceptions)
│   ├── FoodOrderingPlatform.Application/     (Interfaces, DTOs, Services, UseCases)
│   ├── FoodOrderingPlatform.Infrastructure/  (Implementations, EF Core, Repositories, Identity)
│   └── FoodOrderingPlatform.Web/             (MVC Controllers, Views, ViewModels, wwwroot)
└── tests/ (مراحل بعدی)
```

### ۲.۱ لایه Domain (FoodOrderingPlatform.Domain)
- **Entities**: User, Role, UserRole, Category, Product, ProductOption, FileManager,
  CustomerAddress, Cart, CartItem, CartItemOption, Order, OrderItem, OrderItemOption,
  Payment, Coupon, Review, City, Region
- **Enums**: OrderStatus, PaymentStatus, PaymentMethod, DiscountType, EntityType
- **Exceptions**: Domain exceptions مخصوص لایه

### ۲.۲ لایه Application (FoodOrderingPlatform.Application)
- **Abstractions/Repositories**: IRepository<T>, IUnitOfWork, و interfaceهای مخصوص هر Entity
- **Abstractions/Services**: IAuthService, IEmailSender, ISmsSender, IPaymentGateway, IFileService, ICacheService
- **DTOs**: ViewModel/Input/Output DTOها برای هر بخش
- **Services**: منطق بیزینس اصلی (ProductService, OrderService, CartService, CouponService و ...)
- **Common**: Mapping profiles, Helpers, Extensions

### ۲.۳ لایه Infrastructure (FoodOrderingPlatform.Infrastructure)
- **Data**: ApplicationDbContext, Configurations (Fluent API), Seed Data
- **Repositories**: پیاده‌سازی Repository و UnitOfWork
- **Identity**: ApplicationUser, ApplicationRole, Identity Seed
- **Services**: پیاده‌سازی FileService, CacheService, EmailService, PaymentGateway Mock
- **Migrations**: EF Core Migrations (کلیه تغییرات فقط از این طریق)
- **Logging**: تنظیمات Serilog

### ۲.۴ لایه Web (FoodOrderingPlatform.Web)
- **Areas/Customer**: Controllers و Views بخش مشتری
  - Account (Register/Login/Profile/Addresses)
  - Home (صفحه اصلی، دسته‌بندی‌ها)
  - Product (لیست، جستجو، جزئیات)
  - Cart (سبد خرید)
  - Checkout (ثبت سفارش و پرداخت)
  - Order (تاریخچه و پیگیری سفارش)
  - Review (ثبت نظر)
- **Areas/Admin**: Controllers و Views بخش مدیریت
  - Dashboard
  - Categories
  - Products
  - Orders
  - Customers
  - Coupons
  - Cities (مدیریت شهر و منطقه)
  - Reports
  - Settings
- **Areas/Staff**: بخش پرسنل رستوران
- **Controllers**: Shared controllers
- **Views**: Shared Layouts (Customer Layout + Admin Dark Layout), Partial Views
- **wwwroot**: CSS (Tailwind), JS, Images, Uploads
- **ViewModels**: ViewModelهای مربوط به نمایش در UI
- **Program.cs**: تنظیمات DI, Middleware, Identity, Routes

---

## ۳. مراحل پیاده‌سازی (Implementation Phases)

### مرحله ۱: ساخت پایه پروژه و معماری (Foundation)
**هدف**: ایجاد Solution structure، نصب وابستگی‌ها، تنظیمات اولیه

فعالیت‌ها:
1. ایجاد Solution و ۴ پروژه Class Library / MVC
2. نصب NuGet Packages:
   - Microsoft.EntityFrameworkCore.SqlServer
   - Microsoft.AspNetCore.Identity.EntityFrameworkCore
   - Microsoft.EntityFrameworkCore.Tools
   - Serilog.AspNetCore + Sinks (File, Console, MSSqlServer)
   - AutoMapper.Extensions.Microsoft.DependencyInjection
   - FluentValidation.AspNetCore
   - Newtonsoft.Json
3. تنظیم `Directory.Build.props` برای نسخه یکسان پکیج‌ها
4. تنظیم `appsettings.json` و `appsettings.Development.json`:
   - ConnectionStrings (SQL Server)
   - Serilog Configuration
   - Identity Options
   - File Upload Path
   - Cache Settings
5. تنظیم Program.cs در لایه Web:
   - Register DbContext
   - Register Identity (User/Role)
   - Register Repository/UnitOfWork/Application Services
   - Add MVC, Razor Runtime Compilation
   - Configure Middleware Pipeline (ExceptionHandler, HSTS, HttpsRedirection, StaticFiles, Routing, Authentication, Authorization, Caching)
   - Serilog Bootstrap

### مرحله ۲: طراحی Domain Entities و EF Core
**هدف**: تعریف مدل‌های دیتابیسی و ایجاد اولین Migration

فعالیت‌ها:
1. پیاده‌سازی کلیه Entityها در لایه Domain طبق Data Model مشخص‌شده:
   - USER (ایمیلیتی از IdentityUser)
   - ROLE (ایمیلیتی از IdentityRole)
   - CATEGORY, PRODUCT, PRODUCTOPTION, FILEMANAGER
   - CUSTOMERADDRESS, CITY, REGION
   - CART, CARTITEM, CARTITEMOPTION
   - ORDER, ORDERITEM, ORDERITEMOPTION, PAYMENT
   - COUPON, REVIEW
2. تعریف Enumها: OrderStatus (Pending/Confirmed/Delivered/Returned), PaymentStatus, PaymentMethod (Cash/Online), DiscountType (Percentage/Fixed), EntityType
3. ایجاد ApplicationDbContext و DbSetها
4. نوشتن Fluent API Configurationها:
   - Primary Keys, Foreign Keys, Delete Behavior
   - Required/Optional, MaxLength, Precision for Decimal
   - Unique Constraints (Coupon.Code, User.Mobile)
   - Indexes (Product.CategoryId, Order.UserId, Order.OrderStatus)
5. تعریف روابط (Relationships):
   - Order → OrderItem → OrderItemOption
   - Cart → CartItem → CartItemOption
   - Product → ProductOption, FileManager
6. تعریف Seed Data اولیه:
   - Roles: Admin, Staff, Customer
   - Default Admin User (admin@restaurant.com)
   - Default Categories نمونه
   - Cities و Regions نمونه
7. ایجاد Initial Migration و Update-Database

### مرحله ۳: Repository, UnitOfWork و Application Services
**هدف**: پیاده‌سازی الگوهای Repository و UoW و منطق بیزینس اصلی

فعالیت‌ها:
1. پیاده‌سازی `IRepository<T>` و `Repository<T>` عمومی (CRUD, GetById, GetAll, Find, Any, Count)
2. پیاده‌سازی `IUnitOfWork` و `UnitOfWork` (SaveChangesAsync, Transaction support)
3. ایجاد Repositoryهای اختصاصی (IProductRepository, IOrderRepository و ...) برای Queryهای پیچیده
4. پیاده‌سازی Application Services در لایه Application:
   - **ProductService**: GetPagedProducts, GetByCategory, Search, GetDetails, GetFeatured, GetPopular
   - **CategoryService**: CRUD, GetHierarchy, GetWithProducts
   - **CartService**: AddToCart, RemoveFromCart, UpdateQuantity, ClearCart, ApplyCoupon, CalculateTotal
   - **OrderService**: PlaceOrder, GetOrderById, GetUserOrders, ChangeStatus, CancelOrder
   - **PaymentService**: ProcessPayment (Online/Cash), VerifyPayment, RecordPayment
   - **CouponService**: Validate, Apply, UseCoupon, CRUD
   - **ReviewService**: AddReview, GetProductReviews, CalculateAverageRate
   - **CustomerAddressService**: CRUD آدرس‌های کاربر
   - **UserService**: UpdateProfile, GetUserWithDetails
   - **DashboardService**: آمار کلی, نمودارهای فروش
5. ایجاد DTOها (Input/Output) برای تمامی سرویس‌ها
6. تنظیم AutoMapper Profiles

### مرحله ۴: بخش احراز هویت و حساب کاربری (Auth & Account)
**هدف**: پیاده‌سازی Register, Login, Manage Profile, Manage Addresses

فعالیت‌ها (Area: Customer / Account):
1. **Register**:
   - فرم ثبت‌نام (FullName, Mobile, Email, Password, ConfirmPassword)
   - Mobile/Email uniqueness validation
   - Hash Password, Create User, Assign Customer Role
   - Welcome Email/SMS (Mock)
2. **Login / Logout**:
   - فرم ورود (Email/Mobile + Password + RememberMe)
   - Password SignIn via SignInManager
   - Lockout on failed attempts
   - Logout action
3. **Forgot Password / Reset Password**:
   - فرم درخواست بازیابی (Email)
   - تولید Reset Token + لینک بازیابی (Mock Email)
   - فرم تنظیم رمز جدید
4. **Manage Profile**:
   - نمایش و ویرایش اطلاعات شخصی (FullName, Email, Mobile, Password)
   - آپلود آواتار (اختیاری)
5. **Manage Addresses (CustomerAddress)**:
   - لیست آدرس‌ها
   - افزودن آدرس جدید (Title, Address, Lat/Lng, Region)
   - ویرایش / حذف آدرس
   - انتخاب آدرس پیش‌فرض
6. **Order History**: لیست سفارش‌های کاربر با وضعیت و تاریخ
7. **Order Tracking**: نمایش جزئیات و Timeline وضعیت سفارش

### مرحله ۵: بخش مشتری (Customer Panel - فاز اول)
**هدف**: مشاهده منو، جستجو، سبد خرید، ثبت سفارش

فعالیت‌ها:
1. **صفحه اصلی (Home/Index)**:
   - Slider / Banner (Static در فاز اول)
   - دسته‌بندی‌های غذا (Featured Categories)
   - غذاهای ویژه (IsFeatured=true)
   - پرطرفدارترین غذاها (بر اساس Review Rate)
   - جدیدترین غذاها (بر اساس CreatedDate)
2. **Product Listing (Product/Index)**:
   - Filter بر اساس Category
   - جستجو (Instant Search با Fetch API)
   - مرتب‌سازی (قیمت، محبوبیت، جدیدترین)
   - Pagination
   - Card نمایش محصول (عکس، نام، قیمت، امتیاز)
3. **Product Details (Product/Details)**:
   - Gallery تصاویر (FileManager)
   - نام، توضیحات، قیمت اصلی، تخفیف، زمان آماده‌سازی
   - Product Options (افزودنی‌ها با قیمت اضافی)
   - دکمه افزودن به سبد (با انتخاب Quantity و Options)
   - Reviews و امتیاز محصول
   - محصولات مرتبط
4. **Shopping Cart (Cart/Index)**:
   - لیست آیتم‌های سبد با تصویر، نام، قیمت واحد، تعداد، مجموع
   - +/- تغییر تعداد
   - حذف آیتم
   - ورود کد تخفیف (Coupon Validation)
   - خلاصه قیمت: Subtotal, Discount, Tax, DeliveryPrice, Total
   - دکمه ادامه فرآیند پرداخت
5. **Checkout (Checkout/Index)**:
   - انتخاب آدرس از لیست آدرس‌های کاربر (یا افزودن آدرس جدید)
   - انتخاب روش ارسال (محدوده → هزینه ارسال بر اساس Region)
   - انتخاب روش پرداخت (نقدی / آنلاین)
   - قسمت یادداشت مشتری (CustomerNote)
   - نمایش خلاصه سفارش قبل از تایید نهایی
   - دکمه «تایید و ثبت سفارش»
6. **Payment Processing**:
   - Cash: ثبت سفارش با PaymentStatus=Pending
   - Online: Redirect به درگاه پرداخت Mock و Verify پرداخت
   - پس از موفقیت: ایجاد Order از روی Cart → Clear Cart
7. **Order Confirmation**: صفحه نمایش کد سفارش و اطلاعات تحویل

### مرحله ۶: پنل مدیریت (Admin Panel - فاز اول)
**هدف**: Dashboard، مدیریت دسته‌بندی، محصولات، سفارش‌ها، مشتریان

فعالیت‌ها:
1. **Admin Layout (Dark Mode)**:
   - Sidebar با منوی اصلی (Dashboard, Orders, Products, Categories, Customers, Coupons, Reports, Settings)
   - Top Bar (Notifications, Profile, Logout)
   - RTL پشتیبانی
2. **Admin Dashboard (Home/Index)**:
   - ۴ کارت آماری: Total Orders Today, Total Revenue, New Customers, Pending Orders
   - نمودار فروش روزانه (Chart.js Line Chart - ۳۰ روز اخیر)
   - نمودار سفارش‌ها بر اساس وضعیت (Pie/Doughnut Chart)
   - جدول آخرین سفارش‌ها (جدیدترین ۱۰ سفارش)
   - پرفروش‌ترین غذاها (Bar Chart - ۱۰ محصول اول)
3. **Categories Management**:
   - لیست دسته‌بندی‌ها با Grid (Name, DisplayOrder, IsActive, Product Count)
   - افزودن / ویرایش دسته‌بندی (Name, Description, DisplayOrder, IsActive, آپلود عکس)
   - فعال/غیرفعال سازی (Toggle)
   - حذف با Confirmation Dialog
4. **Products Management**:
   - لیست محصولات با Grid (نام، دسته‌بندی، قیمت، موجود، ویژه، تعداد فروش)
   - فیلتر بر اساس دسته‌بندی، وضعیت موجودی
   - جستجو
   - افزودن محصول جدید:
     * اطلاعات پایه: Category, Name, Description, Price, DiscountPrice, PreparationTime
     * گزینه‌ها: IsAvailable, IsFeatured
     * آپلود چند تصویر (FileManager + تعیین عکس اصلی)
     * Product Options (نام + قیمت اضافی)
   - ویرایش محصول (همان فرم افزودن)
   - حذف محصول با Confirmation
5. **Orders Management**:
   - لیست سفارش‌ها با Grid: OrderNumber, Customer, TotalPrice, OrderStatus, PaymentStatus, CreatedDate
   - فیلتر بر اساس OrderStatus, PaymentMethod, بازه تاریخ
   - جستجو بر اساس OrderNumber / Mobile مشتری
   - جزئیات سفارش (Order Details):
     * اطلاعات مشتری و آدرس تحویل
     * لیست Order Items با Options و قیمت
     * خلاصه مالی
     * Timeline وضعیت سفارش
     * امکان تغییر وضعیت سفارش (Pending → Confirmed → Delivered / Returned)
     * امکان تغییر PaymentStatus
     * Print Invoice (Print-friendly View)
6. **Customers Management**:
   - لیست مشتریان (FullName, Email, Mobile, Register Date, Total Orders, Total Spend)
   - جستجو و فیلتر
   - جزئیات مشتری:
     * اطلاعات شخصی
     * تاریخچه سفارش‌ها
     * آدرس‌ها
     * نظرات ثبت‌شده
   - فعال/غیرفعال کردن حساب
7. **Coupons Management**:
   - لیست کدهای تخفیف (Code, DiscountType, DiscountValue, UsedCount/UsageLimit, Start/End Date, IsActive)
   - افزودن کد تخفیف جدید:
     * Code (Unique)
     * Discount Type (Percentage / Fixed Amount)
     * Discount Value
     * Start/End Date
     * Usage Limit
     * IsActive
   - ویرایش / حذف / فعال-غیرفعال
8. **Cities & Regions Management**:
   - مدیریت شهرها (CRUD)
   - مدیریت مناطق در هر شهر (Name, DeliveryPrice)
9. **Reports (فاز اول)**:
   - گزارش فروش روزانه / ماهانه (جدول + نمودار)
   - گزارش سفارش‌ها بر اساس وضعیت
   - پرفروش‌ترین غذاها
   - محبوب‌ترین دسته‌بندی‌ها
   - سفارش‌های لغو شده
   - Export به CSV/Excel (فاز اول CSV خام)
10. **Settings (فاز اول)**:
    - تنظیمات عمومی رستوران (نام، آدرس، تلفن، لوگو)
    - تنظیمات مالیات (Tax Percentage)
    - تنظیمات ارسال (هزینه پایه، حداقل سفارش برای ارسال رایگان)
    - تنظیمات Banner/Slider صفحه اصلی (مدیریت تصاویر)

### مرحله ۷: بخش پرسنل رستوران (Staff Panel)
**هدف**: مشاهده و تغییر وضعیت سفارش‌ها، چاپ فاکتور

فعالیت‌ها:
1. **Login Staff**: ورود با Role=Staff
2. **Staff Dashboard**:
   - لیست سفارش‌های جدید (Pending) با امکان View
   - سفارش‌های در حال پردازش (Confirmed)
3. **Order Actions**:
   - مشاهده جزئیات سفارش
   - تغییر وضعیت به Confirmed
   - وضعیت آماده‌سازی (مرحله‌ای در نظر گرفته شود)
   - تغییر به Delivered / Returned
   - Print Invoice (خروجی چاپی با قالب فاکتور)

### مرحله ۸: UI/UX و بهبودهای ظاهری
**هدف**: بهبود تجربه کاربری، انیمیشن‌ها، حالت Responsive

فعالیت‌ها:
1. **Tailwind CSS Configuration**:
   - پالت رنگی حرفه‌ای: سرمه‌ای / آبی / فیروزه‌ای (مطابق سلیقه کاربر)
   - تعریف رنگ‌های ثانویه، background light/muted
   - Typography (فونت Vazirmatn یا فارسی مشابه)
2. **Customer Layout**:
   - Header با Logo، منوی ناوبری، جستجو، آیکون سبد خرید، پروفایل کاربر
   - Navigation Menu: Home, Menu, Categories, Contact
   - Footer: درباره ما، تماس، شبکه‌های اجتماعی، قوانین
3. **Admin Layout**:
   - Dark Mode پیش‌فرض (با قابلیت Toggle)
   - Sidebar با Icons و Collapse/Expand
   - RTL کامل با هم‌ترازی دقیق آیکون‌ها و فلش‌ها
4. **افزونه‌های ظاهری**:
   - Loading Skeleton برای لیست‌ها و جزئیات
   - Toast Notification برای عملیات موفق/ناموفق (SweetAlert2 Toast)
   - Confirmation Dialog با SweetAlert2 قبل از حذف/تغییر وضعیت
   - Hover Effects روی کارت‌ها و دکمه‌ها
   - Smooth Animations (Fade In, Slide Up)
5. **Instant Search**: جستجوی آنی در منو با Fetch API و نمایش Dropdown نتایج
6. **Responsive Design**:
   - Desktop 1280+px
   - Tablet 768px
   - Mobile 375px
   - Mobile Menu (Hamburger)
7. **صفحات استاتیک (فاز اول)**:
   - درباره ما (About Us)
   - تماس با ما (Contact Us + فرم تماس)
   - سوالات متداول (FAQ)
   - قوانین و مقررات (Terms)
   - حریم خصوصی (Privacy Policy)

### مرحله ۹: Logging, Error Handling, Caching, Security
**هدف**: نرم‌افزار تولیدی با کیفیت بالا

فعالیت‌ها:
1. **Logging با Serilog**:
   - Write to File (روتیشن روزانه)
   - Write to MSSqlServer (جدول Logs)
   - Write to Console (Development)
   - Include RequestId, UserId, MachineName
   - MinimumLevel تنظیم (Information/Warning/Error)
   - UseSerilog در Program.cs + Request Logging Middleware
2. **Error Handling**:
   - Global Exception Handler Middleware
   - صفحات خطای سفارشی: 404, 500, 403
   - AntiForgery Token برای فرم‌ها
   - Validation در لایه Application با FluentValidation
3. **Caching با IMemoryCache**:
   - کش کردن لیست دسته‌بندی‌ها (Cache Tag)
   - کش کردن محصولات Featured/Popular
   - کش کردن تنظیمات سیستم (Settings)
   - Invalidation هنگام به‌روزرسانی داده‌ها
4. **Security**:
   - Role-Based Authorization (Admin/Staff/Customer) با Policy
   - [Authorize] و Areas مختلف
   - Validation AntiXSS روی Inputها
   - Upload File Security (چک Extension + ContentType + Size Limit)
   - Rate Limiting روی Login و Critical Endpoints

---

## ۴. وابستگی‌ها و نکات مهم

### ۴.۱ پیش‌نیازهای محیطی
- .NET 10 SDK نصب باشد
- SQL Server Developer/LocalDB قابل دسترسی باشد
- Connection String معتبر در `appsettings.Development.json`
- دسترسی نوشتن برای پوشه `wwwroot/uploads/`

### ۴.۲ نکات EF Core Migration
- تمام تغییرات Schema **فقط** از طریق `Add-Migration` و `Update-Database`
- هر Migration توضیح مشخصی در نام دارد
- Seed Data فقط در Migrationهای مربوطه یا OnModelCreating انجام می‌شود
- قبل از Production اجرای Migrationها در Staging تست شود

### ۴.۳ نکات File Storage
- پوشه `wwwroot/uploads/products/` برای تصاویر محصول
- پوشه `wwwroot/uploads/categories/` برای تصاویر دسته‌بندی
- پوشه `wwwroot/uploads/banners/` برای Bannerها
- پوشه `wwwroot/uploads/avatars/` برای آواتار کاربران
- Unique FileName با GUID + Extension
- Resize خودکار تصاویر (فاز دوم)

### ۴.۴ نکات بومی‌سازی (RTL)
- `dir="rtl"` روی `<html>` در Customer Layout
- پشتیبانی از Culture `fa-IR` (تاریخ شمسی، فرمت ارسال ریال)
- فونت فارسی در تمامی صفحات
- هم‌ترازی کنترل‌ها: DropDown Arrow / Close Modal در سمت چپ فیزیکی برای جلوگیری از تداخل با Sidebar

### ۴.۵ تنظیمات پایگاه داده در `appsettings.json`
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=FoodOrderingDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
  }
}
```

---

## ۵. مدیریت ریسک (Risk Handling)

| ریسک | راهکار |
|------|--------|
| پیچیدگی زیاد پروژه و Risk Scope Creep | پیاده‌سازی فازی؛ هر مرحله قابل تحویل مستقل است |
| تغییرات مکرر Schema دیتابیس | استفاده جدی از EF Core Migration + Backing Fields |
| مشکل در هم‌ترازی RTL و Admin Sidebar | در فاز ۸ کنترل‌های UI را از ابتدا RTL-Aware طراحی می‌کنیم |
| افت عملکرد در گزارش‌های بزرگ | Caching + No-Tracking Queries + AsNoTracking |
| مشکلات Upload فایل | Validation دقیق Extension/MIME/Size + جدا کردن Upload Folder |
| مشکلات احراز هویت | استاندارد ASP.NET Core Identity + Lockout + Password Hasher پیش‌فرض |

---

## ۶. ترتیب اجرای مراحل

1. ✅ مرحله ۱: ساخت پایه پروژه و معماری (Foundation)
2. ✅ مرحله ۲: طراحی Domain Entities و EF Core + اولین Migration
3. ✅ مرحله ۳: Repository, UnitOfWork و Application Services
4. ✅ مرحله ۴: بخش احراز هویت و حساب کاربری
5. ✅ مرحله ۵: بخش مشتری (Customer Panel)
6. ✅ مرحله ۶: پنل مدیریت (Admin Panel)
7. ✅ مرحله ۷: بخش پرسنل رستوران (Staff Panel)
8. ✅ مرحله ۸: UI/UX و بهبودهای ظاهری
9. ✅ مرحله ۹: Logging, Error Handling, Caching, Security

**نکته مهم**: پیاده‌سازی به‌صورت مرحله‌ای انجام می‌شود؛ یعنی در پایان هر مرحله، پروژه باید Build و Run شود و قابلیت‌های آن مرحله به‌صورت کامل کار کنند.
