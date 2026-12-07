# 03: Visitor list is ordered and renders text safely

**What to build:** The Visitor page lists Companies by name and the Active Vacancies under each Company by title, ignoring case, with the same ordering behaviour as the Story 1 lists, applied in the query. All Company and Vacancy content shows exactly as entered: HTML-encoded, never read as markup, with the line breaks in descriptions kept. See the spec: `.scratch/show-companies-with-active-vacancies/spec.md` (user stories 27–30, Implementation Decisions: Application, Api and page).

**Blocked by:** 02 (Visitor sees Companies with their Active Vacancies at `/`)

**Status:** ready-for-agent

- [ ] Companies on the page are ordered by name, ignoring case
- [ ] Active Vacancies under each Company are ordered by title, ignoring case
- [ ] The ordering is done in the database query, not in the page
- [ ] Markup in any Company or Vacancy field (for example `<script>` in a description) is shown as text, not rendered
- [ ] Line breaks in a Vacancy description are rendered as line breaks
- [ ] HTTP tests cover the ordering, the encoding and the line breaks through the parsed page
- [ ] `scripts/check.sh` passes
