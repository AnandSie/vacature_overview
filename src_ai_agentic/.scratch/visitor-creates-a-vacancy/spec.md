# Spec: A Visitor creates a Vacancy for a Company

Status: resolved

Source: User Story 3 ("Als een web-gebruiker wil ik een vacature kunnen aanmaken voor een bedrijf. De titel is minimaal verplicht om in te vullen."). Vocabulary follows `GLOSSARY.md`, which now says a Visitor can create a Vacancy for an existing Company and that a Vacancy's description is optional. Decisions respect ADRs 0001–0004 in `docs/adr/`. No new ADR was needed: every decision below is cheap to reverse.

## Problem Statement

A Visitor, meaning an anonymous member of the public, can only look at the Companies with Active Vacancies. Only a Backoffice Employee can create a Vacancy, and only through the backoffice REST API. A Visitor who knows of an opening at a Company has no way to submit it. Every Vacancy also needs a description, though the business only requires a title.

## Solution

A web page in the Api host lets a Visitor create a Vacancy without logging in. The Visitor enters a title, optionally a description, and picks an existing Company. The new Vacancy is linked to that Company and is always inactive, so it doesn't reach the public page until a Backoffice Employee activates it through the existing REST API. A Vacancy's description becomes optional everywhere, including in the REST API.

## User Stories

### Creating a Vacancy (Visitor)

1. As a Visitor, I want a link from the page at `/` to a form for creating a Vacancy, so that I can find it without knowing a special address.
2. As a Visitor, I want to use the form without logging in, so that I can submit a Vacancy freely.
3. As a Visitor, I want to enter a title, so that the Vacancy says what the job is.
4. As a Visitor, I want to optionally enter a description over several lines, so that I can add details when I have them.
5. As a Visitor, I want to pick the Company from a list of every existing Company, including Companies with no Active Vacancies, so that I can create the first Vacancy for any Company.
6. As a Visitor, I want that list ordered by name, ignoring case, so that I can find a Company quickly.
7. As a Visitor, I want a short message instead of the form when no Company exists, so that I don't fill in a form I can't submit.
8. As a Visitor, I want a confirmation after a successful submit saying the Vacancy was received and will appear once it is activated, so that I don't think it was lost when it isn't on `/` yet.
9. As a Visitor, I want an empty form under the confirmation, so that I can submit another Vacancy straight away.
10. As a Visitor, I want refreshing the page after a successful submit not to submit the Vacancy again, so that I don't create duplicates by accident.
11. As a Visitor, I want a submit without a title rejected with a message at the title, so that I know what is missing.
12. As a Visitor, I want a title or description that is too long rejected with a message at that field, so that I know what to shorten.
13. As a Visitor, I want a submit without a Company, or with a Company that no longer exists, rejected with a message at the Company, so that the Vacancy always belongs to a real Company.
14. As a Visitor, I want every invalid field reported at once, so that I can fix everything in one go.
15. As a Visitor, I want the form to keep what I typed and the Company I picked when it is rejected, so that I don't have to start over.
16. As a Visitor, I want all text on the form page in English, like the page at `/`.

### Visitor Vacancies stay out of public view

17. As a Visitor, I want a Vacancy I create never to appear on `/` before a Backoffice Employee activates it, so that the public page only shows reviewed openings.
18. As a Backoffice Employee, I want Vacancies created by Visitors to show up, inactive and linked to their Company, in `GET /vacancies`, so that I can review them.
19. As a Backoffice Employee, I want to activate, edit or delete a Vacancy created by a Visitor exactly like any other Vacancy, so that there is no separate process.
20. As a Backoffice Employee, I want a form submit without a valid anti-forgery token rejected, so that other sites can't submit Vacancies through a Visitor's browser.

### Optional description (everyone)

21. As a Backoffice Employee, I want to create and update a Vacancy without a description through the REST API, so that the API follows the same rule as the form.
22. As a Backoffice Employee, I want a missing, `null` or whitespace-only description stored and returned as `""`, so that clients never have to handle `null`.
23. As a Backoffice Employee, I want a description longer than the maximum still rejected under `description`, so that the length rule is unchanged.
24. As a Visitor, I want an Active Vacancy without a description shown with its title only, with no empty description element, so that the page stays tidy.

## Implementation Decisions

### Domain

- **Vacancy**: the description becomes optional. Missing, `null` and whitespace-only input are stored as `""`. Text is still trimmed, and the 4000-character maximum and the 200-character required title are unchanged. This is one rule for every caller (ADR 0003).
- A Vacancy created by a Visitor must name a Company and is always inactive. These are field rules, so they live in the domain (ADR 0003): a separate factory on Vacancy for the Visitor case reports a missing Company under `companyId`, alongside the other field errors, and never makes the Vacancy active. Whether the Company exists is still checked in the Application layer by `LinkedCompany`.

### Application

- A new use case creates a Visitor's Vacancy from a title, a description and a CompanyId, using the factory above and `LinkedCompany`, so an unknown Company is reported under `companyId` together with the domain's field errors. Its request type has no active field.
- The Company dropdown reuses the existing Company list use case, which is already ordered by name, ignoring case.
- Register the new handler in `AddApplication`.

### Infrastructure

- No schema change: the description column stays non-null and holds `""` when there is no description. No migration.

