# Bus Management System — Desktop v1

A Windows desktop application for managing bus routes, fleet capacity, passengers, and ticket bookings. Built with C#, Windows Forms, and SQL Server, using separate form, service, repository, and model layers.

> This folder contains the Desktop v1 application only.

## Features

- Admin screens for route and bus management and booking review
- Passenger screens to browse routes and available buses, create bookings, view bookings, and cancel bookings
- Seat availability tracking tied to ticket bookings
- SQL Server persistence for routes, buses, passengers, and bookings
- Layered structure separating UI, business logic, and database access

## Technology

- C# and Windows Forms
- .NET 10 (`net10.0-windows`)
- SQL Server / SQL Server Express
- `Microsoft.Data.SqlClient` 8.0.0

## Prerequisites

- Windows
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- A running SQL Server or SQL Server Express instance
- Visual Studio 2022 with the **.NET desktop development** workload, or the .NET CLI

## Setup

### 1. Create the database

Run [`DataBase/BusManagementDb.sql`](DataBase/BusManagementDb.sql) in SQL Server Management Studio. It creates the `BusManagementDb` database and required tables.

### 2. Configure the SQL Server instance

The connection is configured in [`DataBase/Database.cs`](DataBase/Database.cs) for a local SQL Server Express instance:

```csharp
Server=localhost\\SQLEXPRESS;Database=BusManagementDb;Integrated Security=True;TrustServerCertificate=True;
```

Change the server name if your SQL Server instance differs. The connection uses Windows Integrated Authentication.

### 3. Build and run

From this folder, run:

```powershell
dotnet restore .\DesktopV1.csproj
dotnet run --project .\DesktopV1.csproj
```

Alternatively, open `DesktopV1.slnx` in Visual Studio and run the `DesktopV1` project.

## Admin demo credential

The current `Service/AdminService.cs` implementation uses the hardcoded password `admin`. This is for local demonstration only. Replace it with secure credential handling before any real-world use.

## Database tables

The setup script creates `Routes`, `Buses`, `Passengers`, and `Bookings`, with foreign keys and check constraints for core relationships and valid values. It does not add sample records; add routes and buses before trying the passenger booking flow.

## Project structure

```text
DesktopV1/
├── DataBase/       # Database schema and connection
├── Forms/          # Windows Forms screens
├── Models/         # Domain entities
├── Repository/     # SQL data access
├── Service/        # Application and business rules
├── MainForm.cs     # Application entry screen
└── Program.cs      # Windows Forms entry point
```

## License

No license is included. All rights are reserved unless a license is added by the project owner.
