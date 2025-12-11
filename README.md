
# Card Game Assessment — Angular 19 + ASP.NET Core 8 + EF Core + SQL Server

This repository contains a working solution for the multiplayer card game assessment:
- **Angular 19** frontend (UI) — view cards, hand scores, winners, tie-breaker suit scores, start new game, view history.
- **ASP.NET Core 8 Web API** — EF Core 8, Repository pattern, DTOs, SQL Server persistence.

## Prerequisites
- .NET 8 SDK
- SQL Server 2022 (Developer)
- Node.js 22.x (or Node 20 LTS) and Angular CLI 19

> Angular 19 supports Node 22; if you hit build issues, switch to Node 20 LTS. See Angular version compatibility.

## Run locally

### 1) Database
Ensure SQL Server is running. The connection string is in `api/CardGame.Api/appsettings.json` and uses:
```
Server=localhost;Database=CardGameDb;Trusted_Connection=True;Encrypt=False;
```
Adjust if needed.

### 2) Apply EF Core migrations
Open **Package Manager Console** in Visual Studio 2022 and run:
```
Add-Migration InitialCreate -Project CardGame.Infrastructure -StartupProject CardGame.Api
Update-Database
```

### 3) Start the API (port 5000)
```
cd api/CardGame.Api
dotnet run
```

### 4) Start the Angular app (port 4200)
```
cd ui/card-game-ui
npm install
npm run start
```
Open `http://localhost:4200`.


## Notes
- CORS is enabled for `http://localhost:4200` in `Program.cs`.
- SQL Server 2022 works seamlessly with EF Core 8.
- If using older SQL Server versions, ensure DB compatibility level ≥130 for certain EF Core 8 translations.

