# vacature_overview: agentic version

This folder (`src_ai_agentic/`) is the root of the agentic solution. Treat it as the repo root: paths in these docs are relative to it, and work stays inside it. Git itself runs from the parent folder `vacature_overview/`.

Before committing, or when adding a migration or writing API tests, read `docs/agents/development.md`.

## Agent skills

### Issue tracker

Issues live as local markdown files under `.scratch/<feature>/` in this folder. See `docs/agents/issue-tracker.md`.

### Triage labels

Default vocabulary (`needs-triage`, `needs-info`, `ready-for-agent`, `ready-for-human`, `wontfix`), recorded as a `Status:` line in each issue file. See `docs/agents/triage-labels.md`.

### Domain docs

Single-context: one `GLOSSARY.md` and `docs/adr/` in this folder. See `docs/agents/domain.md`.
