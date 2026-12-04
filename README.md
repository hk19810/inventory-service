# Inventory Service

A small ASP.NET Core API that tracks stock levels for warehouse items.

## Projects

- `src/Inventory.Api` – HTTP endpoints (`GET /items`, `GET /items/{sku}`)
- `src/Inventory.Core` – item model and the in-memory store, seeded from JSON

## Run

```
dotnet run --project src/Inventory.Api
```

Package versions are managed centrally in `Directory.Packages.props`, and each project commits its `packages.lock.json`.
