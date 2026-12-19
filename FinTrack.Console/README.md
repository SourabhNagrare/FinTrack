# FinTrack — Personal Finance Tracker

A console-based personal finance tracker built with C#/.NET and Entity Framework Core.

## 📌 Current Status
Project is in progress (~30% complete). Currently a console app with SQL Server persistence.

## ✅ Features (Done)
- Add expense (amount + category)
- View all expenses with date
- Auto-create category if not exists
- Total expense calculation
- Data persisted in SQL Server via EF Core

## 🛠️ Tech Stack
- C# / .NET 8
- Entity Framework Core 9
- SQL Server 2022 (Docker)
- Git

## ⚙️ How to Run

1. Start SQL Server container:
   ```bash
   docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=Fintrack@123" -p 1433:1433 --name fintrack-sql -d mcr.microsoft.com/mssql/server:2022-latest