# MoshaverApp (WPF .NET 9)

این پروژه یک نمونه ساده سیستم مدیریت کاربران (User Management) است با مشخصات:
- WPF با .NET 9
- EF Core (Code First) و SQL Server (LocalDB پیش‌فرض)
- Dependency Injection با Generic Host
- Validation با DataAnnotations + INotifyDataErrorInfo
- عملیات CRUD، جستجو، نمایش جزئیات

برای اجرا:
1. باز کردن پروژه در Visual Studio 2022/2023 یا VS Code با SDK .NET 9.
2. اطمینان از نصب NuGet package ها (Visual Studio معمولاً آنها را بازیابی می‌کند).
3. اجرای پروژه — در اولین اجرا، دیتابیس ساخته و مهاجرت‌ها اعمال می‌شوند.

Connection string در `appsettings.json` قرار دارد. در صورت نیاز آن را تغییر دهید.
