# 02: A Visitor creates an inactive Vacancy for an existing Company

**What to build:** The tracer bullet for the form. There's a new Razor Page at `/vacancies/new` in the Api host (ADR 0004), linked from `/`. It shows a title field, a multi-line description field and a dropdown of every Company. A valid submit creates a Vacancy linked to the chosen Company that is always inactive, then redirects back to the form with a confirmation. This adds a domain factory for the Visitor case (Company required, never active), a new Application use case that uses `LinkedCompany`, and a test helper that posts a form with its anti-forgery token. See the spec: `.scratch/visitor-creates-a-vacancy/spec.md` (user stories 1–10 and 16–20, Implementation Decisions, Testing Decisions).

**Blocked by:** 01 (A Vacancy's description is optional)

**Status:** resolved

- [x] `/` links to `/vacancies/new`
- [x] `GET /vacancies/new` works without authentication, in every environment
- [x] The dropdown lists every Company, including ones without Vacancies, ordered by name ignoring case, with none preselected
- [x] With no Companies, the page shows a short message instead of the form
- [x] A valid submit (title and Company, description optional) creates a Vacancy that `GET /vacancies` shows as linked to that Company and inactive
- [x] That Vacancy does not appear on `/`
- [x] A successful submit redirects (Post/Redirect/Get) to `/vacancies/new`, which shows the confirmation above an empty form
- [x] A POST without a valid anti-forgery token is rejected and creates nothing
- [x] The form has no `required` or `maxlength` attributes. Page text is English, styling is minimal, with no CSS framework or JavaScript, and there are stable markup hooks for the form, the confirmation and the empty state
- [x] Domain tests cover the Visitor factory: Company required, always inactive
- [x] `scripts/check.sh` passes
