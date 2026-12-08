# FastWax Wax Wizard (2026)

Recommends ski wax from the National Weather Service forecast for a ski area and event time.

This repository combines two projects that were kept in separate repositories until 2025:

| Folder | What it is | Earlier repository |
|---|---|---|
| `WaxWizard/` | ASP.NET Core website (MVC and Razor Pages, Identity, SQL Server) | `FastWax-WaxWizard`, branch `Dec-2025` |
| `WaxWizardService/Wax Wizard Class/` | Wax selection logic and the National Weather Service client | `WaxWizardService`, branch `nws-mapping-fixes` |
| `WaxWizardService/WaxWizardService.Tests/` | Tests for the weather data mapping, using saved NWS responses | new |

The earlier repositories stay on GitHub as the archive of their history.

## Build and test

Open `FastWax.slnx` in Visual Studio 2022 (17.13 or later), or from the repository folder:

```powershell
dotnet build FastWax.slnx
dotnet test FastWax.slnx
```

## Configuration

The website reads its database connection from `ConnectionStrings:DefaultConnection`. Keep real credentials out of
this repository: use `dotnet user-secrets` on development machines and the host's settings on the server.

## Wax selection reasoning

How the Wizard picks harder or softer wax, and why: [docs/Wax-Selection-Reasoning.md](docs/Wax-Selection-Reasoning.md).
