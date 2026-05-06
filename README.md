# Restaurant POS

A Restaurant Point-of-Sale desktop application built with WPF (.NET 6), MVVM, EF Core (Code-First) and SQL Server.

## Solution layout

```
RestaurantPOS.sln
├── RestaurantPOS.DAL      Data Access Layer  (EF Core, Models, DbContext)
├── RestaurantPOS.BLL      Business Logic     (Auth, Category, Menu, Order services)
└── RestaurantPOS.UI       WPF Application    (Views, ViewModels, Styles, DI)
```

## Prerequisites

- .NET 6 SDK
- SQL Server (LocalDB is fine — the default connection string targets `(localdb)\MSSQLLocalDB`)
- Visual Studio 2022 (recommended) or `dotnet` CLI

## Configuration

Edit the connection string in `RestaurantPOS.UI/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=RestaurantPOS;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

## First run

The app calls `Database.EnsureCreated()` on startup, then seeds:

- A default **admin** user — `admin / admin123`
- A default **staff** user — `staff / staff123`
- Sample categories (Beverages, Starters, Main Course, Desserts)
- A handful of sample menu items

## Build & run

From the solution root:

```bash
dotnet restore
dotnet build
dotnet run --project RestaurantPOS.UI
```

Or open `RestaurantPOS.sln` in Visual Studio, set `RestaurantPOS.UI` as the startup project, and press **F5**.

## Features

- Secure login (PBKDF2-hashed passwords, role-based)
- Sidebar navigation with role-aware Admin button
- POS screen — card-based menu, category filter, live cart, totals, place order
- Admin panel — DataGrid CRUD for menu items, manage categories, toggle availability
- MVVM throughout: ViewModel-first navigation via DataTemplates, RelayCommand / AsyncRelayCommand
- DI with `Microsoft.Extensions.DependencyInjection`
- Async/await for all DB operations, basic error handling and validation
