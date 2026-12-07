# 05: Link Vacancies to Companies

**What to build:** A Backoffice Employee can link a Vacancy to a Company when creating it or later, relink it to another Company, or unlink it again; and deleting a Company also deletes the Vacancies linked to it. See the spec: user stories 10–11, 22, 28–30, 32, 36.

**Blocked by:** 02 (List, update and delete Companies), 04 (List, update and delete Vacancies)

**Status:** resolved

- [x] Vacancy gains an optional `companyId`, included in every Vacancy response as `{ id, title, description, companyId }` (null when unlinked); Company details are not embedded
- [x] `POST /vacancies` accepts an optional `companyId`; omitting it or sending null creates an unlinked Vacancy
- [x] `PUT /vacancies/{id}` can link an unlinked Vacancy, relink it to a different Company, and unlink it with `companyId: null`
- [x] A create or update with a `companyId` that matches no Company returns `400` ValidationProblemDetails with an error on `companyId`; the existence check happens in the Application layer
- [x] Vacancy refers to its Company by id only (no navigation into the Company aggregate); the foreign key is nullable and added by a new EF Core migration
- [x] Deleting a Company also deletes the Vacancies linked to it (cascade)
- [x] Deleting a Company leaves unlinked Vacancies and Vacancies linked to other Companies untouched
- [x] Deleting a Vacancy leaves its Company untouched

## Comments

Resolved on `main` by `/implement-spec`; code-review fixes in `52c1141`.
