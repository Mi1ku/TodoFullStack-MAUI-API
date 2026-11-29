# Everyday Tasks

A small full-stack task list built with an ASP.NET Core Minimal API and a .NET MAUI client. Tasks are stored in a local SQLite database and can be created, completed, refreshed, and deleted from the Windows or Android app.

## Features

- Four REST endpoints for listing, creating, updating, and deleting tasks.
- SQLite persistence through Entity Framework Core.
- Swagger UI for exploring and trying the API.
- A .NET MAUI user interface for Windows and Android.
- MVVM with CommunityToolkit.Mvvm and dependency injection.
- A clear connection-error message when the API is unavailable.

## Technology

- ASP.NET Core Minimal API
- Entity Framework Core with SQLite
- Swagger / Swashbuckle
- .NET MAUI
- MVVM and CommunityToolkit.Mvvm
- .NET 10

## Project layout

```text
TodoSolution.sln
TodoApi/             ASP.NET Core API and SQLite data access
TodoMauiApp/         Windows and Android client
screenshots/         Swagger and app screenshots
```

## Prerequisites

- .NET 10 SDK
- .NET MAUI workload (`dotnet workload install maui`)
- Visual Studio 2022 with the .NET MAUI workload for Windows app deployment
- Android SDK and an emulator for Android deployment

## Run the API

From the repository root:

```powershell
dotnet restore TodoApi\TodoApi.csproj
dotnet run --project TodoApi\TodoApi.csproj --launch-profile TodoApi
```

The API listens at `http://localhost:5050`. On startup, it creates `todo.db` in its working directory if the database does not already exist. Open [Swagger UI](http://localhost:5050/swagger) to inspect and call the endpoints.

| Method | Route | Description |
| --- | --- | --- |
| GET | `/tasks` | List tasks |
| POST | `/tasks` | Create a task (JSON: `{"title":"Read a .NET book","isDone":false}`) |
| PUT | `/tasks/{id}` | Update a task |
| DELETE | `/tasks/{id}` | Delete a task |

## Run the MAUI app

Keep the API running, then build or launch the Windows target:

```powershell
dotnet workload install maui
dotnet build TodoSolution.sln
dotnet run --project TodoMauiApp\TodoMauiApp.csproj --framework net10.0-windows10.0.19041.0
```

For Android, start an Android emulator and use:

```powershell
dotnet build TodoMauiApp\TodoMauiApp.csproj --framework net10.0-android
dotnet run --project TodoMauiApp\TodoMauiApp.csproj --framework net10.0-android
```

The Windows client calls `http://localhost:5050`; the Android emulator calls the host machine through `http://10.0.2.2:5050`.

## Screenshots

### API documentation

![Swagger UI for the Todo API](screenshots/api-swagger.png)

### MAUI client

![Everyday Tasks .NET MAUI application](screenshots/maui-app.png)

## Author

**Mikołaj Andrzej Kuś (Mi1ku)** — [GitHub profile](https://github.com/Mi1ku) — created Everyday Tasks. This project showcases his work with C#, .NET MAUI, ASP.NET Core Minimal APIs, REST, and SQLite.

## Legal notice

Copyright © 2026 Mikołaj Andrzej Kuś (Mi1ku). The original source code and project documentation in this repository are authored by Mi1ku. All rights reserved. This notice does not grant permission to copy, modify, or redistribute the project.

## Notes

The API currently allows any CORS origin for local development. Tighten this policy before deploying the service publicly. The local SQLite database is excluded from Git.
