# Spec: Show Companies with their Active Vacancies to Visitors

Status: resolved

Source: User Story 2 ("Als een web-gebruiker wil ik een lijst van bedrijven met bijbehorende vacaturen kunnen zien. Toon alleen bedrijven waarvan op zijn minst 1 vacature actief is."). Vocabulary follows `GLOSSARY.md`, which defines Active Vacancy and Visitor. Decisions respect ADRs 0001–0004 in `docs/adr/`. ADR 0004 was made for this story.

## Problem Statement

A Visitor, meaning an anonymous member of the public, has no way to see which Companies are offering jobs. Everything lives behind the backoffice REST API, which is not meant for the public. The model can't separate Vacancies that should be public from ones that shouldn't, because a Vacancy has no notion of being active. Any public list would show every Vacancy, including drafts and openings that are no longer current.

## Solution

A Backoffice Employee marks each Vacancy active or inactive through the existing REST API. Only a Vacancy linked to a Company can be active. A public web page, at the site root, lists every Company that has at least one Active Vacancy. For each Company it shows the name, the Address, and its Active Vacancies with title and description. Companies without an Active Vacancy, inactive Vacancies and unlinked Vacancies never appear on the page.

## User Stories

### Marking Vacancies active (Backoffice Employee)

1. As a Backoffice Employee, I want to state whether a new Vacancy is active when I create it, so that I decide whether it is public from the start.
2. As a Backoffice Employee, I want to change whether a Vacancy is active through an update, so that I can publish an opening or withdraw it without deleting it.
3. As a Backoffice Employee, I want the active state to be required on create and on update, so that leaving it out can never quietly publish or withdraw a Vacancy.
4. As a Backoffice Employee, I want a create or update without the active state rejected with an error under `isActive`, so that I know what is missing.
5. As a Backoffice Employee, I want a value for the active state that isn't a boolean rejected with an error under `isActive`, so that malformed input is reported like any other field.
6. As a Backoffice Employee, I want to see whether a Vacancy is active when I retrieve it, so that I know whether Visitors can see it.
7. As a Backoffice Employee, I want to see whether each Vacancy is active in the Vacancy list, so that I can review what is public at a glance.
8. As a Backoffice Employee, I want the Vacancy list to keep showing inactive Vacancies, so that I can still maintain everything.
9. As a Backoffice Employee, I want an attempt to make an unlinked Vacancy active rejected with an error under `isActive`, so that an Active Vacancy always belongs to a Company.
10. As a Backoffice Employee, I want an update that unlinks an Active Vacancy, while still marking it active, rejected with an error under `isActive`, so that a Vacancy is never withdrawn without my explicit choice.
11. As a Backoffice Employee, I want to unlink a Vacancy by sending it as inactive and unlinked in one update, so that I can still turn it back into a draft.
12. As a Backoffice Employee, I want to create and edit inactive Vacancies with or without a Company, so that drafting works as before.
13. As a Backoffice Employee, I want the `isActive` error reported together with any other invalid fields, so that I can fix everything in one go.
14. As a Backoffice Employee, I want Vacancies linked to a Company before this change to become active, and unlinked ones inactive, so that current openings stay public and no existing data breaks the new rule.
15. As a Backoffice Employee, I want deleting a Company to keep deleting its linked Vacancies, active or not, so that Story 1's behaviour is unchanged.

### Viewing the list (Visitor)

