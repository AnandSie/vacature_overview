# Vacature-overzicht (autonomous MVP)

A .NET 10 Web API with Entity Framework Core (SQLite) and a small static web page.

| User story | Where |
|---|---|
| 1. Backoffice manages companies and vacancies over REST | `api/companies`, `api/vacancies` |
| 2. Web user sees companies with their vacancies, only if ≥ 1 is active | `api/overview` and the web page at `/` |
| 3. Web user creates a vacancy for a company, only the title required | `POST api/companies/{id}/vacancies` and the form at `/` |

Authentication and authorisation are out of scope.

## Run

```bash
dotnet run --project src/VacatureOverview.Api
```

Then open `http://localhost:5112/`. The SQLite file `vacatures.db` is created in the content root (the
project folder under `dotnet run`) and migrated on startup
(set `Database:MigrateOnStartup` to `false` to turn that off). Override the location with the
`ConnectionStrings__Vacatures` environment variable.

## Check

```bash
scripts/check.sh
```

Builds with warnings as errors, fails if the EF model has changes without a migration, and runs the
tests:

- API integration tests: each test gets its own in-memory SQLite database, migrated like production.
- Web page tests (`WebPageTests`): drive the page in headless Chromium through Playwright, against the
  app on a real port with a temporary database file. Playwright downloads its Chromium on the first run;
  to use a Chromium that is already installed instead, set `PLAYWRIGHT_CHROMIUM_EXECUTABLE` to its path.

## API

| Method | Route | Body | Result |
|---|---|---|---|
| GET | `/api/companies` | | all companies, by name |
| GET | `/api/companies/{id}` | | 200 / 404 |
| POST | `/api/companies` | `{ name, address }` | 201 + Location / 400 |
| PUT | `/api/companies/{id}` | `{ name, address }` | 200 / 400 / 404 |
| DELETE | `/api/companies/{id}` | | 204 / 404; deletes its vacancies too |
| GET | `/api/companies/{id}/vacancies` | | all vacancies of the company / 404 |
| POST | `/api/companies/{id}/vacancies` | `{ title, description? }` | 201, always active / 400 / 404 |
| GET | `/api/vacancies` | | all vacancies, active and inactive |
| GET | `/api/vacancies/{id}` | | 200 / 404 |
| POST | `/api/vacancies` | `{ title, description?, companyId, isActive? }` | 201 / 400 (also for unknown company) |
| PUT | `/api/vacancies/{id}` | `{ title, description?, companyId, isActive? }` | 200 / 400 / 404 |
| DELETE | `/api/vacancies/{id}` | | 204 / 404 |
| GET | `/api/overview` | | companies with ≥ 1 active vacancy, each with only its active vacancies |

Errors use RFC 9457 problem details. All incoming text is trimmed before validation, so length limits
apply to what is stored; a blank description is stored as `null`. Lists sort names and titles
alphabetically by Dutch rules, ignoring case, so "Éclair" sorts with E. This needs ICU; under invariant
globalization (some slim container images) sorting falls back to ordinal, case-insensitive. A company or vacancy deleted
by another request while a create or update runs gives 404 (or 400 for an unknown `companyId`), never 500.

## Decisions

- **Description is optional.** Story 1 says a vacancy has a title and a description; story 3 says only
  the title is required. So a vacancy always *has* a description field, but only the title is validated
  as required.
- **`IsActive` flag** on vacancies (default `true`) drives story 2. The backoffice sets it through
  `PUT /api/vacancies/{id}`; vacancies created by web users are active.
- **The overview shows only active vacancies.** Inactive ones are hidden from web users.
- **PUT is a full replace**: omitting `isActive` sets it back to `true`, omitting `description` clears it.
- **One project.** Domain, data and API live in folders of a single project; the MVP is too small to
  earn separate assemblies.

## Session log

How this version was built, in one Claude Code session: [`docs/session-log/session.html`](docs/session-log/session.html)
(also as [Markdown](docs/session-log/session.md)).
