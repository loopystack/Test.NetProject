# Products demo

Small .NET 8 API + React app. JWT on the product routes; `/health` is open. SQLite by default (`products.db` next to the API).

**Run API:** `cd src/Products.Api` → `dotnet run` → http://localhost:5088  
**Run UI:** `cd client` → `npm install` → `npm run dev` → http://localhost:5173 (proxies to the API)

Login with any username/password to get a token. `GET /api/products?color=Blue` filters by colour.

**Tests:** `dotnet test` from the repo root.

## Diagram

Same idea two ways:

- **Picture:** [docs/architecture.svg](docs/architecture.svg) — open in the repo or any browser.
- **Mermaid** (renders on GitHub):

```mermaid
flowchart LR
  Web[Web/BFF] --> Orders[Orders]
  Web --> Products[Products]
  Web --> Payments[Payments]
  Bus[(Message bus)]
  Orders --> Bus
  Products --> Bus
  Payments --> Bus
```

That’s just how this repo’s “products” piece could sit next to orders/payments with HTTP in front and events on a bus — not production wiring for *this* codebase.