16. As a Visitor, I want to open the site root in a browser and see the list, so that I don't need to know any special address.
17. As a Visitor, I want to view the list without logging in, so that I can browse freely.
18. As a Visitor, I want to see only Companies that have at least one Active Vacancy, so that I don't waste time on Companies that aren't hiring.
19. As a Visitor, I want a Company with only inactive Vacancies left out, so that withdrawn openings don't lead me there.
20. As a Visitor, I want a Company with no Vacancies at all left out, so that the list only holds Companies that are hiring.
21. As a Visitor, I want to see each Company's name, so that I know who is offering the jobs.
22. As a Visitor, I want to see each Company's full Address (street, house number, postal code, city), so that I know where it is.
23. As a Visitor, I want to see each Company's Active Vacancies under it, so that I can tell which openings belong to which Company.
24. As a Visitor, I want to see only the Active Vacancies of a Company that also has inactive ones, so that I never see openings that are not public.
25. As a Visitor, I want to never see Vacancies that aren't linked to a Company, so that every opening I see has a Company behind it.
26. As a Visitor, I want to see each Vacancy's title and full description, so that I understand the job without clicking further.
27. As a Visitor, I want Companies ordered by name, ignoring case, so that I can find one quickly.
28. As a Visitor, I want the Vacancies under each Company ordered by title, ignoring case, so that they are easy to scan.
29. As a Visitor, I want line breaks in a description kept, so that long descriptions stay readable.
30. As a Visitor, I want descriptions and all other text shown exactly as entered, never interpreted as markup, so that the page can't be broken or abused by what was typed in.
31. As a Visitor, I want a short message when no Company currently has an Active Vacancy, so that an empty list is not mistaken for a broken page.
32. As a Visitor, I want a change made by a Backoffice Employee to appear the next time I load the page, so that I see the current openings.
33. As a Visitor, I want the page to work in every environment, not only in Development, so that it is usable when deployed.

## Implementation Decisions

### Domain

- **Vacancy** gains an `IsActive` state. Its factory and update method take the active state with title, description and CompanyId. Both go through the same rules.
- New domain rule (ADR 0003): the active state is required. An Active Vacancy must have a CompanyId. Breaking either rule fails under the API field name `isActive`, alongside any other field errors, in the one validation exception. The message for the second rule reads like "An active Vacancy must be linked to a Company."
- The Vacancy never deactivates itself. Unlinking an Active Vacancy without also sending it as inactive is an error, not an implicit change.
- Whether the linked Company exists is still checked in the Application layer, unchanged. The domain rule only looks at whether a CompanyId is present.

### Application

- The Vacancy create and update requests and the Vacancy response carry `isActive`. Request properties stay nullable, so a missing value reaches the domain rule (development notes).
- A new query use case lists Companies with their Active Vacancies. It returns a read model: Companies, each with name and Address, holding its Active Vacancies (title and description), already filtered and ordered. Companies are ordered by name and Vacancies by title, both case-insensitive, matching the Story 1 lists.
- That query sits behind a read interface owned by Application and implemented in Infrastructure. Filtering and ordering happen in the database query, not in the page. It is separate from the backoffice Company and Vacancy repositories, which keep returning every record.
- Handlers are plain classes registered in Application's dependency injection setup, as in Story 1.

### Infrastructure

- The Vacancy table gains a non-null boolean column for the active state.
- One migration adds it. In existing rows, a Vacancy with a CompanyId becomes active and one without becomes inactive.
- The read interface is implemented with EF Core. Companies with no Active Vacancy are left out in the query.

### Api and page (ADR 0004)

- The page is a Razor Page in the existing Api host, served at `/`, with the Razor Pages services and routing added beside the controllers. It is available in every environment.
- It is read-only (GET), needs no authentication, and holds no logic beyond rendering the query's read model.
- Text is in English. Vacancy and Company content is HTML-encoded. Description line breaks render as line breaks, which also means no markdown or HTML interpretation.
- Styling is minimal, with no CSS framework or JavaScript.
- When the read model is empty, the page shows a short message such as "There are no vacancies at the moment."
- There is no public JSON endpoint. The backoffice routes are unchanged apart from the `isActive` field.

### API contract changes

- The Vacancy request shape becomes `{ title, description, companyId, isActive }`. The response shape becomes `{ id, title, description, companyId, isActive }`.
- `isActive` is required on `POST /vacancies` and `PUT /vacancies/{id}`. PUT remains a full replacement.
- `400` ValidationProblemDetails under `isActive` when it is missing, not a boolean, or `true` while `companyId` is null.
- Routes, status codes, ordering and the Company contract are unchanged.

## Testing Decisions

