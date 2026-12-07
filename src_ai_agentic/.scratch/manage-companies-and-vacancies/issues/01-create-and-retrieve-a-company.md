# 01: Create and retrieve a Company

**What to build:** A Backoffice Employee can create a Company with a name and an Address and retrieve it again by its id, with invalid input rejected per field. This is the tracer bullet: it stands up every layer of the solution (Domain, Application, Infrastructure, Api, as in ADR 0002), the SQLite database with migrations applied at startup (ADR 0001), the domain-only validation with one global handler turning failures into `400` (ADR 0003), Swagger UI in Development, and both test projects including the HTTP test harness with a fresh in-memory database per test. See the spec: `.scratch/manage-companies-and-vacancies/spec.md` (user stories 1–4, 12–18, 38–41).

**Blocked by:** None (can start immediately)

**Status:** resolved

- [x] Solution `VacancyOverview` on .NET 10 with Domain, Application, Infrastructure and Api projects whose references only point inward; Domain references neither EF Core nor ASP.NET
- [x] Test projects for the Domain (unit) and the Api (HTTP integration through `WebApplicationFactory`, fresh in-memory SQLite per test), written test-first
- [x] Company is a rich entity with a domain-generated Guid id; Address is an immutable value object compared by value
- [x] `POST /companies` with a valid name and Address returns `201`, a `Location` header pointing at the new Company, and the body `{ id, name, address: { street, houseNumber, postalCode, city } }`
- [x] `GET /companies/{id}` returns `200` with the Company; an unknown id returns `404` ProblemDetails
- [x] All string fields are trimmed; an empty or whitespace-only field is rejected
- [x] Maximum lengths are enforced after trimming: name 200, street 200, houseNumber 10, postalCode 10, city 100 (boundary tested at the maximum and one over)
- [x] A missing Address or any missing Address field is rejected
- [x] Invalid input returns `400` ValidationProblemDetails listing every failed field at once, keyed by API field name (e.g. `name`, `address.city`)
- [x] Rules live only in the domain; request DTOs carry no data annotations
- [x] The schema is created by an EF Core migration applied automatically at startup; a created Company is still retrievable after the application restarts against the same database file
- [x] The OpenAPI document and Swagger UI are available in Development only

## Comments

Resolved on `main` by `/implement-spec`; code-review fixes in `52c1141`.
