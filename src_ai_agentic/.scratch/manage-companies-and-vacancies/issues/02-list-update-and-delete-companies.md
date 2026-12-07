# 02: List, update and delete Companies

**What to build:** A Backoffice Employee can list all Companies, correct a Company by replacing its name and Address, and delete a Company. Completes Company CRUD. See the spec: user stories 5–9, 12, 19.

**Blocked by:** 01 (Create and retrieve a Company)

**Status:** resolved

- [x] `GET /companies` returns `200` with all Companies ordered by name; an empty list when none exist
- [x] `PUT /companies/{id}` with a full name and Address replaces the Company and returns `204`; a subsequent `GET` shows the new values
- [x] The Address is replaced as a whole on update
- [x] An update is validated with exactly the same rules as a create and returns `400` ValidationProblemDetails with every failed field
- [x] `PUT` on an unknown id returns `404`
- [x] `DELETE /companies/{id}` returns `204`, after which `GET` returns `404`
- [x] `DELETE` on an unknown id returns `404`

## Comments

Resolved on `main` by `/implement-spec`; code-review fixes in `52c1141`.
