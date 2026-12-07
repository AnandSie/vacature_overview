# 03: Create and retrieve a Vacancy

**What to build:** A Backoffice Employee can create a Vacancy with a title and a description, not linked to any Company, and retrieve it again by its id, with invalid input rejected per field. Linking to a Company comes in ticket 05. See the spec: user stories 20–21, 23–24, 33–35, 37.

**Blocked by:** 01 (Create and retrieve a Company)

**Status:** ready-for-agent

- [ ] Vacancy is a rich entity (its own aggregate) with a domain-generated Guid id
- [ ] `POST /vacancies` with a valid title and description returns `201`, a `Location` header pointing at the new Vacancy, and the body `{ id, title, description }`
- [ ] `GET /vacancies/{id}` returns `200` with the Vacancy; an unknown id returns `404` ProblemDetails
- [ ] Title and description are trimmed; empty or whitespace-only values are rejected
- [ ] Maximum lengths are enforced after trimming: title 200, description 4000 (boundary tested)
- [ ] Invalid input returns `400` ValidationProblemDetails listing every failed field at once, through the same domain rules and global handler as Companies
- [ ] The Vacancy table is added by a new EF Core migration
