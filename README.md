# DemoDMS

DemoDMS is an ASP.NET Core MVC document management system built with .NET 7. It provides a folder-based document tree, file upload/download, search, localization, and modern authentication using ASP.NET Core Identity.

## Key Features

- Folder and document management in a hierarchical tree structure
- Document upload, download, edit, and delete operations
- Search across folders and documents
- Persian localization support
- Modern authentication and authorization with ASP.NET Core Identity
- Identity-based login/register UI and secure cookie authentication

## Architecture

- ASP.NET Core MVC application
- Entity Framework Core with SQLite database
- Identity-backed `DemoDMSContext` for user and app data
- Server-side routed controllers for folders and documents
- Razor views with shared layout and localization support

## Prerequisites

- .NET SDK 7.x installed
- Visual Studio 2022 / Visual Studio Code or another .NET-compatible editor
- Optional: latest SQLite tools for database inspection

## Setup

1. Clone the repository.

2. Restore packages:

```powershell
cd c:\Data\Project-Code\Projects\Document-Management-System-main
dotnet restore DemoDMS.csproj --source https://api.nuget.org/v3/index.json
```

3. Build the project:

```powershell
dotnet build DemoDMS.csproj /property:GenerateFullPaths=true /consoleloggerparameters:NoSummary
```

4. Run the application:

```powershell
dotnet run --project DemoDMS.csproj
```

5. Open the browser and navigate to the local URL shown in the console.

## Database

The app uses SQLite and the database file is configured in `appsettings.json` as:

```json
"ConnectionStrings": {
  "DemoDMSContext": "Data Source=DemoDMS.Data.db",
  "DemoDMScnt": "Data Source=DemoDMS.Data.db"
}
```

If the database does not exist, EF Core will create it at runtime when the app is launched.

## Authentication

This project now uses ASP.NET Core Identity for modern authentication.

- Users can register and log in using the default Identity UI pages.
- The `FoldersController` and `DocumentsController` are protected with `[Authorize]`.
- The landing page (`Home/Index`) is available anonymously.
- Login and logout links are shown in the shared layout.

### Default Routes

- `/Identity/Account/Login`
- `/Identity/Account/Register`
- `/Identity/Account/Logout`

## Localization

The app is configured for Persian (`fa`) culture and UI culture using `OrchardCore.Localization.Core` and built-in localization support.

## Notes

- There is a private NuGet feed configured in the workspace that may fail with `401 Unauthorized` during restore. Use the public NuGet source `https://api.nuget.org/v3/index.json` when restoring packages.
- `net7.0` is currently out of support; upgrading to .NET 8 or later is recommended for long-term maintenance.

## Project Structure

- `Program.cs` — application startup and service configuration
- `Data/DemoDMSContext.cs` — EF Core/Identity database context
- `Controllers/` — MVC controllers for Home, Folders, Documents
- `Views/` — Razor views and shared layout
- `Models/` — domain models for Folder and Document entities
- `wwwroot/` — static assets

## Contributing

- Open an issue for bug reports or feature requests.
- Submit a pull request with clean code and a brief description of changes.

## License

This repository does not include a license file. Add one if you want to clarify reuse terms.




