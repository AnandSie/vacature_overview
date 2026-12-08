# 03: A rejected form shows every error and keeps what was entered

**What to build:** When a Visitor's submit at `/vacancies/new` fails validation, the page renders again with a message next to each invalid field and the entered values kept. The messages come from the domain's `DomainValidationException` and from `LinkedCompany`, keyed by `title`, `description` and `companyId` (ADR 0003), so there's no second copy of any rule. See the spec: `.scratch/visitor-creates-a-vacancy/spec.md` (user stories 11–15, Implementation Decisions: Api and pages, Testing Decisions).

**Blocked by:** 02 (A Visitor creates an inactive Vacancy for an existing Company)

**Status:** ready-for-agent

- [ ] A missing or whitespace-only title shows a message at the title
- [ ] A title over 200 or a description over 4000 characters shows a message at that field
- [ ] A missing Company, or one deleted after the form was loaded, shows a message at the Company
- [ ] Several invalid fields are all reported in one response
- [ ] The rejected form keeps the entered title, description and chosen Company
- [ ] A rejected submit creates nothing
- [ ] Each field's error message has a stable markup hook, and messages are HTML-encoded English text
- [ ] `scripts/check.sh` passes
