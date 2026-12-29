---
name: scaffold-db
description: >-
  Regenerates the EF Core entities and HabitPalDbContext from the existing
  habitpaldb SQL Server database (database-first). Use when the user asks to
  scaffold, or says they ran a SQL script or changed a table and wants the C#
  models updated.
---

# Scaffold the database

This project is database-first. The user runs SQL scripts on the server themselves, then this skill generates the C# code from the result.

Never create or apply EF migrations, and never run the SQL scripts or change the database.

## Before scaffolding

Generated files are overwritten. In the repository root, run:

`git status --short -- habitpalAPI/Data habitpalAPI/Models/Entities`

If a generated file has uncommitted hand-written code, stop and tell the user. Uncommitted output from an earlier scaffold is fine to overwrite.

## Scaffold

Run from the folder that contains `habitpalAPI.csproj`:

```
dotnet ef dbcontext scaffold "Name=ConnectionStrings:DefaultConnection" Microsoft.EntityFrameworkCore.SqlServer --context HabitPalDbContext --context-dir Data --output-dir Models/Entities --no-onconfiguring --force
```

- Always scaffold every table. Do not add `--table`: the DbContext is rewritten each time, so tables left out would disappear from it.
- Keep the `Name=` form so the connection string stays in `appsettings.json` only.
- The command builds the project first. That build is part of scaffolding, not a verification step.

## If it fails

- `dotnet ef` not found: ask the user before running `dotnet tool install --global dotnet-ef`.
- Build failed because `habitpalAPI.exe` is locked: the API is running. Do not stop it. If no C# code changed since it was started, run the scaffold again with `--no-build`; otherwise ask the user to stop the API.
- Build failed for another reason: run `dotnet build` to see the errors. If an entity changed or was removed, show the user which code still uses it.
- Cannot connect: report the error. Do not change the connection string.

## After scaffolding

1. `--force` does not delete entities for tables that were dropped or renamed. List any file in `Models/Entities` that has no `DbSet` in `Data/HabitPalDbContext.cs` (join tables may have none), and ask before deleting it.
2. Tell the user briefly which entities were added or changed, and pass on any scaffold warnings. If a table they expected is missing, say so: its script may not have been run.

## Custom code

Never hand-edit the generated files. Put extra code in a partial class with the same namespace, in a separate folder: `Models/Extensions` for entities, and `OnModelCreatingPartial` in `Data/HabitPalDbContext.Custom.cs` for the DbContext.
