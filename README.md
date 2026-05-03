# Finance Manager

Веб-приложение для управления личными и семейными финансами.

## Стек

- C#, ASP.NET Core MVC
- PostgreSQL
- Entity Framework Core
- ASP.NET Core Identity
- AutoMapper
- FluentValidation
- Chart.js
- CsvHelper
- ClosedXML

## Запуск базы данных

```bash
docker compose up -d
```

По умолчанию приложение использует подключение:

```text
Host=localhost;Port=5432;Database=finance_manager;Username=postgres;Password=postgres
```

## Запуск приложения

```bash
dotnet run --project FinanceManager/FinanceManager.csproj
```

Миграции применяются автоматически при старте приложения.

## Учётная запись администратора для разработки

```text
Email: admin@finance.local
Password: Admin12345
```

## Реализованные модули

- регистрация и авторизация пользователей;
- роли `Admin` и `User`;
- управление счетами;
- управление категориями доходов и расходов;
- операции доходов и расходов с тегами;
- бюджеты по категориям;
- финансовые цели с прогрессом;
- дашборд с ключевыми показателями;
- отчёты, графики, экспорт CSV и Excel;
- административный раздел пользователей.
