# 01: Mark a Vacancy active

**What to build:** A Backoffice Employee can state whether a Vacancy is active when creating or updating it through the REST API, and sees that state when retrieving or listing Vacancies. Only a Vacancy linked to a Company can be active (an Active Vacancy, see `GLOSSARY.md`). The rule lives in the domain and reports through the existing validation exception (ADR 0003). The migration that adds the state also sets it for existing data: linked Vacancies become active and unlinked ones inactive. `isActive` becomes required, so the existing Story 1 tests that create or update Vacancies must start sending it. See the spec: `.scratch/show-companies-with-active-vacancies/spec.md` (user stories 1–15, Implementation Decisions: Domain, Infrastructure, API contract changes).

**Blocked by:** None (can start immediately)

**Status:** resolved

- [x] `POST /vacancies` and `PUT /vacancies/{id}` accept a required boolean `isActive`, and the Vacancy is stored with it
- [x] `GET /vacancies/{id}` and `GET /vacancies` return `isActive` for each Vacancy, inactive ones included
- [x] A missing `isActive` is rejected with `400` under `isActive`, reported together with any other invalid fields
- [x] A non-boolean `isActive` (for example a string) is rejected with `400` under `isActive`
- [x] `isActive: true` with `companyId: null` is rejected with `400` under `isActive`, on create and on update, and an invalid update changes nothing
- [x] Unlinking an Active Vacancy succeeds only when the same PUT sends `isActive: false`; the Vacancy is never deactivated implicitly
- [x] Inactive Vacancies can still be created and updated with or without a Company
- [x] Deleting a Company still deletes its linked Vacancies, active or not
- [x] One EF Core migration adds the non-null column and sets existing rows: linked to a Company means active, unlinked means inactive
- [x] Domain tests cover the rules through the Vacancy factory and update method; HTTP tests cover the API behaviour above
- [x] Existing Story 1 HTTP and domain tests send the active state and otherwise keep their assertions
- [x] `scripts/check.sh` passes

## Comments

Resolved on branch `show-companies-with-active-vacancies` by `/implement-spec`: `d7be6ce`..`7568c0d`.
