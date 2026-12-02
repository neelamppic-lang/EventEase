# EventEase

Event management and booking web application built with ASP.NET Core Web API, Entity Framework Core, SQL Server Express, JWT authentication, and a static HTML/JS dashboard (`wwwroot/index.html`).

## Features
- User registration and login with JWT bearer tokens and role-based access (`Organiser`, `SuperAdmin`, `Participant`).
- Event creation, publishing/unpublishing, listing, and deletion.
- Event seat booking with capacity tracking and booking cancellation.
- Static web dashboard served from `wwwroot/index.html`.

## Run Locally
1. Ensure SQL Server Express (`.\SQLEXPRESS`) is running and apply Entity Framework Core migrations (`Update-Database`).
2. Run the project in Visual Studio (`F5`) or via .NET CLI.
3. Open `http://localhost:5019/index.html` or `https://localhost:7015/index.html` in a browser. 