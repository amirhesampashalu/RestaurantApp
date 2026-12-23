# FoodOrderingPlatform

سیستم سفارشدهی رستوران - ASP.NET Core MVC (.NET 9) با معماری Clean Architecture

## ساختار

```
FoodOrderingPlatform.slnx
├── src/
│   ├── FoodOrderingPlatform.Domain/
│   ├── FoodOrderingPlatform.Application/
│   ├── FoodOrderingPlatform.Infrastructure/
│   └── FoodOrderingPlatform.Web/
└── tests/ (مراحل بعدی)
```

## اجرا

```bash
dotnet build FoodOrderingPlatform.slnx
dotnet run --project src/FoodOrderingPlatform.Web
```
