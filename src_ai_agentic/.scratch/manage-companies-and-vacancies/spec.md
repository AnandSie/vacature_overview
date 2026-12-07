# Spec: Manage Companies and Vacancies through a REST API

Status: resolved

Source: User Story 1 ("Als een backoffice medewerker wil ik bedrijven en vacatures beheren door middel van een REST API"). Vocabulary follows `GLOSSARY.md`; decisions respect ADR 0001–0003 in `docs/adr/`.

## Problem Statement

A Backoffice Employee has no way to maintain the Companies that offer jobs or the Vacancies that are open. There is no system of record: they cannot list what exists, add a new Company or Vacancy, correct its details, or remove it when it is no longer relevant.

## Solution

A REST API through which a Backoffice Employee can create, read, update and delete Companies and Vacancies, stored in a database. A Company has a name and an Address. A Vacancy has a title and a description, and can optionally be linked to a Company, either when it is created or later. Invalid input is rejected with a clear, per-field explanation. The API is self-documenting through an OpenAPI document and an interactive UI in Development.

## User Stories

### Companies

1. As a Backoffice Employee, I want to create a Company with a name and an Address, so that it is recorded in the system.
2. As a Backoffice Employee, I want to receive the created Company, including its generated id, in the response, so that I can refer to it afterwards.
3. As a Backoffice Employee, I want the response to a create to tell me where the new Company can be retrieved, so that I can fetch it directly.
4. As a Backoffice Employee, I want to retrieve a single Company by its id, so that I can see its current details.
5. As a Backoffice Employee, I want to list all Companies ordered by name, so that I can find one quickly.
6. As a Backoffice Employee, I want an empty list when no Companies exist, so that the absence of data is not mistaken for an error.
7. As a Backoffice Employee, I want to update a Company by sending its full new name and Address, so that its details are corrected.
8. As a Backoffice Employee, I want to replace a Company's Address as a whole, so that I never end up with a half-updated Address.
9. As a Backoffice Employee, I want to delete a Company, so that Companies that are no longer relevant disappear.
10. As a Backoffice Employee, I want deleting a Company to also delete the Vacancies linked to it, so that no Vacancy is left pointing at a Company that no longer exists.
11. As a Backoffice Employee, I want deleting a Company to leave unlinked Vacancies and Vacancies of other Companies untouched, so that unrelated data is not lost.
12. As a Backoffice Employee, I want a "not found" response when I retrieve, update or delete a Company id that does not exist, so that I know the id is wrong.

### Company validation

13. As a Backoffice Employee, I want a Company without a name to be rejected, so that every Company is identifiable.
14. As a Backoffice Employee, I want a name of only whitespace to be rejected, so that blank names cannot sneak in.
15. As a Backoffice Employee, I want leading and trailing whitespace trimmed from every field, so that stored data is clean.
16. As a Backoffice Employee, I want a Company without a complete Address (street, house number, postal code and city) to be rejected, so that every Company can be located.
17. As a Backoffice Employee, I want fields longer than their maximum length to be rejected, so that data stays within sensible bounds.
18. As a Backoffice Employee, I want all invalid fields reported at once, each under its own field name, so that I can fix everything in one go.
19. As a Backoffice Employee, I want updates to be validated with exactly the same rules as creates, so that a valid Company can never be made invalid.

### Vacancies

20. As a Backoffice Employee, I want to create a Vacancy with a title and a description, so that a job opening is recorded.
21. As a Backoffice Employee, I want to create a Vacancy without linking it to a Company, so that I can draft it before I know which Company it targets.
22. As a Backoffice Employee, I want to create a Vacancy already linked to a Company, so that I don't need a separate step when I know the Company.
23. As a Backoffice Employee, I want to receive the created Vacancy, including its generated id, and its location, so that I can refer to it afterwards.
24. As a Backoffice Employee, I want to retrieve a single Vacancy by its id, so that I can see its details and which Company, if any, it is linked to.
25. As a Backoffice Employee, I want to list all Vacancies ordered by title, so that I can find one quickly.
26. As a Backoffice Employee, I want an empty list when no Vacancies exist, so that the absence of data is not mistaken for an error.
27. As a Backoffice Employee, I want to update a Vacancy's title and description by sending its full new state, so that its details are corrected.
28. As a Backoffice Employee, I want to link an unlinked Vacancy to a Company through an update, so that a drafted Vacancy can be targeted later.
29. As a Backoffice Employee, I want to relink a Vacancy to a different Company through an update, so that mistakes can be corrected.
30. As a Backoffice Employee, I want to unlink a Vacancy from its Company through an update, so that it becomes a draft again.
31. As a Backoffice Employee, I want to delete a Vacancy, so that closed or obsolete openings disappear.
32. As a Backoffice Employee, I want deleting a Vacancy to leave its Company untouched, so that removing one opening doesn't affect the Company.
33. As a Backoffice Employee, I want a "not found" response when I retrieve, update or delete a Vacancy id that does not exist, so that I know the id is wrong.