### Api and pages (ADR 0004)

- A new Razor Page in the Api host, at `/vacancies/new`. It doesn't collide with the REST routes, whose ids are constrained to GUIDs. It is available in every environment and needs no authentication.
- GET shows the form: a title text field, a multi-line description field and a Company dropdown, with no preselected Company. With no Companies, it shows a short message such as "There are no companies yet." instead of the form.
- The form has no `required` or `maxlength` attributes. All validation happens on the server, in the domain.
- POST calls the new use case. On success it redirects (Post/Redirect/Get) back to `/vacancies/new` with a confirmation such as "Your vacancy has been received. It will appear once it has been activated.", shown above an empty form. On a `DomainValidationException`, the page renders again with the entered values and each message next to its field. The exception is keyed by the API field names `title`, `description` and `companyId`, so the form fields use those same names.
- The page uses Razor Pages' default anti-forgery check on POST. CAPTCHA, rate limiting and spam filtering are out of scope.
- The page at `/` gets a link to `/vacancies/new`. An Active Vacancy without a description renders without the description element.
- Text is English, user content is HTML-encoded, and the styling is minimal, with no CSS framework or JavaScript, the same as `/`. Stable markup hooks (class names or data attributes) mark the form, each field's error message, the confirmation and the empty state for the tests.

### API contract changes

- `description` is no longer required on `POST /vacancies` and `PUT /vacancies/{id}`. Missing, `null` or whitespace-only becomes `""`, and the response always holds a string.
- A description over 4000 characters is still a `400` under `description`.
- Nothing else changes: routes, status codes, the `isActive` rules and the Company contract stay as they are. There is no public JSON endpoint for Visitors.

## Testing Decisions

- Tests are written first (red, green, refactor), one behaviour at a time, through public seams only. They never reach into the DbContext, repositories or handler internals.
- **Primary seam: HTTP, in `VacancyOverview.Api.Tests`**, with the existing `ApiFactory` harness and AngleSharp for parsing HTML. Data is set up through the public REST API. The tests check a Visitor's Vacancy through `GET /vacancies`, which shows it is linked and inactive, and through `GET /`, where it doesn't appear.
  - The form page tests GET the page, read the anti-forgery token and cookie from it, and POST the form like a browser would. A small helper next to `Requests` keeps this in one place.
  - **Form scenarios:** Companies in the dropdown, ordered and including Companies without Vacancies. Empty state with no Companies. Successful submit redirects and shows the confirmation with an empty form. Created Vacancy is inactive and linked. Missing title. Too-long title and description. Missing and unknown Company. Several errors at once. Entered values kept after a rejection. A POST without an anti-forgery token is rejected. The link from `/` to the form.
  - **REST API:** create and update without a description, and with `null` or whitespace, each return `""`. A too-long description is still a `400`. Existing tests that expect a missing description to be rejected are changed to the new rule.
  - **Visitor page at `/`:** an Active Vacancy without a description shows its title and no description element.
- **Secondary seam: `VacancyOverview.Domain.Tests`**, through the factories and the update method only. They cover the optional description and the Visitor factory: Company required, always inactive, errors reported together.
- Prior art: `VisitorPage` and `Vacancies` in the API tests, and the Vacancy domain tests.

## Out of Scope

- Authentication, Visitor accounts, CAPTCHA, rate limiting and spam filtering.
- A Visitor choosing whether their Vacancy is active.
- Recording who created a Vacancy (an origin field) or a review queue for Visitor Vacancies.
- A Visitor creating, editing or deleting Companies, or editing or deleting Vacancies.
- Unlinked Vacancies created by a Visitor.
- Browser-side validation and JavaScript.
- A public JSON endpoint for creating Vacancies.
- Dutch or localised page text.
- Notifying a Backoffice Employee of new Visitor Vacancies.

## Further Notes

- This spec replaces one line in Story 2's Out of Scope (`.scratch/show-companies-with-active-vacancies/spec.md`): "Applying to a Vacancy, or any Visitor interaction beyond viewing". A Visitor can now create a Vacancy; applying to one stays out of scope.
- It also changes a Story 1 rule: the description is no longer required.
- Run `scripts/check.sh` before each commit.

## Comments

Resolved on branch `visitor-creates-a-vacancy` by `/implement-spec`: 01 `51381d1`..`b728a95`, 02 `4080c49`..`bba851c`, 03 `e9b3410`..`22268d2`; code-review fixes `e69a0ee`..`8dfddd1` (rejected form still shown when its only Company was deleted, one helper for field errors, Visitor factory checks text without the active-state rule, handler returns nothing, Visitor domain tests use `Valid`).

## Review decisions

- Form messages are the domain's own, so a Visitor sees the API key in "The companyId field is required.": the spec keeps one copy of every rule. Friendlier labels need a spec decision first.
- A `companyId` that is not a GUID binds as `null` and is reported as required, not unknown: it is still a message at the Company (user story 13).
- The form page links back to `/`: harmless navigation, not asked for.
- `/` hides the description element when the description is `""`: that is the stored form of "no description".
- Each API test class keeps its own `CreateCompany` helper: an existing pattern, not changed here.
- Vacancy field keys are string literals, the same as in `Company` and `Address`.