- Tests are written first (red, green, refactor), one behaviour at a time.
- A good test exercises **external behaviour only** through a public seam. It never reaches into the DbContext, repositories, the read interface or handler internals.
- **Primary seam: HTTP, in `VacancyOverview.Api.Tests`.** It is the same `WebApplicationFactory` harness as Story 1, with a fresh in-memory SQLite database for each test class instance.
  - **Backoffice:** `isActive` on create, get, list and update. Missing, non-boolean and active-without-Company errors under `isActive`, reported together with other field errors. Unlinking an Active Vacancy is rejected. Unlinking together with deactivation succeeds.
  - **Page:** `GET /` sets up its data only through the public REST API (`POST /companies`, `POST /vacancies`). It parses the returned HTML with **AngleSharp**, a new test-only dependency, so assertions target structure, not raw strings. The page needs stable markup hooks, such as class names or data attributes, for Company and Vacancy entries. Scenarios:
    - A Company with only inactive Vacancies is hidden.
    - A Company with no Vacancies is hidden.
    - A Company with mixed Vacancies shows only the active ones.
    - Unlinked Vacancies never appear.
    - Address fields are shown.
    - Companies and Vacancies are ordered by name and title, ignoring case.
    - The empty state shows.
    - Markup in content is encoded.
    - Description line breaks are kept.
    - The page answers outside Development.
- **Secondary seam: `VacancyOverview.Domain.Tests`.** These test the new Vacancy rules through the factory and update method only: active state required, active requires a CompanyId, the error comes together with other field errors, and an invalid update changes nothing.
- The existing Story 1 HTTP and domain tests are updated to send the active state, because it is now required. Their assertions otherwise stay as they are.
- The migration's backfill (linked becomes active, unlinked becomes inactive) runs on existing data only. It is checked by reviewing the migration, not by a test.
- Prior art: the Vacancy test classes in `VacancyOverview.Api.Tests` (create/retrieve, list/update/delete, linking) and the Vacancy domain tests.

## Out of Scope

- Authentication, Visitor accounts and any personalisation.
- A public JSON endpoint for the Visitor list.
- Paging, search, filtering, sorting controls and detail pages for Companies or Vacancies.
- Dutch or localised page text.
- A status beyond active and inactive, such as closed, draft or expired, and publication or closing dates.
- Applying to a Vacancy, or any Visitor interaction beyond viewing.
- Design, branding, CSS frameworks, JavaScript and accessibility work beyond semantic HTML.
- Caching of the page.
- A separate web host or frontend app (ADR 0004).
- Filtering the backoffice lists by active state.

## Further Notes

- This spec replaces two lines in Story 1's Out of Scope (`.scratch/manage-companies-and-vacancies/spec.md`): "no Vacancy status" (now active and inactive) and "no frontend or UI beyond the Development API explorer" (now the Visitor page).
- ADR 0004 records why the page is served by the Api host. Don't split it into its own host as part of this story.
- Visitor is a deliberately broad term. If a later story narrows the audience (for example people who apply), rename it in `GLOSSARY.md`, not ad hoc in code.
- Run `scripts/check.sh` before each commit. The model change needs its migration in the same commit (`docs/agents/development.md`).

## Comments

Resolved on branch `show-companies-with-active-vacancies` by `/implement-spec`: 01 `d7be6ce`..`7568c0d`, 02 `44a9273`..`420b76e`, 03 `9338cf6`..`26f0a39`; code-review fixes `1bba1aa`..`b035e8f` (one home for the Active Vacancy predicate and for case-insensitive ordering, Visitor read model reuses AddressResponse, line splitting moved to the page model, lone `\r` test).

## Review decisions

- `ListCompaniesWithActiveVacanciesHandler` only forwards to the reader: pass-through handlers are accepted by ADR 0002 and 0004.
- `ValidationErrors.Add` is public so `Vacancy` can add its cross-field rule; revisit only if more such rules appear.
- Case-insensitive ordering uses SQLite `NOCASE`, which folds ASCII letters only: the same as the Story 1 lists.
- A non-boolean `isActive` fails while the JSON is read, so it is not reported together with other field errors: the same as a malformed `companyId` in Story 1.
- The Visitor read model reuses `AddressResponse`: chosen in the round 1 review to avoid a third copy of the Address fields.
- The four Vacancy fields travel as separate parameters through `Create`, `Update` and `Validate`: the domain does not depend on Application DTOs.
- The Visitor page sends no security headers and has no paging: outside the spec.
