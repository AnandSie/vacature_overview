# vacature_overview: autonomous version

This folder (`src_autonomous/`) is the root of this solution. Treat it as the repo root: paths here are
relative to it, and work stays inside it. Git itself runs from the parent folder `vacature_overview/`.

- Read `README.md` for the API, how to run it and the design decisions.
- Run `scripts/check.sh` before committing; it must pass.
- After changing an entity or `VacatureDbContext`, add a migration:
  `dotnet ef migrations add <Name> --project src/VacatureOverview.Api -o Data/Migrations`.
- Every behaviour change gets an integration test in `tests/VacatureOverview.Api.Tests`; web page
  behaviour goes in `WebPageTests` (Playwright).
- In a sandbox where browser downloads are blocked, point the tests at an installed Chromium with
  `PLAYWRIGHT_CHROMIUM_EXECUTABLE` (see `README.md`).
