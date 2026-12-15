# MyCountries

A sample app for tracking the countries you've visited. It started in 2015 as an early ASP.NET 5 (vNext) example and was converted in place to .NET 10 and Vue in December 2026. See [How this project was converted](#how-this-project-was-converted).

## Tech

- .NET 10, ASP.NET Core Minimal APIs (MinimalApis.Discovery, one API class per path)
- Entity Framework Core 10 (SQL Server / LocalDB)
- FluentValidation for server-side validation
- Authentication with MSAL (Microsoft Entra ID): the Vue SPA signs in with `@azure/msal-browser`, and the API validates the bearer token with Microsoft.Identity.Web
- Vue 3, TypeScript, Vite, Vue Router file-based routing, zod, Bootstrap 5
- xUnit and NSubstitute, Vitest, Playwright

## Setup

1. Register two apps in Microsoft Entra ID:
   - **API**: expose a scope such as `access_as_user` (Application ID URI `api://<api-client-id>`).
   - **SPA**: platform "Single-page application", redirect URI `http://localhost:5173` (and your production URL), with permission to the API scope.
2. Set `AzureAd:TenantId`, `AzureAd:ClientId` and `AzureAd:Audience` in `MyCountries.Web/appsettings.json` (or user secrets) to the API registration.
3. Copy `MyCountries.Web/ClientApp/.env.example` to `.env.local` and fill in the SPA client ID, authority, and API scope.
4. The app uses a new LocalDB database, `MyCountriesNet10`. Data from the 2015 version isn't migrated.

## Run

```
cd MyCountries.Web
dotnet run                       # API on https://localhost:5001 (migrates and seeds in Development)
cd ClientApp
npm install
npm run dev                      # Vue dev server on http://localhost:5173, proxies /api
```

`npm run build` writes the SPA into `MyCountries.Web/wwwroot`, which the API serves in production.

## Test

```
dotnet test                      # xUnit: API handlers and validators
cd MyCountries.Web/ClientApp
npm test                         # Vitest: schemas, API client, components
npx playwright install chromium   # first time only
npm run test:e2e                 # Playwright integration tests
```

The Playwright tests start Vite in `e2e` mode, which swaps MSAL for a fake signed-in account, and mock `/api` in the browser, so they need neither Entra ID nor SQL Server.

## How this project was converted

The conversion was done with Claude Code (an AI coding assistant), planned first and then carried out in place.

### Starting point

An ASP.NET 5 Beta 8 / DNX application: `project.json` and `.xproj`, `Startup.cs`, MVC 6 controllers and Razor views, Entity Framework 7 beta, ASP.NET Identity 3 beta, AngularJS 1.3 with Bootstrap 3, and bower and gulp. There were no tests and no CI. Because DNX no longer exists, this was a port rather than a package update.

### Decisions made by the project owner

| Question | Decision | Note |
|---|---|---|
| Front end | **Rewrite in Vue** | The suggestion was to keep AngularJS and only replace the tooling. |
| Web layer | **Convert to Minimal APIs** | The suggestion was to keep MVC for the pages. |
| Database | **Regenerate `InitialCreate`** | No upgrade path for existing databases. |
| How to apply changes | **Update the project in place** | Git history is the way back. |
| Authentication | **MSAL instead of Microsoft Identity** | Made during implementation. It replaced the plan to use Identity's API endpoints. |
| Indentation | **2 spaces** | |
| Client testing | **Client-side tests, including Playwright integration tests** | |

The project owner's standing coding conventions also applied: MinimalApis.Discovery, one class per API path, public static handlers, FluentValidation, fluent EF configuration, file-scoped namespaces, one type per file, xUnit with NSubstitute, and Vue with TypeScript and zod.

### Choices the assistant made

These were not put to the owner as questions, so review them.

