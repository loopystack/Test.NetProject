# Products API and client

This repository satisfies the **Senior Developer Coding Test**: a **.NET 8** Products Web API with JWT-secured product endpoints, **xUnit** unit and integration tests, a **React (Vite + TypeScript)** client, and a simple **event-driven architecture** sketch.

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js 20+](https://nodejs.org/) (used here with npm)

## Run the API

```powershell
cd D:\DotNet_Test\src\Products.Api
dotnet run
```

- Defaults to `http://localhost:5088` (see `Properties/launchSettings.json`).
- Swagger UI: `http://localhost:5088/swagger` (Development only).
- SQLite file `products.db` is created in the API working directory (override with `ConnectionStrings:Default` or clear it to use the in-memory provider).

### Endpoints

| Method | Path | Auth |
|--------|------|------|
| GET | `/health` | Anonymous — returns `{ "status": "OK" }` |
| POST | `/api/auth/login` | Anonymous — body `{ "username", "password" }`; any non-empty credentials receive a JWT |
| GET | `/api/products` | Bearer JWT — optional `?color=Green` |
| POST | `/api/products` | Bearer JWT — body `{ "name", "color", "price" }` |

JWT settings live under `Jwt` in `appsettings.json` (issuer, audience, signing key, expiry).

## Run the React client

```powershell
cd D:\DotNet_Test\client
npm install
npm run dev
```

Open `http://localhost:5173`. The Vite dev server **proxies** `/api` and `/health` to `http://localhost:5088` (see `vite.config.ts`). Sign in with any non-empty username and password, then create products and filter by color.

For a production build served separately from the API, set `VITE_API_BASE` to the API origin (see `client/.env.example`).

## Tests

```powershell
cd D:\DotNet_Test
dotnet test
```

- **Unit tests**: `ProductService`, JWT issuer.
- **Integration tests**: `WebApplicationFactory` against the full pipeline (health, 401 without token, create + list + color filter with token).

## Architecture (event-driven / microservices sketch)

This API is a single deployable **Products** service. In a larger platform it would exchange events with other bounded contexts (orders, payments) through asynchronous messaging instead of synchronous coupling only.

```mermaid
flowchart LR
  subgraph Clients
    Web[Web app / BFF]
  end

  subgraph Core_services
    Orders[Orders service]
    Products[Products service]
    Payments[Payments service]
  end

  Bus[(Message bus / broker)]

  Web -->|REST| Orders
  Web -->|REST| Products
  Web -->|REST| Payments

  Orders -->|OrderPlaced, ProductReserved| Bus
  Products -->|ProductCreated, StockAdjusted| Bus
  Payments -->|PaymentCaptured, PaymentFailed| Bus

  Orders -.->|subscribe| Bus
  Products -.->|subscribe| Bus
  Payments -.->|subscribe| Bus
```

- **Synchronous**: browsers or a BFF call each service’s HTTP API.
- **Asynchronous**: domain events flow through a **broker** so services stay loosely coupled (e.g. orders reserve stock, payments confirm charges, products react to low stock).

## Publish to GitHub

This environment may not have the `dotnet` CLI on `PATH`; install the SDK, then:

```powershell
cd D:\DotNet_Test
git init
git add .
git commit -m "Add Products API, tests, and React client"
```

Create a **new public repository** on GitHub (no README/license added by GitHub, or pull and merge), then:

```powershell
git remote add origin https://github.com/YOUR_USER/YOUR_REPO.git
git branch -M main
git push -u origin main
```

Share the repository URL (for example `https://github.com/YOUR_USER/YOUR_REPO`) with the reviewer.

## Solution layout

- `src/Products.Api` — ASP.NET Core Web API, EF Core (SQLite or in-memory), JWT bearer auth.
- `tests/Products.Tests` — xUnit unit + integration tests.
- `client` — Vite + React + TypeScript SPA.
