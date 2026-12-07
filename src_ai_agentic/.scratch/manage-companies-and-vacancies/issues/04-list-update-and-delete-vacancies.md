# 04: List, update and delete Vacancies

**What to build:** A Backoffice Employee can list all Vacancies, correct a Vacancy by replacing its title and description, and delete a Vacancy. Completes Vacancy CRUD (without the Company link). See the spec: user stories 25–27, 31, 33.

**Blocked by:** 03 (Create and retrieve a Vacancy)

**Status:** resolved

- [x] `GET /vacancies` returns `200` with all Vacancies ordered by title; an empty list when none exist
- [x] `PUT /vacancies/{id}` with a full title and description replaces the Vacancy and returns `204`; a subsequent `GET` shows the new values
- [x] An update is validated with exactly the same rules as a create and returns `400` ValidationProblemDetails with every failed field
- [x] `PUT` on an unknown id returns `404`
- [x] `DELETE /vacancies/{id}` returns `204`, after which `GET` returns `404`
- [x] `DELETE` on an unknown id returns `404`

## Comments

Resolved on `main` by `/implement-spec`; code-review fixes in `52c1141`.
