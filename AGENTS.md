# AGENTS.md

## Platform requirements

The app must target **Windows, Linux, and macOS**. Verify changes work across all three.

## Conventions

- **Commits**: Follow [Conventional Commits](https://www.conventionalcommits.org/) (e.g. `feat:`, `fix:`, `docs:`, `chore:`).
- **UI pattern**: All screens and components must follow the MVVM pattern using CommunityToolkit.Mvvm. Views (.axaml) should only contain markup and bindings; all logic belongs in ViewModels.

## Build & run

```bash
dotnet build
dotnet run --project InvoiceIssuer.Client
```

## Maintaining this file

Periodically review this file and suggest important information that should be added (e.g., conventions, constraints, domain knowledge discovered during the session). Always ask the user for confirmation before adding anything.
