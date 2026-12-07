# 01: Mark a Vacancy active

**What to build:** A Backoffice Employee can state whether a Vacancy is active when creating or updating it through the REST API, and sees that state when retrieving or listing Vacancies. Only a Vacancy linked to a Company can be active (an Active Vacancy, see `GLOSSARY.md`). The rule lives in the domain and reports through the existing validation exception (ADR 0003). The migration that adds the state also sets it for existing data: linked Vacancies become active and unlinked ones inactive. `isActive` becomes required, so the existing Story 1 tests that create or update Vacancies must start sending it. See the spec: `.scratch/show-companies-with-active-vacancies/spec.md` (user stories 1–15, Implementation Decisions: Domain, Infrastructure, API contract changes).

**Blocked by:** None (can start immediately)

**Status:** ready-for-agent

- [ ] `POST /vacancies` and `PUT /vacancies/{id}` accept a required boolean `isActive`, and the Vacancy is stored with it
- [ ] `GET /vacancies/{id}` and `GET /vacancies` return `isActive` for each Vacancy, inactive ones included
- [ ] A missing `isActive` is rejected with `400` under `isActive`, reported together with any other invalid fields
- [ ] A non-boolean `isActive` (for example a string) is rejected with `400` under `isActive`
- [ ] `isActive: true` with `companyId: null` is rejected with `400` under `isActive`, on create and on update, and an invalid update changes nothing
- [ ] Unlinking an Active Vacancy succeeds only when the same PUT sends `isActive: false`; the Vacancy is never deactivated implicitly
- [ ] Inactive Vacancies can still be created and updated with or without a Company
- [ ] Deleting a Company still deletes its linked Vacancies, active or not
- [ ] One EF Core migration adds the non-null column and sets existing rows: linked to a Company means active, unlinked means inactive
- [ ] Domain tests cover the rules through the Vacancy factory and update method; HTTP tests cover the API behaviour above
- [ ] Existing Story 1 HTTP and domain tests send the active state and otherwise keep their assertions
- [ ] `scripts/check.sh` passes