### Vacancy validation

34. As a Backoffice Employee, I want a Vacancy without a title or description, or with only whitespace, to be rejected, so that every Vacancy is meaningful.
35. As a Backoffice Employee, I want a title or description longer than its maximum to be rejected, so that data stays within sensible bounds.
36. As a Backoffice Employee, I want a create or update that links to a Company id that does not exist to be rejected with an error on the company id field, so that a Vacancy can never point at a missing Company.
37. As a Backoffice Employee, I want all invalid Vacancy fields reported at once, so that I can fix everything in one go.

### Discoverability and operation

38. As a Backoffice Employee, I want an interactive API description in Development, so that I can explore and try the endpoints without extra tools.
39. As a Backoffice Employee, I want errors in one consistent, standard format, so that every error is read the same way.
40. As a Backoffice Employee, I want the API to create and upgrade its database automatically on startup, so that it runs without manual setup.
41. As a Backoffice Employee, I want my data to survive an application restart, so that nothing I entered is lost.

## Implementation Decisions

### Solution shape

- .NET 10, solution and project prefix `VacancyOverview`. English names everywhere; Dutch business terms appear only in `GLOSSARY.md` (the translation table).
- Clean Architecture (ADR 0002), dependencies pointing inward:
  - **Domain**: entities and value objects, and the validation rules. No reference to EF Core or ASP.NET.
  - **Application**: one plain handler per use case (create, get, list, update, delete for each of Company and Vacancy). No MediatR. Request and response DTOs, mapped by hand (no AutoMapper). Defines the repository interfaces it needs.
  - **Infrastructure**: EF Core with SQLite (ADR 0001), the DbContext, `IEntityTypeConfiguration<T>` mappings, repository implementations and migrations.
  - **Api**: MVC controllers (one for Companies, one for Vacancies), composition root, the global exception handler and the OpenAPI setup.

### Domain model

- **Company** (aggregate): `Id` (Guid, created by the domain), `Name`, `Address`. Created through a factory and changed only through an update method that replaces name and Address together; both go through the same rules. No public setters.
- **Address** (value object): `Street`, `HouseNumber`, `PostalCode`, `City`. Immutable, compared by value, no identity, always replaced as a whole. No country: the Netherlands is assumed.
- **Vacancy** (aggregate): `Id` (Guid, created by the domain), `Title`, `Description`, `CompanyId` (optional Guid). Created through a factory and changed only through an update method covering title, description and CompanyId. Refers to its Company by id only, with no navigation into the Company aggregate.
- Vacancy has full CRUD of its own. It is not reached through Company.

### Validation (ADR 0003)

- Rules live only in the domain. Every string field is trimmed, required, and must not be empty after trimming.
- Maximum lengths after trimming: Name 200, Street 200, HouseNumber 10, PostalCode 10, City 100, Title 200, Description 4000. PostalCode has no format check.
- On any failure the domain throws one validation exception carrying every failed field, keyed by the field's API name (for example `name`, `address.city`, `title`).
- The Api has one global exception handler that turns that exception into `400` ValidationProblemDetails. Request DTOs carry no data annotations.
- The existence of a linked Company is checked in the Application layer, through the Company repository, on Vacancy create and update. A missing Company results in a `400` with an error on `companyId`, using the same exception and handler.

### Persistence

