# Haramain Ride

International booking site for private transportation in Saudi Arabia. Customers send a request. A vehicle is not reserved, and a fare is not confirmed, until an administrator and a verified transport partner say so.

This repository does not depend on any AI platform to build or run.

## Layout

```
HaramainRide.sln
HaramainRide.Client/          Angular 21
src/HaramainRide.Domain/
src/HaramainRide.Application/
src/HaramainRide.Infrastructure/
src/HaramainRide.API/
tests/HaramainRide.Tests/
```

## Prerequisites

- .NET 10 SDK
- Node.js 22 and npm
- SQL Server or SQL Server LocalDB

## First-time setup on Windows

```powershell
cd HaramainRide
copy .env.example .env
```

Set the values in `.env`, then load them for the current terminal:

```powershell
$env:DATABASE_CONNECTION_STRING="Server=localhost;Database=HaramainRide;Trusted_Connection=True;TrustServerCertificate=True"
$env:JWT_SECRET="replace-with-a-random-string-at-least-32-characters"
$env:ADMIN_EMAIL="admin@your-domain.example"
$env:ADMIN_PASSWORD="replace-with-a-long-password"
$env:WHATSAPP_NUMBER=""
```

`WHATSAPP_NUMBER` is digits only, with country code and no plus sign. Leave it empty until you are ready. The Angular app reads the number from the API. It is not stored in the frontend source.

Restore, migrate, and test the API:

```powershell
dotnet restore HaramainRide.sln
dotnet tool install --global dotnet-ef --version 10.0.0
dotnet ef database update --project src/HaramainRide.Infrastructure --startup-project src/HaramainRide.API
dotnet test HaramainRide.sln
dotnet run --project src/HaramainRide.API --launch-profile http
```

The API listens on `http://localhost:5080`. In Development it applies EF Core migrations on startup and seeds cities, routes, and the four vehicles. The administrator account is created only when `ADMIN_EMAIL` and `ADMIN_PASSWORD` are set. Swagger is at `http://localhost:5080/swagger`. Health is `http://localhost:5080/health`.

Angular:

```powershell
cd HaramainRide.Client
npm install
npx ng serve
```

Open `http://localhost:4200`.

Before a production Angular build, replace `API_BASE_URL` in `src/environments/environment.production.ts` with your real API origin, for example `https://api.DOMAIN_NAME`. Then:

```powershell
npx ng build
```

The static files are in `dist/HaramainRide.Client/browser`.

## Booking workflow

1. The customer selects a vehicle and submits pickup, destination, date, time, passengers, and luggage.
2. Angular posts to `POST /api/bookings`.
3. The API validates the request, including passenger capacity for the selected vehicle.
4. The booking is stored with status `Pending` and a reference such as `HR-XXXXXX`.
5. An administrator reviews partner availability and records a fare with `PUT /api/bookings/{reference}/status`.
6. Payment is recorded as `Pending` with `POST /api/operations/payments`.
7. `POST /api/operations/payments/{id}/confirm` requires a provider confirmation reference. It does not invent a successful charge. If the booking is `AwaitingPayment`, that confirmation moves it to `Confirmed`.
8. Only a partner whose status is `Verified` can be assigned.
9. The customer can request cancellation. That does not cancel the booking by itself.

No published vehicle price is seeded. Luggage capacity is left unset until an administrator sets it.

## Main API routes

- `POST /api/auth/register`, `POST /api/auth/login`, `POST /api/auth/refresh`, `POST /api/auth/logout`, `GET /api/auth/me`
- `GET /api/vehicles`, `GET /api/vehicles/{slug}`, admin create, update, status, and delete
- `POST /api/bookings`, `GET /api/bookings/mine`, `GET /api/bookings/{reference}`, cancellation, admin list and status
- `GET /api/catalog/cities`, `GET /api/catalog/routes`, admin city, route, and price writes
- `GET/POST /api/partners`, drivers, and document upload
- `GET/PUT /api/settings/whatsapp`, `GET/PUT /api/settings/website`
- `GET /api/operations/stats`, customers, payments, refunds, commissions, audit
- `GET /health`

Admin routes require a JWT with role `Admin`.

## Production

- Deploy the API and the Angular build separately.
- Set `DATABASE_CONNECTION_STRING`, `JWT_SECRET`, `ADMIN_EMAIL`, `ADMIN_PASSWORD`, and `WHATSAPP_NUMBER` in the host, not in source control.
- Set `Cors:Origins` to `https://DOMAIN_NAME`.
- Set `ApplyMigrationsOnStartup` to false and run `dotnet ef database update` during release.
- Put the API behind HTTPS. Do not commit signing keys or connection strings.
- Configure the web server to serve `index.html` for unknown Angular routes.
- Partner documents are stored under `Uploads:Root` and accept only PDF, JPG, and PNG up to 5 MB.
- Payment provider keys stay empty until you connect a real provider. The API never marks a payment successful without a provider reference.
- Back up the SQL Server database and the uploads folder. Restore by restoring the database, then running the API against it. Migrations are forward-only; test a restore on a copy first.

## GitHub

The private repository is https://github.com/ijazmsd/HaramainRide on branch `main`.

```powershell
cd HaramainRide
git add .
git commit -m "Describe your changes"
git push origin main
```

Do not commit `.env`, `App_Data`, `bin`, `obj`, `node_modules`, or `dist`.

## International SEO

Public pages are prerendered for English, Arabic, Urdu, and Indonesian. See [docs/INTERNATIONAL-SEO.md](docs/INTERNATIONAL-SEO.md). `ng build` writes crawlable HTML, canonical tags, and hreflang. `dotnet ef` migration `SeoContent` adds SEO records and unpublished guide drafts.

Verified in this workspace after the SEO work: `dotnet test` passed (4 tests), `ng build` prerendered 140 routes, and the English Umrah page HTML contained a title, canonical link, five hreflang tags, visible headings, and FAQ structured data. Search Console was not submitted from here. No ranking is guaranteed.

`dotnet ef database update` was not run here because this machine has no SQL Server. NuGet reports known advisories on `Microsoft.AspNetCore.Identity.EntityFrameworkCore` 10.0.0 and transitive `System.Security.Cryptography.Pkcs` 9.0.4. The Identity fix published as 11.0.1 targets .NET 11 and does not install on this .NET 10 project. Review those advisories before production.

