# Development

Conventions and gotchas the code doesn't state on its own.

## Checks

`scripts/check.sh` is the full guardrail, and CI runs exactly it: build (warnings are errors), all tests, the pending-migration check, and the banned-attribute check. Run it before every commit.

## Migrations

Any change to the EF model needs a migration in the same commit; without one, startup fails and every API test fails with it. From this folder:

```bash
dotnet tool restore
dotnet ef migrations add <Name> --project src/VacancyOverview.Infrastructure --startup-project src/VacancyOverview.Api --output-dir Persistence/Migrations
```

When two branches both added a migration, merge the code, then delete the later migration and generate it again on top of the merged model. Regenerate `VacancyOverviewDbContextModelSnapshot.cs` this way rather than merging it by hand.

A migration that changes existing data (a backfill, a split column) gets a test with `MigrationDatabase` in the API tests: migrate to the migration before it, seed rows with SQL, migrate to the latest, and assert on the rows. `MarkVacanciesActiveTests` is the example.

## API tests

Each test class creates `new ApiFactory()` in a field, creates its `HttpClient` from it, and disposes the factory in `Dispose()`. Every factory gets its own fresh in-memory SQLite database, so tests never share data. Pass a connection string to `ApiFactory` for a file database (used to prove data survives a restart).

Build request bodies with `Requests` (API tests) and Companies and Vacancies with `Valid` (domain tests). A test passes the fields it is about and every value it asserts on, and leaves the rest to the builder, so a new required field is added in the builder once. Spell a body out by hand only when the test is about its shape, such as an omitted or malformed field.

## Validation and errors

- Field rules throw `DomainValidationException`, keyed by the API field name (`name`, `address.city`, `companyId`). `DomainValidationExceptionHandler` turns it into the `400` (ADR 0003).
- A check the domain can't make itself, such as "the linked Company exists", lives in the Application layer and reports through the same exception, together with the domain's own field errors. `LinkedCompany` is the example.
- Request DTO properties are nullable, so an empty or missing field reaches the domain rules. JSON that can't be read at all (wrong type, missing body) is answered by `UnreadableRequestBodyResponse`, keyed by the same API field names.

## Wiring

Register new handlers in `AddApplication` and new repositories in `AddInfrastructure` (each layer's `DependencyInjection.cs`).
