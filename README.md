# Project Manager (Sibers C# Test Task)

This repository contains an ASP.NET Core MVC application that implements the requirements from `C-sharp.md`:

- CRUD for Projects
- CRUD for Employees
- Assign/unassign employees to projects (many-to-many)
- Project manager is one of the employees
- Project listing supports filtering and sorting
- Frontend wizard for creating a project (5 steps)
  - Steps 3 and 4 use AJAX employee search
  - Step 5 implements an HTML5 drag & drop file uploader
- Additional task 1 implemented: Project Tasks (CRUD, assignment to project, author/executor, status ToDo/InProgress/Done, filtering/sorting)
- Additional task 2 implemented: Authorization and roles (Admin/Director, Project Manager, Employee) with ASP.NET Identity.

## Tech

- .NET: `net8.0` (meets the “.NET 7+” requirement)
- Database: SQLite (EF Core Code First + Migrations)
- ORM: Entity Framework Core `8.0.17`
- Local EF CLI tool: `dotnet-ef 8.0.17`
- UI libs (from the default MVC template): Bootstrap `5.1.0`, jQuery `3.6.0`, jQuery Validation `1.19.5`

## Architecture (3-tier)

- Data Access: `src/Sibers.ProjectManager.Data` (EF Core entities, `AppDbContext`, migrations)
- Business Logic: `src/Sibers.ProjectManager.Logic` (services and validation)
- Presentation: `src/Sibers.ProjectManager.Web` (MVC controllers, Razor views, JS)

## Prerequisites

- .NET SDK 8+ installed (`dotnet --version` should work).
- If you installed .NET into `~/.dotnet` (for example via Microsoft `dotnet-install.sh`), make sure it is on your `PATH`:

```bash
export DOTNET_ROOT="$HOME/.dotnet"
export PATH="$DOTNET_ROOT:$PATH"
```

## Run

1. Restore tools and dependencies:

```bash
dotnet tool restore
dotnet restore
```

2. Run the web app:

```bash
dotnet run --project src/Sibers.ProjectManager.Web
```

On startup the application:

- creates `src/Sibers.ProjectManager.Web/App_Data/app.db` (SQLite)
- applies EF migrations
- seeds a small employee set to make the wizard usable immediately

## Test Credentials

- **Admin (Director):** `admin@example.com` / `Admin123!`
- **Project Manager:** `ivan.petrov@example.com` / `Pass123!`
- **Employee:** `anna.smirnova@example.com` / `Pass123!`

## Tests

```bash
dotnet test
```

## Package (Archive)

```bash
./scripts/package.sh
```

## Notes

- Uploaded files are stored on disk under `src/Sibers.ProjectManager.Web/App_Data/uploads/{projectId}/`.
- The repository does not include the SQLite database file (it is generated at runtime).
