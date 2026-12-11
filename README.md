# TicketManagement

API ساده‌ی مدیریت تیکت با ASP.NET Core (.NET 10).

## اجرا و تست

dotnet run --project TicketManagement
dotnet test

## نمونه درخواست

curl -X POST http://localhost:5288/tickets -H "Content-Type: application/json" -d "{\"title\":\"Login problem\",\"description\":\"I cannot log in\"}"

## ساختار و دلیلش

- Models/Ticket: قوانین دامنه (طول‌ها، گردش وضعیت، راه‌حل برای بستن) داخل خود کلاس هستن تا هیچ جای دیگه‌ای نتونه تیکت نامعتبر بسازه.
- Services: پیدا کردن تیکت، صدا زدن متد درست مدل، و نگهداری در حافظه.
- Controllers: فقط تبدیل درخواست و پاسخ.
- Exceptions و middleware در Program.cs: تبدیل خطاها به ۴۰۰ و ۴۰۴ و ۴۰۹ و جلوگیری از ۵۰۰ برای خطاهای مورد انتظار.

