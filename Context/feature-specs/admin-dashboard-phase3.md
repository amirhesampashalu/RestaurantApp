# Phase 3 - Admin Layout & Dashboard UI

## Overview

طراحی و پیاده‌سازی رابط کاربری پایه پنل مدیریت با استفاده از ASP.NET Core MVC Areas، Razor Views و Tailwind CSS.

این فاز باید ساختار اصلی و قابل استفاده مجدد پنل Admin را ایجاد کند تا تمام صفحات مدیریتی آینده بر پایه همین Layout و Componentها پیاده‌سازی شوند.

## Requirements
- پیاده‌سازی Admin Panel با ASP.NET Core MVC Areas و Razor Views
- استفاده از Controller + View در بخش Admin
- استفاده از Admin Area به‌صورت مستقل از Customer Area
- استفاده از Shared Admin Layout در مسیر مناسب داخل Admin Area
* پیاده‌سازی Admin Layout مستقل از Customer Layout
* استفاده از Tailwind CSS برای تمام استایل‌های Admin
* عدم استفاده از Bootstrap
* پشتیبانی کامل از RTL
* طراحی Sidebar در سمت راست
* ایجاد منوی اصلی:

  * داشبورد
  * سفارشات
  * گروههای غذایی
  * محصولات
  * مشتریان
  * کوپن تخفیف
  * شهرها و مناطق
  * گزارشات
  * تنظیمات
* نمایش Active State برای آیتم منوی فعلی
* امکان Collapse/Expand کردن Sidebar
* پیاده‌سازی Topbar شامل:

  * عنوان صفحه
  * Notifications
  * Profile
  * Logout
* پیاده‌سازی Responsive Design برای Desktop، Tablet و Mobile
* ایجاد Mobile Sidebar و Hamburger Menu
* پیاده‌سازی Dark Mode به‌عنوان حالت پیش‌فرض
* امکان Toggle بین Dark و Light Mode
* طراحی Dashboard شامل:

* باکس تعداد کل سفارش‌های امروز
* باکس درآمد کل 
* باکس مشتریان جدید
* باکس سفارش‌های در انتظار
* ایجاد Sales Chart با Chart.js برای ۳۰ روز اخیر
* ایجاد Order Status Chart
* ایجاد جدول Latest Orders

* استفاده از Mock Data برای Dashboard در این فاز
* ایجاد Componentهای قابل استفاده مجدد برای:

  * Button
  * Card
  * Badge
  * Table
  * Input
  * Modal
* استفاده از SweetAlert2 برای Toast و Confirmationهای موردنیاز
* رعایت ساختار و Naming Convention تعریف‌شده در پروژه
* عدم پیاده‌سازی Business Logic جدید در این فاز
* عدم ایجاد تغییر غیرضروری در Backend و Application Services

## Completion Criteria

* Admin Layout به‌صورت کامل پیاده‌سازی شده باشد.
* Sidebar و Topbar به‌درستی نمایش داده شوند.
* Sidebar در Desktop، Tablet و Mobile عملکرد صحیح داشته باشد.
* Active State آیتم‌های Sidebar به‌درستی نمایش داده شود.
* Dark/Light Mode بدون Reload صفحه قابل تغییر باشد.
* Dashboard تمام Widgetهای تعریف‌شده را نمایش دهد.
* Chartها با Mock Data به‌درستی Render شوند.
* جدول Latest Orders نمایش داده شوند.
* تمام Componentهای پایه قابل استفاده مجدد باشند.
* UI کاملاً RTL باشد.
* UI در Desktop، Tablet و Mobile بدون مشکل Layout نمایش داده شود.
* تمام Stylingها با Tailwind CSS انجام شده باشند.
* هیچ وابستگی به Bootstrap در Admin Area وجود نداشته باشد.
* صفحات دارای Loading، Empty و Error State پایه باشند.
* پروژه بدون Error با موفقیت Build و Run شود.
* ساختار ایجادشده برای استفاده در Phaseهای بعدی آماده باشد.

## References

* [Project Overview](../project-overview.md)
* [Coding Conventions](../coding-conventions.md)
