# TajerBox — Backend

Backend API for TajerBox, a SaaS platform that lets Egyptian merchants create and run
independent online stores on their own domains, with a fixed subscription and no sales commission.

This repository is the backend half of the product. The frontend lives in a separate repository,
`TajerBox-Frontend`. The two are not merged and the frontend is not embedded here.

> **Status: initial solution only.** The solution contains the default ASP.NET Core Web API project
> and nothing else. No business features, no database, no authentication, no endpoints beyond the
> template's sample. The backend architecture has deliberately **not** been decided yet.

## Technology stack

| Layer | Choice |
| --- | --- |
| Language | C# |
| Framework | ASP.NET Core Web API |
| Runtime | .NET 10 (LTS) |
| Database | SQL Server — planned, not configured |
| Data access | Entity Framework Core — planned, not configured |
| IDE | Visual Studio 2026 |

## Prerequisites

- .NET 10 SDK
- Visual Studio 2026 (any edition) — optional if you work from the CLI
- Windows, macOS or Linux; no database is required at this stage

Check the SDK:

```
dotnet --version
```

It should report a 10.x version.

## Open the solution in Visual Studio 2026

1. Open `TajerBox.sln` from the repository root.
2. The solution contains one project, `TajerBox.Api`.
3. Set `TajerBox.Api` as the startup project if Visual Studio does not select it automatically.
4. Press F5. The `https` launch profile starts the API on `https://localhost:7180` and
   `http://localhost:5178`.

## Build and run from the command line

```
dotnet restore
dotnet build
dotnet run --project TajerBox.Api
```

In the Development environment the OpenAPI document is served at `/openapi/v1.json`. The template's
sample endpoint is `GET /weatherforecast`.

The build is verified: `dotnet build -c Release` completes with 0 warnings and 0 errors.

## Current project structure

```
TajerBox-Backend/
├── TajerBox.sln                 # Solution, one project
├── TajerBox.Api/
│   ├── Program.cs               # Application entry point and request pipeline
│   ├── TajerBox.Api.csproj      # Targets net10.0
│   ├── TajerBox.Api.http        # Sample HTTP requests for manual testing
│   ├── appsettings.json
│   ├── appsettings.Development.json
│   └── Properties/
│       └── launchSettings.json  # Local launch profiles and ports
├── .editorconfig
├── .gitignore
└── README.md
```

## Backend architecture has not been decided

There is no layering yet: no Domain, Application, Infrastructure or Shared projects, no modules, no
repository or unit-of-work abstractions, no dependency injection structure beyond the template.

That is intentional. The structure will be chosen when the first real requirements are known, and it
will be recorded as an architecture decision at that point. Do not add layers or patterns in advance
of a requirement that needs them.

## Working in this repository

- `main` is the default branch and is protected: changes arrive through pull requests from feature
  branches, never as direct pushes.
- Commits follow Conventional Commits (`feat:`, `fix:`, `docs:`, `chore:`, …).
- Force pushes to `main` and deletion of `main` are blocked.
