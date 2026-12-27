# E-Commerce Order Management System
[![CI](https://github.com/alexsencion/ecommerce-order-management-system/actions/workflows/ci.yml/badge.svg?branch=develop)](https://github.com/alexsencion/ecommerce-order-management-system/actions/workflows/ci.yml)

## Testing & coverage

```powershell
./scripts/coverage.ps1          # all tests + coverage gate (90% line coverage)
./scripts/coverage.ps1 -Open    # same, then opens the HTML report
```

Excluded from coverage: EF migrations, `ECommerce.TestHelpers`, and classes marked
`[ExcludeFromCodeCoverage]` (each one states its justification).

## Running with Docker

Requires Docker Desktop (Linux containers; WSL 2 backend on Windows).

```powershell
Copy-Item .env.example .env       # set MSSQL_SA_PASSWORD (and Stripe test keys for payments)
docker compose up --build -d
./scripts/smoke.ps1
```

| URL | What |
|---|---|
| http://localhost:8080 | Admin UI (nginx; proxies `/api` to the API) |
| http://localhost:5000/swagger | API docs |
| http://localhost:5000/health/ready | Readiness (API + database) |

**Payments (Stripe test mode):** put `STRIPE_PUBLISHABLE_KEY` and `STRIPE_SECRET_KEY` in `.env`, then
`docker compose --profile stripe run --rm --no-deps stripe listen --print-secret` and copy the `whsec_...`
value into `STRIPE_WEBHOOK_SECRET`. Start with `docker compose --profile stripe up -d`.
Test card: `4242 4242 4242 4242`.

**Frontend development:** `cd ECommerce.Web && npm run dev` (http://localhost:5173). `/api` is proxied
to `API_PROXY_TARGET` (default: the Docker API on port 5000).

`docker compose down` keeps data; `docker compose down -v` deletes the database and invoice volumes.

## Continuous integration

Every pull request and push to `develop` and `main` runs `.github/workflows/ci.yml`:

| Job | What it checks |
|---|---|
| Backend | API builds with warnings as errors; all tests pass; line coverage >= 90% (`scripts/coverage.ps1`) |
| Frontend | TypeScript type-check and Vite production build |
| Docker | Full stack starts healthy via `docker compose up --wait`; `scripts/smoke.ps1` passes |

All three are required to merge into `develop` and `main`. Coverage results appear in each run's
summary, and the full HTML report is attached to the run as an artifact.