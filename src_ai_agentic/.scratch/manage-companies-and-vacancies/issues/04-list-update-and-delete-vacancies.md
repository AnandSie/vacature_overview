# 04: List, update and delete Vacancies

**What to build:** A Backoffice Employee can list all Vacancies, correct a Vacancy by replacing its title and description, and delete a Vacancy. Completes Vacancy CRUD (without the Company link). See the spec: user stories 25–27, 31, 33.

**Blocked by:** 03 (Create and retrieve a Vacancy)

**Status:** ready-for-agent

- [ ] `GET /vacancies` returns `200` with all Vacancies ordered by title; an empty list when none exist
- [ ] `PUT /vacancies/{id}` with a full title and description replaces the Vacancy and returns `204`; a subsequent `GET` shows the new values
- [ ] An update is validated with exactly the same rules as a create and returns `400` ValidationProblemDetails with every failed field
- [ ] `PUT` on an unknown id returns `404`
- [ ] `DELETE /vacancies/{id}` returns `204`, after which `GET` returns `404`
- [ ] `DELETE` on an unknown id returns `404`