- **Entra ID app model:** separate API and SPA registrations, with `TenantId` defaulting to `common`.
- **Visit ownership:** a visit first belonged to the token's `preferred_username` claim. This was later changed (step 7).
- **EF Core 10, not 11:** EF Core 11 doesn't target `net10.0`.
- **Social login:** the Facebook, Google, Microsoft account and Twitter providers were removed. The plan said to ask before porting them.
- **Theme:** the vendored HTML theme in `wwwroot/theme` was replaced by plain Bootstrap 5.
- **Seed data:** reduced from four visits (with duplicates) to two, owned by `sample@mycountries.local` instead of a real address.
- **Test mode:** Playwright uses a fake account because it can't sign in to Entra ID.
- **Package reference:** `Microsoft.Bcl.Cryptography` is referenced directly to clear a vulnerability warning.

### What was done

**1. Project and tooling**
- Replaced `project.json`, `.xproj` and `.sln` with `MyCountries.Web.csproj`, `MyCountries.slnx` and `global.json`.
- Removed `project.lock.json`, `hosting.ini`, `web.config`, `Assembly.cs`, bower, gulp and the old `package.json`.
- Added `.editorconfig` (2 spaces) and ran `dotnet format`.

**2. Hosting and configuration**
- `Startup.cs` became `Program.cs`.
- `config.json` became `appsettings.json`.
- `launchSettings.json` now uses `ASPNETCORE_ENVIRONMENT`.

**3. Data**
- `MyCountriesContext` is now a plain `DbContext` (no Identity tables) with options injection and fluent configuration.
- `EnsureCreated()` was replaced by a migration, applied at startup in Development only.
- The repository is async throughout and takes a `CancellationToken`.

**4. API**
- MVC controllers became `Apis/VisitsApi.cs` and `Apis/CountriesApi.cs`.
- A `VisitRequest` record keeps clients from setting `Id` or `UserName`.
- FluentValidation runs through an endpoint filter.
- Editing or deleting someone else's visit returns 403 (was 401), and a missing visit returns 404.
- Editing checks the owner of the stored visit. The old code trusted the `UserName` sent by the client.

**5. Authentication**
- ASP.NET Identity and the account and manage controllers, views and view models were removed.
- The API validates bearer tokens with Microsoft.Identity.Web.
- The SPA uses `@azure/msal-browser` with redirect sign-in.

**6. Front end**
- AngularJS and Razor views became Vue pages under `ClientApp/src/pages`.
- Flag images moved to `ClientApp/public/img/flags`.
- The "First Trip?" checkbox now saves. The old form bound it to `firstTrip`, but the model property was `FirstVisit`.

**7. Security and sharing fixes** (requested by the owner after review)
- Visits are owned by the token's tenant ID + object ID (`tid` + `oid`), not `preferred_username`. No user names or emails are stored or returned.
- Signed-in endpoints require the `access_as_user` scope.
- Sharing is back, as opt-in: **Share** on My Visits creates a random link (`/shared/{id}`). Anyone with the link can see those visits, including notes. There is no way to revoke it yet. It replaces the old `/user/{username}` page.
- Errors are returned as problem details, unknown `/api` paths return 404, and unknown pages show a not-found view.
- The database is now `MyCountriesNet10`, so it can't collide with the 2015 one. `InitialCreate` was regenerated.

**8. Tests and CI**
- `MyCountries.Tests`: 16 tests for API handlers, validation, the repository and the authorization pipeline.
- Vitest: 20 tests. Playwright: 13 tests.
- Added `.github/workflows/ci.yml`.

### Features that did not carry over

- The About and Contact pages.
- Local registration, password reset, two-factor and SMS flows (sign-in is now handled by Entra ID).
- Social login.

### Known gaps

- **Open sign-up:** with `TenantId` set to `common`, a user from any Entra tenant can sign in and add visits.
- **Public notes:** `/api/visits/latest` is anonymous, so the newest visits and their notes are visible to everyone, as in the 2015 app.
- **Share links** can't be revoked or regenerated.
- **Production database:** migrations are only applied automatically in Development.

### Not yet verified

- The app has not been run end to end against real Entra ID registrations or SQL Server.
- `dotnet publish` has not been tried, including whether it picks up the built SPA on a clean checkout.
- The CI workflow has not run.
- Repository tests use the EF Core in-memory provider, not SQL Server.

![Screenshot](screenshot.jpg)

The screenshot shows the 2015 version.
