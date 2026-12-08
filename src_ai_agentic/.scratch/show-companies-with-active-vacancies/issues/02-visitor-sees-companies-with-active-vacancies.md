# 02: Visitor sees Companies with their Active Vacancies at `/`

**What to build:** A Visitor opens the site root and, without logging in, sees every Company that has at least one Active Vacancy: its name and full Address, with only its Active Vacancies (title and description) under it. This is the tracer bullet for the page. It adds Razor Pages to the existing Api host (ADR 0004) and a new Application query use case behind a read interface implemented in Infrastructure, with filtering done in the database query. It also adds AngleSharp to the HTTP tests. See the spec: `.scratch/show-companies-with-active-vacancies/spec.md` (user stories 16–26 and 31–33, Implementation Decisions: Application, Api and page, Testing Decisions).

**Blocked by:** 01 (Mark a Vacancy active)

**Status:** resolved

- [x] `GET /` returns an HTML page, without authentication, in every environment, not only in Development
- [x] Only Companies with at least one Active Vacancy are listed; Companies with only inactive Vacancies, or with no Vacancies, are left out
- [x] Each listed Company shows its name and full Address (street, house number, postal code, city)
- [x] Under each Company only its Active Vacancies appear, each with title and full description; its inactive Vacancies do not
- [x] Unlinked Vacancies never appear
- [x] When no Company qualifies, the page shows a short message such as "There are no vacancies at the moment."
- [x] The page shows changes made through the REST API the next time it is loaded
- [x] Page text is English, the styling is minimal, and the page uses no CSS framework or JavaScript; it has stable markup hooks for Company and Vacancy entries
- [x] HTTP tests set up data only through the public REST API and assert on the HTML parsed with AngleSharp, a test-only dependency
- [x] The backoffice `/companies` and `/vacancies` endpoints are unchanged and still list everything
- [x] `scripts/check.sh` passes

## Comments

Resolved on branch `show-companies-with-active-vacancies` by `/implement-spec`: `44a9273`..`420b76e`; code-review fixes `1bba1aa`..`b035e8f`.
