# Warehouse Academy

Warehouse Academy is an ASP.NET Core MVC training platform focused on warehouse management and logistics education. It combines short educational lessons, random test generation, automated grading, and a statistics dashboard in a project that is suitable for university coursework.

## Project Overview

The platform helps students learn operational concepts such as inventory flow, logistics basics, warehouse KPIs, and data modeling. Users can study lessons, take generated tests, and review their results using a Bulgarian six-grade scale.

## Features

- Lessons module with list and details pages
- Question bank with categories and difficulty levels
- Automatic test generation (20 random questions)
- Test submission and score calculation
- Bulgarian grading system (2 to 6)
- Statistics dashboard:
  - Highest score
  - Lowest score
  - Average grade
  - Total completed tests
  - Success rate by category
- Seeded initial educational content and questions

## Technologies Used

- C#
- ASP.NET Core MVC (.NET 8)
- Entity Framework Core
- SQL Server (LocalDB connection by default)
- Bootstrap 5

## Folder Structure

```text
/src
    /WarehouseAcademy
        /Controllers
        /Models
        /Services
        /Interfaces
        /Data
        /ViewModels
        /Views
        /wwwroot
            /css
            /js
            /images
        Program.cs
        appsettings.json
/tests
/docs
/database
README.md
```

## Installation Instructions

1. Clone the repository.
2. Open terminal in the repository root.
3. Restore packages:

```bash
dotnet restore
```

4. Build the solution:

```bash
dotnet build WarehouseAcademy.sln
```

5. Run the MVC app:

```bash
dotnet run --project src/WarehouseAcademy/WarehouseAcademy.csproj
```

## Database Setup

The project uses EF Core migrations with SQL Server LocalDB.

Default connection string is in `src/WarehouseAcademy/appsettings.json`:

```json
"Server=(localdb)\\mssqllocaldb;Database=WarehouseAcademyDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
```

### Apply Migrations Manually (Optional)

```bash
dotnet-ef database update --project src/WarehouseAcademy/WarehouseAcademy.csproj --startup-project src/WarehouseAcademy/WarehouseAcademy.csproj
```

The app also calls `Database.Migrate()` on startup, so the database is created automatically when the application starts.

## Screenshots

- Home page: `docs/screenshots/home.png`
- Lessons page: `docs/screenshots/lessons.png`
- Test page: `docs/screenshots/test.png`
- Result summary page: `docs/screenshots/result.png`
- Statistics dashboard: `docs/screenshots/statistics.png`

## Future Improvements

- Add authentication with ASP.NET Core Identity
- Save per-question answers for deeper analytics
- Add search and filtering in lessons and question bank
- Add chart visualizations (Chart.js)
- Add unit tests for services
