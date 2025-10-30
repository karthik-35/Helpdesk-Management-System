# Web-Based Helpdesk Management System

A simple reference implementation of a helpdesk app using **C#**, **ASP.NET Core MVC**, **Entity Framework Core**, **MySQL** and a **jQuery** front end. It exposes REST APIs for CRUD and workflow/status updates, includes optimized SQL patterns via EF, and ships with Python utilities for log parsing and trend reporting to inform ticket triage.

> This is a lightweight template you can extend or drop into a full solution. It favors clarity over completeness and is designed to compile on .NET 8 (you can retarget to .NET 6+).

## Features
- Tickets: CRUD, assignment, status transitions, priority & tags
- REST API: `/api/tickets` with query string filtering & pagination
- MVC/JQuery front end (`wwwroot/index.html`) using fetch/jQuery for AJAX
- EF Core + MySQL (Pomelo provider) with code‑first migrations
- Unit test scaffold (xUnit) for core models/rules
- Python scripts: log parsing and trend reporting from app/server logs
- Docs: API reference and release notes

## Getting Started

### Prereqs
- .NET 8 SDK (or 7/6 with minor tweaks)
- MySQL 8.x (or MariaDB) and a database (e.g., `helpdesk_dev`)
- Python 3.9+ (optional, for scripts)

### Configure
Update **`src/Helpdesk/appsettings.json`** with your MySQL connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=helpdesk_dev;User=root;Password=yourpw;TreatTinyAsBoolean=true;"
  }
}
```

### Run
```bash
cd src/Helpdesk
dotnet restore
dotnet tool install --global dotnet-ef # if needed
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```
Then open http://localhost:5000 (or shown URL). The jQuery front end is at `/` and hits the API at `/api/tickets`.

### Test
```bash
dotnet test
```

### Python utilities
```bash
python scripts/log_parse.py sample_data/sample_logs.log --out sample_data/parsed.csv
python scripts/trend_report.py sample_data/parsed.csv --out sample_data/trends.png
```

## Project Layout
```
src/Helpdesk
  Controllers/TicketsController.cs
  Data/HelpdeskContext.cs
  Models/Ticket.cs
  Program.cs
  appsettings.json
  wwwroot/index.html
  wwwroot/js/app.js
  wwwroot/css/site.css
tests/Helpdesk.Tests/TicketTests.cs
scripts/log_parse.py
scripts/trend_report.py
docs/API.md
docs/RELEASE_NOTES.md
sample_data/sample_logs.log
```

## Notes
- Swap to SQL Server or SQLite by changing the EF provider in `Program.cs` and the connection string.
- This repo intentionally keeps views minimal; most UI calls the JSON API.
- For production, add authentication/authorization and input validation throughout.
