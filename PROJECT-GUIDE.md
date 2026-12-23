# راهنمای پروژه

طراحی و پیاده‌سازی یک سیستم سفارش‌گیری رستوران که فرآیند انتخاب غذا، ثبت سفارش و نمایش مبلغ قابل پرداخت را به‌صورت ساده، سریع و دقیق انجام دهد تا تجربه بهتری برای مشتری ایجاد شده و مدیریت سفارش‌ها برای رستوران آسان‌تر شود.

## Context Files

برای درک کامل Context پروژه فایلهای زیر را بخوان:

- ۱. معرفی پروژه
جزئیات پروژه [overview.md](./context/project-overview.md)

- ۲. قراردادهای کدنویسی
الگوهای استفاده شده در [conventions.md](./context/coding-conventions.md)

- 3.قابلیت هایی که در حال پیاده سازی هستند
 جزییات قابلیت ها [current-features.md](./context/current-feature.md)

- 4.قوانین همکاری با هوش مصنوعی در پروژه
 جزییات قوانین [ai-rules.md](./context/ai-rules.md)


## Feature Management Rules

فایل `current-features.md` همیشه وضعیت فعلی توسعه را نگهداری می‌کند.

زمانی که یک Feature تکمیل شد:

1. جزئیات آن Feature را در یک فایل جداگانه داخل پوشه زیر ذخیره کن:

`context/features/`

2. لینک Feature ایجاد شده را در `current-features.md` ثبت کن.

3. وضعیت آن Feature در بخش Status در current-feature.md به روز رسانی کن.

4. بدون تغییر وضعیت Current Feature، وارد Feature بعدی نشو.

## Feature Naming Convention
نام فایل Feature  که تمام می شود باید از الگوی زیر پیروی کند:

phase-{phase-number}-feature-{feature-number}-{feature-name}.md

### Rules

- `phase-number` شماره Phase فعلی پروژه است.
- `feature-number` شماره ترتیبی Feature داخل همان Phase است.
- `feature-name` باید کوتاه، واضح و با حروف کوچک انگلیسی باشد.
- کلمات باید با خط فاصله (`-`) از هم جدا شوند.
- از فاصله، کاراکترهای خاص و نام‌های عمومی استفاده نشود.

### Examples
نمونه‌های صحیح:
phase-1-feature-1-project-structure.md
phase-1-feature-2-domain-models.md
