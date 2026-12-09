# Amanet Social Outreach Agent

Amanet is a human-reviewed social listening workflow. It organizes search queries, public social posts, life-event analyses, and outreach message drafts so a person can review each step.

**Messages are never sent automatically.** Approving a suggestion records a human review decision only. Social search, life-event analysis, and message-generation providers are currently unconfigured; their API operations return a clear `503 Service Unavailable` response rather than fabricated results. Posts returned with `isSampleData` are labelled in the frontend.

## Current stack

- Backend: ASP.NET Core Web API on .NET 8
- Architecture: Domain, Application, Infrastructure, and API projects
- Persistence: Entity Framework Core with SQL Server and an existing initial migration
- Frontend: Angular standalone components and TypeScript
- Tests: xUnit unit and API workflow tests

The database provider was changed from the original PostgreSQL plan to SQL Server for the local development setup. No live social network or AI provider integration is included yet.

## Repository layout

```text
backend/
  src/
    Amanet.Domain/          Domain entities and rules
    Amanet.Application/     Use cases and provider/persistence abstractions
    Amanet.Infrastructure/  EF Core, SQL Server, and provider implementations
    Amanet.Api/             HTTP endpoints, validation, Swagger, and error handling
  tests/
    Amanet.Domain.Tests/
    Amanet.Api.Tests/
frontend/
  amanet-web/               Angular single-page application
Amanet.sln
```

## Requirements

- .NET SDK 8
- SQL Server available to the API
- Node.js 24.15 or newer in the 24.x line and npm
- Visual Studio or the .NET CLI

## Configure and run the API

Set the `ConnectionStrings:AmanetDatabase` value outside source control. One local PowerShell option is .NET User Secrets:

```powershell
dotnet user-secrets init --project backend/src/Amanet.Api/Amanet.Api.csproj
dotnet user-secrets set "ConnectionStrings:AmanetDatabase" "Server=localhost;Database=AmanetDb;Trusted_Connection=True;TrustServerCertificate=True;" --project backend/src/Amanet.Api/Amanet.Api.csproj
```

Use the SQL Server instance and authentication method available on your machine. Do not put real credentials in committed configuration files.

Restore the local EF tool and apply the existing migration:

```powershell
dotnet tool restore
dotnet ef database update --project backend/src/Amanet.Infrastructure/Amanet.Infrastructure.csproj --startup-project backend/src/Amanet.Api/Amanet.Api.csproj
```

Run the API from Visual Studio with the `Amanet.Api` launch profile, or from a terminal:

```powershell
dotnet run --project backend/src/Amanet.Api/Amanet.Api.csproj --launch-profile Amanet.Api
```

The launch profile uses `https://localhost:53647` and `http://localhost:53648`. In Development, Swagger UI is at `/swagger` and the health endpoint is `/health`.

## Run the Angular frontend

Start the API first, then in a second terminal:

```powershell
Set-Location frontend/amanet-web
npm ci
npm start
```

Open `http://localhost:4200`. The Angular development server proxies `/api` and `/health` to the API at `https://localhost:53647`. If your API uses another port, update `frontend/amanet-web/proxy.conf.json`.

On Windows, Angular tooling may fail when the repository's physical path contains `&`. In that case, map the repository to a drive letter before running npm commands:

```powershell
subst W: "C:\path\to\repository"
Set-Location W:\frontend\amanet-web
npm ci
npm start
```

The frontend API base path is configured in `frontend/amanet-web/src/environments/`. Use a same-origin reverse proxy or update the production environment when deploying the frontend.

## Build and test

From the repository root:

```powershell
dotnet build Amanet.sln
dotnet test Amanet.sln
```

From `frontend/amanet-web`:

```powershell
npm run build
```

## Formatting

The root `.editorconfig` sets shared indentation and whitespace rules. C# files use the .NET formatter:

```powershell
dotnet format whitespace Amanet.sln
```

From `frontend/amanet-web`, format Angular TypeScript, HTML, CSS, and repository JSON configuration with:

```powershell
npm run format
```

## API workflow

- Create, list, and retrieve search queries; execute a saved query and list its stored posts.
- Retrieve a post and request life-event analysis.
- Retrieve an analysis and request an outreach suggestion.
- List suggestions by review status, retrieve and edit drafts, then approve or reject them.
- Approval is a human review outcome only. There is no message-sending endpoint.

The API currently has no general endpoint for listing all analyses. Search, analysis, and message-generation operations need real provider implementations before they can return live results.
