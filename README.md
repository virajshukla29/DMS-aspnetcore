# DemoDMS

DemoDMS is a document management application built with ASP.NET Core MVC and Entity Framework Core. It supports folder-based document organization, file upload/download, search, localization, and modern authentication using ASP.NET Core Identity.

## Summary

This repository contains the backend and UI for a simple document management system that was originally developed as a software engineering class project. The current version includes:

- Folder and document tree navigation
- Document upload, download, edit, and delete operations
- Search across folders and documents
- Persian localization support
- ASP.NET Core Identity authentication and authorization

## Technologies

- .NET 7
- ASP.NET Core MVC
- Entity Framework Core
- SQLite
- ASP.NET Core Identity
- OrchardCore Localization
- Razor views

## Getting Started

### Prerequisites

- .NET SDK 7.x installed
- Visual Studio 2022, Visual Studio Code, or another .NET-capable editor
- Optional: SQLite viewer for inspecting the database

### Setup

1. Open a terminal in the project folder:

```powershell
cd c:\Data\Project-Code\Projects\Document-Management-System-main
```

2. Restore packages using the public NuGet feed:

```powershell
dotnet restore DemoDMS.csproj --source https://api.nuget.org/v3/index.json
```

3. Build the application:

```powershell
dotnet build DemoDMS.csproj /property:GenerateFullPaths=true /consoleloggerparameters:NoSummary
```

4. Run the application:

```powershell
dotnet run --project DemoDMS.csproj
```

5. Open the URL displayed in the console to use the app.

## Database Configuration

The app uses SQLite and stores its database in the project directory.

Connection strings are defined in `appsettings.json`:

```json
"ConnectionStrings": {
  "DemoDMSContext": "Data Source=DemoDMS.Data.db",
  "DemoDMScnt": "Data Source=DemoDMS.Data.db"
}
```

If the file does not exist, Entity Framework Core will create it automatically on first run.

## Authentication and Authorization

The project now includes ASP.NET Core Identity support.

- Users can register, log in, and log out through the default Identity UI.
- Folder and document controllers are protected with `[Authorize]`.
- The home page remains accessible to anonymous users.
- The shared layout shows login/register or logout links based on authentication state.

### Default Identity endpoints

- `/Identity/Account/Login`
- `/Identity/Account/Register`
- `/Identity/Account/Logout`

## Localization

The app is configured for Persian (`fa`) culture and UI culture.

## Project Structure

- `Program.cs` — application startup, services, and middleware configuration
- `Data/DemoDMSContext.cs` — EF Core database context with Identity support
- `Controllers/` — MVC controllers for home, folders, and documents
- `Views/` — Razor view templates and shared layout
- `Models/` — domain models for folders and documents
- `wwwroot/` — static files and client assets

## Running in Development

For development, use:

```powershell
dotnet watch run --project DemoDMS.csproj
```

This rebuilds and refreshes the app on source changes.

## Notes

- The project currently targets .NET 7, which is out of support. Upgrading to .NET 8 or later is recommended for security and long-term compatibility.
- The workspace may include a private NuGet feed that requires authentication. When package restore fails, use the public NuGet source shown above.

## Contributing

Contributions are welcome. Please open issues for bugs or feature requests and submit pull requests with a clear summary of changes.

## License

This repository does not include a license file. Add one if you want to define usage and distribution terms.


 

