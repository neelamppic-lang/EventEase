# EventEase

A full-stack Event Management System built with **ASP.NET Core Web API**, **Entity Framework Core**, **SQL Server Express**, and a **Dashboard UI** (`wwwroot/index.html`) to replace manual Excel/email/Teams event tracking.

## Key Features
- **User Login & Roles (JWT)**: Supports `SuperAdmin`, `Organiser`, and `Participant` roles with token-based authentication.
- **Event Management**: Create, publish/unpublish, and delete events with capacity tracking.
- **Booking Management**: Register for published events, prevent duplicate bookings, track seat availability, and cancel bookings (restoring capacity).
- **Reports / Summary Dashboard**: Live summary of total events, published events, seat utilization (`booked / capacity`), and booking counts.
- **CI Pipeline**: Automated build and publish workflow configured via GitHub Actions (`.github/workflows/dotnet.yml`).

## Tech Stack
- **Backend**: C#, ASP.NET Core Web API, Entity Framework Core, JWT Bearer Auth
- **Database**: SQL Server Express (`EventEaseDB`)
- **Frontend**: HTML, CSS, JavaScript (`EventEase.API/wwwroot/index.html`)
- **CI/CD**: GitHub Actions

## Running Locally
1. Open `EventEase.sln` in Visual Studio.
2. Ensure SQL Server Express (`.\SQLEXPRESS`) is running and apply migrations (`Update-Database` in Package Manager Console).
3. Run `EventEase.API` and open the dashboard in your browser.