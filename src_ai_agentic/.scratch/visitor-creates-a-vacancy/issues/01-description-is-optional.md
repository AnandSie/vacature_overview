# 01: A Vacancy's description is optional

**What to build:** A Vacancy can be created and updated without a description, everywhere. Missing, `null` or whitespace-only input is stored and returned as `""`, through one domain rule (ADR 0003). The 4000-character maximum stays. The Visitor page at `/` shows an Active Vacancy without a description with its title only. No migration is needed. See the spec: `.scratch/visitor-creates-a-vacancy/spec.md` (user stories 21–24, Implementation Decisions: Domain, Infrastructure, API contract changes, Testing Decisions).

**Blocked by:** none

**Status:** ready-for-agent

- [ ] `POST /vacancies` and `PUT /vacancies/{id}` accept a missing, `null` or whitespace-only `description` and return `"description": ""`
- [ ] A description over 4000 characters is still a `400` under `description`, reported together with other field errors
- [ ] The title stays required, with a maximum of 200 characters
- [ ] Existing tests that expected a missing description to be rejected now assert the new rule
- [ ] On `/`, an Active Vacancy without a description shows its title and no description element
- [ ] Domain tests cover the optional description through `Create` and `Update`
- [ ] `scripts/check.sh` passes