- Repository interface per aggregate (`ICompanyRepository`, `IVacancyRepository`) with a save/unit-of-work operation, owned by Application and implemented in Infrastructure.
- Address is stored as columns on the Company table (EF complex type).
- Vacancy has a nullable foreign key to Company with **cascade delete**: deleting a Company deletes its linked Vacancies. Unlinked Vacancies are unaffected.
- Schema managed by EF Core migrations, applied automatically at startup. The SQLite connection string comes from configuration.

### API contract

| Method & route | Success | Errors |
|---|---|---|
| `GET /companies` | `200` list, ordered by name | |
| `POST /companies` | `201` + `Location` + body | `400` |
| `GET /companies/{id}` | `200` | `404` |
| `PUT /companies/{id}` | `204` | `400`, `404` |
| `DELETE /companies/{id}` | `204` | `404` |
| `GET /vacancies` | `200` list, ordered by title | |
| `POST /vacancies` | `201` + `Location` + body | `400` |
| `GET /vacancies/{id}` | `200` | `404` |
| `PUT /vacancies/{id}` | `204` | `400`, `404` |
| `DELETE /vacancies/{id}` | `204` | `404` |

- Company request/response shape: `{ id, name, address: { street, houseNumber, postalCode, city } }` (no `id` in requests). Vacancies are not embedded.
- Vacancy request/response shape: `{ id, title, description, companyId }` where `companyId` may be null (no `id` in requests). Company details are not embedded.
- `PUT` is a full replacement: every field must be sent. Sending `companyId: null` unlinks the Vacancy.
- No paging, filtering or sort parameters on lists.
- All errors are RFC 7807 ProblemDetails. `404` for unknown ids in the route, `400` ValidationProblemDetails for invalid input, including an unknown `companyId`.
- OpenAPI document (built into .NET 10) with Swagger UI, exposed in Development only.

## Testing Decisions

- Tests are written first (red, green, refactor), one behaviour at a time.
- A good test exercises **external behaviour only** through a public seam: it sends input and checks observable output. It never reaches into private state, repositories, the DbContext or handler internals, so the internals can be refactored without breaking tests.
- **Primary seam: the HTTP API.** `VacancyOverview.Api.Tests` drives the real application through `WebApplicationFactory` over HTTP, against a real SQLite database held in memory and fresh for each test. No mocks of repositories or handlers. It covers every user story above: status codes, `Location` headers, response bodies, ordering, per-field validation errors, unknown ids, linking and unlinking, unknown `companyId`, cascade delete, and that unlinked Vacancies survive a Company delete.
- **Secondary seam: the Domain.** `VacancyOverview.Domain.Tests` holds fast unit tests for Company, Address and Vacancy rules (trimming, required fields, maximum length boundaries, all failures reported together, Address equality by value), called through the factories and update methods only.
- No separate Application test project: the handlers are thin and the HTTP tests cover them.
- Prior art: none. This is a new codebase, so these tests set the pattern.
- Framework: xUnit.

## Out of Scope

- Authentication and authorisation (the API is open).
- Localised or Dutch user-facing text: all output is in English.
- Fields beyond the minimum: no Vacancy status, salary, location, dates or contact details, and no Company fields beyond name and Address.
- Country in Address, and postal code format validation.
- Paging, filtering, sorting parameters and search.
- PATCH or partial updates.
- Embedding Vacancies in Company responses, or Company details in Vacancy responses.
- Soft delete, audit trails and concurrency control.
- Any frontend or UI beyond the Development API explorer.
- Deployment, containers and production database choice.

## Further Notes

- This folder (`src_ai_agentic/`) is the solution root. Git runs from the parent folder; keep all work inside this folder.
- The glossary terms Company, Address, Vacancy and Backoffice Employee are canonical. Don't introduce synonyms such as Job, Employer or Location in code.
- Later user stories are expected; this spec deliberately designs for Story 1 only.

## Comments

Resolved on `main` by `/implement-spec`: 01 `a3a0689`, 03 `e98b7d1`, 02 `a87c893`, 04 `51afc67`, 05 `bd42866`; code-review fixes `52c1141` (case-insensitive ordering, malformed-body errors keyed by API field name, HTTP max-length coverage, naming).
