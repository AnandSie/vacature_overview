# Vacancy Overview: User Story 2, built with an agentic workflow

Session log of one Claude Code session from 07 December 2026, 22:40 – 08 December 2026, 10:13, with an overnight pause after a subagent hit the usage limit.

## At a glance

| | |
|---|---|
| Your messages and commands | 16 |
| Tool calls by the main agent | 105 |
| Subagents | 16 (4 implementers in worktrees) |
| Subagent tokens | 2,023,894 |
| Commits | 31 |
| Final test count | 208 passing |

## Phases

1. `/grill-with-docs`
2. `/to-spec`
3. `/to-tickets`
4. `/implement-spec`
5. `/code-review`
6. `/code-review loop on PR #2`
7. `/retro`
8. `/code-review loop on PR #4`

## Build progress

| Ticket | What | Commit | Tests passing |
|---|---|---|---|
| 01 | Mark a Vacancy active | `7568c0d` | 194 |
| 02 | Visitor page | `420b76e` | 202 |
| 03 | Ordering and text on the Visitor page | `26f0a39` | 206 |
| Review | Code-review fixes | `b035e8f` | 207 |
| Retro | Shared test builders and backfill test | `fddf2ed` | 208 |

## Subagents

| Task | Model | Tool calls | Tokens | Duration |
|---|---|---|---|---|
| Fix Story 2 code-review findings | Opus | 34 | 120,047 | 290 s |
| Implement ticket 01 active Vacancy | Opus | 47 | 167,027 | 423 s |
| Implement ticket 02 Visitor page | Opus | 50 | 138,728 | 848 s |
| Implement ticket 03 ordering and text | Opus | 27 | 116,403 | 207 s |
| Spec review of Story 2 | Opus | 6 | 110,893 | 34 s |
| Spec review of retro PR | Opus | 9 | 116,612 | 52 s |
| Spec review round 2 | Opus | 3 | 110,148 | 26 s |
| Spec review round 2 retro PR | Opus | 6 | 123,867 | 40 s |
| Spec review round 3 retro PR | Opus | 7 | 127,906 | 44 s |
| Spec review round 4 retro PR | Opus | 9 | 134,382 | 46 s |
| Standards review of Story 2 | Opus | 5 | 108,485 | 28 s |
| Standards review of retro PR | Opus | 7 | 130,419 | 42 s |
| Standards review round 2 | Opus | 5 | 109,514 | 30 s |
| Standards review round 2 retro PR | Opus | 6 | 130,680 | 43 s |
| Standards review round 3 retro PR | Opus | 13 | 145,958 | 70 s |
| Standards review round 4 retro PR | Opus | 10 | 132,825 | 59 s |

## Commits

- `642ad8d` Add spec for showing Companies with Active Vacancies (User Story 2)
- `90471b4` Add tickets for showing Companies with Active Vacancies (User Story 2)
- `d7be6ce` Store whether a Vacancy is active
- `95d44e1` Require the active state of a Vacancy
- `3a4f9f6` Allow only a linked Vacancy to be active
- `4058fa9` Prove a non-boolean isActive is reported under isActive
- `c4f0ffa` Document isActive on the Vacancy request
- `7568c0d` Send isActive in the malformed Vacancy body tests
- `44a9273` Show Companies with their Vacancies on a Visitor page at /
- `dd8dd7b` Show only Active Vacancies under each Company on the Visitor page
- `c6a9d18` Leave Companies without an Active Vacancy off the Visitor page
- `83762d1` Show a message on the Visitor page when no Company has an Active Vacancy
- `420b76e` Prove the Visitor page works outside Development and reflects API changes
- `9338cf6` Order Companies on the Visitor page by name, ignoring case
- `243554a` Order Active Vacancies on the Visitor page by title, ignoring case
- `99dafb4` Prove the Visitor page shows markup in content as text
- `26f0a39` Keep line breaks in Vacancy descriptions on the Visitor page
- `1bba1aa` Reuse AddressResponse for the Visitor read model's Address
- `0a787ee` State "Active Vacancy of this Company" once in the Visitor reader
- `eb842f0` Give case-insensitive ordering one home in Infrastructure
- `8800686` Prove lone carriage returns become line breaks on the Visitor page
- `b035e8f` Split Vacancy descriptions into lines on the page model, not in the view
- `8223ab5` Resolve User Story 2 spec and tickets
- `2623dc8` Merge pull request #2 from AnandSie/show-companies-with-active-vacancies
- `67ad3fc` Build test requests, Companies and Vacancies with shared builders
- `127d29f` Test the Active Vacancy backfill with a step-by-step migration database
- `825654a` Record the settled Story 2 review findings in the spec
- `4f0746f` Keep the rejected Company update test able to catch a partial update
- `c9f3bf1` Name each test's subject and asserted values instead of relying on builder defaults
- `7474b25` Pass each test's subject and asserted values, and only those
- `fddf2ed` Merge pull request #4 from AnandSie/retro-story-2-environment

## Conversation

> Tool calls and long outputs are folded. Internal reasoning and loaded skill instructions are left out.

### /grill-with-docs

**You** · 22:40 · `/grill-with-docs`

> User Story 2
> Als een web-gebruiker wil ik een lijst van bedrijven met bijbehorende
> vacaturen kunnen zien.
> - Toon alleen bedrijven waarvan op zijn minst 1 vacature actief is.

<details><summary>Tool · Skill: grilling</summary>

</details>

<details><summary>Tool · Skill: domain-modeling</summary>

</details>

<details><summary>Tool · Read glossary and list docs, ADRs and issues</summary>

**Command**

```bash
cat GLOSSARY.md; ls docs/adr docs .scratch .scratch/* 2>/dev/null; ls
```

**Output**

```
# Vacancy Overview

A backoffice application in which Backoffice Employees maintain the Companies that offer jobs and the Vacancies that can be linked to them.

The business speaks Dutch; everything else (code, API, documentation) uses the English canonical terms below. This glossary is the translation table: each term lists its Dutch business term, and Dutch words never appear as identifiers.

## Language

**Company**:
An organisation that offers jobs; Vacancies can be linked to it.
_Dutch_: bedrijf
_Avoid_: Employer, Organisation, Business, Bedrijf

**Address**:
The location of a Company, made up of street, house number, postal code and city, in the Netherlands.
_Dutch_: adres
_Avoid_: Location, Adres

**Vacancy**:
A job opening described by a title and a description. It may be linked to one Company, and it can exist before it is linked to any.
_Dutch_: vacature
_Avoid_: Job, Job posting, Opening, Position, Vacature

**Backoffice Employee**:
An internal staff member who maintains Companies and Vacancies.
_Dutch_: backoffice medewerker
_Avoid_: Admin, Operator, User, Medewerker
.scratch:
manage-companies-and-vacancies

.scratch/manage-companies-and-vacancies:
issues
spec.md

docs:
adr
agents
session-log

docs/adr:
0001-sqlite-as-database.md
0002-clean-architecture.md
0003-validation-rules-live-in-the-domain.md
CLAUDE.md
CODING_STANDARDS.md
Directory.Build.props
GLOSSARY.md
VacancyOverview.slnx
docs
dotnet-tools.json
scripts
src
tests
```

</details>

<details><summary>Tool · Read US1 spec, ADRs, and domain files</summary>

**Command**

```bash
cat .scratch/manage-companies-and-vacancies/spec.md; ls .scratch/manage-companies-and-vacancies/issues; head -30 docs/adr/*.md; find src -name '*.cs' -path '*Domain*' | head -30; ls src
```

**Output**

```
# Spec: Manage Companies and Vacancies through a REST API

Status: resolved

Source: User Story 1 ("Als een backoffice medewerker wil ik bedrijven en vacatures beheren door middel van een REST API"). Vocabulary follows `GLOSSARY.md`; decisions respect ADR 0001–0003 in `docs/adr/`.

## Problem Statement

A Backoffice Employee has no way to maintain the Companies that offer jobs or the Vacancies that are open. There is no system of record: they cannot list what exists, add a new Company or Vacancy, correct its details, or remove it when it is no longer relevant.

## Solution

A REST API through which a Backoffice Employee can create, read, update and delete Companies and Vacancies, stored in a database. A Company has a name and an Address. A Vacancy has a title and a description, and can optionally be linked to a Company, either when it is created or later. Invalid input is rejected with a clear, per-field explanation. The API is self-documenting through an OpenAPI document and an interactive UI in Development.

## User Stories

### Companies

1. As a Backoffice Employee, I want to create a Company with a name and an Address, so that it is recorded in the system.
2. As a Backoffice Employee, I want to receive the created Company, including its generated id, in the response, so that I can refer to it afterwards.
3. As a Backoffice Employee, I want the response to a create to tell me where the new Company can be retrieved, so that I can fetch it directly.
4. As a Backoffice Employee, I want to retrieve a single Company by its id, so that I can see its current details.
5. As a Backoffice Employee, I want to list all Companies ordered by name, so that I can find one quickly.
6. As a Backoffice Employee, I want an empty list when no Companies exist, so that the absence of data is not mistaken for an error.
7. As a Backoffice Employee, I want to update a Company by sending its full new name and Address, so that its details are corrected.
8. As a Backoffice Employee, I want to replace a Company's Address as a whole, so that I never end up with a half-updated Address.
9. As a Backoffice Employee, I want to delete a Company, so that Companies that are no longer relevant disappear.
10. As a Backoffice Employee, I want deleting a Company to also delete the Vacancies linked to it, so that no Vacancy is left pointing at a Company that no longer exists.
11. As a Backoffice Employee, I want deleting a Company to leave unlinked Vacancies and Vacancies of other Companies untouched, so that unrelated data is not lost.
12. As a Backoffice Employee, I want a "not found" response when I retrieve, update or delete a Company id that does not exist, so that I know the id is wrong.

### Company validation

13. As a Backoffice Employee, I want a Company without a name to be rejected, so that every Company is identifiable.
14. As a Backoffice Employee, I want a name of only whitespace to be rejected, so that blank names cannot sneak in.
15. As a Backoffice Employee, I want l
… (13609 more characters)
```

</details>

**Claude** · 22:41

I've read the glossary, the Story 1 spec and ADRs 0001–0003. Story 2 conflicts with two things Story 1 put out of scope:

- **"No Vacancy status."** Nothing in the model can mark a Vacancy as "actief". A Vacancy has only a title, a description and an optional Company.
- **"No frontend beyond the Development API explorer."** A "web-gebruiker" is a new actor, and they presumably need something to look at.

So round 1 starts at the root.

❓ **Q1** - **What does "actief" mean for a Vacancy?** There are three ways to read it:
- (a) **Explicit state.** A Backoffice Employee marks each Vacancy active or inactive through the existing REST API.
- (b) **Derived from dates.** A Vacancy is active between a publication date and a closing date.
- (c) **Implicit.** Every Vacancy linked to a Company counts as active, so nothing is added.

Option (c) ignores the word in the story. Option (b) adds two fields plus edge cases: time zones, an open-ended closing date, and "today" in tests.

➡️ (a): an explicit active/inactive state, set by the Backoffice Employee. The glossary term would be **Active Vacancy** (Dutch: *actieve vacature*).

---

❓ **Q2** - **Who is the "web-gebruiker"?** This is a new actor, and the glossary has no word for it. "User" is already on the *Avoid* list because it's too vague next to Backoffice Employee. I take them to be an anonymous member of the public, such as a job seeker, with no login.

➡️ An anonymous public visitor with no authentication. The canonical term would be **Visitor** (Dutch: *web-gebruiker*), with *User*, *Job seeker*, *Candidate* and *Web user* on the Avoid list.

---

❓ **Q3** - **What does the Visitor get: a web page or a public read-only API endpoint?** "Kunnen zien" suggests a page they browse. A public endpoint alone would leave the "seeing" to some future frontend. Which technology the page uses comes in a later round.

➡️ A browsable web page. It replaces the "no frontend" line in Story 1's Out of Scope.

---

❓ **Q4** - **Which Vacancies appear under a Company on the list?** The story only filters Companies ("at least one active Vacancy"). That leaves two readings:
- (a) Only that Company's **active** Vacancies.
- (b) **All** its linked Vacancies, inactive ones included, once the Company qualifies.

Vacancies that aren't linked to any Company never appear on this list, whichever reading you choose.

➡️ (a): only active Vacancies are ever shown to a Visitor. An inactive Vacancy is effectively internal.

---

❓ **Q5** - **What is shown, and in what order?** My proposal:
- **Company:** its name and full Address (street, house number, postal code, city).
- **Vacancy:** its title and full description.
- **Order:** Companies by name, and the Vacancies under each Company by title. Both are case-insensitive, the same as the Story 1 lists.
- No ids, links or detail pages.

➡️ Yes, exactly that.

**You** · 22:45

> yes to all except,
>
> q2 maybe that visitor is too vague. but we have not yet determined what kind of visiotr so maybe visiotor is okay

<details><summary>Tool · Read Vacancy entity, Api layout, agent docs, glossary format</summary>

**Command**

```bash
cat src/VacancyOverview.Domain/Vacancies/Vacancy.cs; ls src/VacancyOverview.Api src/VacancyOverview.Api/Controllers 2>/dev/null; cat docs/agents/development.md docs/agents/issue-tracker.md; ls tests tests/*; cat ~/.claude/skills/domain-modeling/GLOSSARY-FORMAT.md | head -40
```

**Output**

```
namespace VacancyOverview.Domain.Vacancies;

/// <summary>
/// A job opening described by a title and a description. It may be linked to one Company,
/// which it refers to by id only.
/// </summary>
public sealed class Vacancy
{
    public const int TitleMaximumLength = 200;
    public const int DescriptionMaximumLength = 4000;

    private Vacancy(Guid id, string title, string description, Guid? companyId)
    {
        Id = id;
        Title = title;
        Description = description;
        CompanyId = companyId;
    }

    // Used only when the persistence layer materialises a stored Vacancy.
    private Vacancy()
    {
        Title = null!;
        Description = null!;
    }

    public Guid Id { get; }
    public string Title { get; private set; }
    public string Description { get; private set; }

    /// <summary>The id of the Company this Vacancy is linked to, or <c>null</c> when it is unlinked.</summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>
    /// Creates a Vacancy with a new id, linked to <paramref name="companyId"/> or unlinked when it is
    /// <c>null</c>. Every text field is trimmed and checked; all failures are reported together in one
    /// <see cref="DomainValidationException"/>. Whether the Company exists is not checked here.
    /// </summary>
    public static Vacancy Create(string? title, string? description, Guid? companyId)
    {
        var (validTitle, validDescription) = Validate(title, description);
        return new Vacancy(Guid.NewGuid(), validTitle, validDescription, companyId);
    }

    /// <summary>
    /// Replaces the title, description and Company link, checked by exactly the same rules as
    /// <see cref="Create"/>. A <c>null</c> <paramref name="companyId"/> unlinks the Vacancy.
    /// When any field fails, nothing changes.
    /// </summary>
    public void Update(string? title, string? description, Guid? companyId)
    {
        (Title, Description) = Validate(title, description);
        CompanyId = companyId;
    }

    private static (string Title, string Description) Validate(string? title, string? description)
    {
        var errors = new ValidationErrors();
        var validTitle = errors.RequiredText(title, "title", TitleMaximumLength);
        var validDescription = errors.RequiredText(description, "description", DescriptionMaximumLength);
        errors.ThrowIfAny();

        return (validTitle, validDescription);
    }
}
src/VacancyOverview.Api:
Controllers
Errors
Program.cs
Properties
VacancyOverview.Api.csproj
VacancyOverview.Api.http
appsettings.Development.json
appsettings.json
bin
obj

src/VacancyOverview.Api/Controllers:
CompaniesController.cs
VacanciesController.cs
# Development

Conventions and gotchas the code doesn't state on its own.

## Checks

`scripts/check.sh` is the full guardrail, and CI runs exactly it: build (warnings are errors), all tests, the pending-migration check, and the banned-attribute check. Run it before every commit.

## 
… (5257 more characters)
```

</details>

**Claude** · 22:45

Updating the glossary now with the settled terms.

<details><summary>Tool · Add Active Vacancy and Visitor to the glossary</summary>

**Command**

```bash
python3 - <<'EOF'
p='GLOSSARY.md'
s=open(p).read()
s=s.replace("A backoffice application in which Backoffice Employees maintain the Companies that offer jobs and the Vacancies that can be linked to them.",
"An application in which Backoffice Employees maintain the Companies that offer jobs and the Vacancies that can be linked to them, and Visitors see which Companies have Active Vacancies.")
s=s.replace("""_Avoid_: Job, Job posting, Opening, Position, Vacature
""","""_Avoid_: Job, Job posting, Opening, Position, Vacature

**Active Vacancy**:
A Vacancy that a Backoffice Employee has marked as active; only Active Vacancies are shown to Visitors. A Vacancy that is not active is inactive.
_Dutch_: actieve vacature
_Avoid_: Open vacancy, Published vacancy, Live vacancy, Actieve vacature
""")
s=s.rstrip('\n')+"""

**Visitor**:
An anonymous member of the public who views the Companies and their Active Vacancies on the web, without logging in.
_Dutch_: web-gebruiker
_Avoid_: User, Web user, Job seeker, Candidate, Web-gebruiker
"""
open(p,'w').write(s)
EOF
git diff --stat
```

**Output**

```
 src_ai_agentic/GLOSSARY.md | 12 +++++++++++-
 1 file changed, 11 insertions(+), 1 deletion(-)
```

</details>

**Claude** · 22:46

I added **Active Vacancy** and **Visitor** to [GLOSSARY.md](GLOSSARY.md). Visitor is deliberately broad: all we know so far is "anonymous, views the public page". If a later story makes the role specific, for example people who apply, we rename it to that role, such as Job Seeker.

Your answers to Q1 and Q3 open up round 2. Story 1 and the current `Vacancy` entity (`Create` and `Update` take title, description and companyId) frame these questions.

❓ **Q6** - **How does the Backoffice Employee set the state through the API?** Add a boolean `isActive` to the Vacancy request and response. It is **required on both POST and PUT**, with no default. This matches Story 1's rule that a PUT sends every field. A default would be risky: a PUT that leaves the field out would quietly deactivate a Vacancy. The cost is that existing clients and HTTP tests must start sending the field.

The alternative is a `status` enum (`active`/`inactive`), which leaves room for states such as "closed" or "draft". Nothing in the story asks for those yet.

➡️ Yes: a required boolean `isActive` on create and update, returned on GET and in lists.

---

❓ **Q7** - **Can a Vacancy that isn't linked to any Company be active?** It never appears to Visitors either way, because only Companies are listed. Rejecting it would add a cross-field rule, and unlinking an Active Vacancy would then fail.

➡️ Yes, allowed. Active and linked are independent. Only linked Active Vacancies show up on the page.

---

❓ **Q8** - **When the migration runs, which state do Vacancies that already exist get?**
- If they become **inactive**, the public page is empty until someone switches each one on.
- If they become **active**, everything that exists today becomes public at once.

Story 1 treats deletion as the way to remove closed openings, so whatever exists today counts as open.

➡️ Active.

---

❓ **Q9** - **Where does the page live?** This is hard to reverse and a real trade-off, so it's likely an ADR.
- (a) **Razor Pages inside the existing host** (`VacancyOverview.Api`). There is one process and one database, and migrations run once. The tests can drive it through the same `WebApplicationFactory`. The downside is that a project called "Api" now also serves HTML.
- (b) **A new server-rendered project `VacancyOverview.Web`** that references Application and Infrastructure. Presentation is cleanly separated, but you get two hosts sharing one SQLite file and the question of which one runs migrations.
- (c) **A separate frontend app** (for example React) that calls a new public JSON endpoint. This brings a second toolchain and build into a .NET solution.

Under all three, the read logic sits in its own Application query handler (ADR 0002), separate from the backoffice handlers.

➡️ (a): Razor Pages in the existing host, recorded as an ADR.

---

❓ **Q10** - **Is the page the only thing the Visitor gets, with no public JSON endpoint?** The backoffice routes (`/companies`, `/vacancies`) stay as they are and don't filter.

➡️ Yes, page only.

---

❓ **Q11** - **What should the page look like?**
- It sits at `/`.
- Its text is in **English**, to stay consistent with Story 1, which ruled out localised or Dutch text. Vacancy content shows exactly as entered.
- Descriptions are plain text, HTML-encoded, with line breaks kept.
- Styling is minimal, with no CSS framework.
- When no Company qualifies, the page shows a short message, for example "There are no vacancies at the moment.", instead of an empty page.

➡️ Yes, all of it.

**You** · 22:48

> yes to all except
>
> q7
> hmm good one, lets not make that possible. for a visitor "active" would imply linked to a company. A backoffice employee can still make/edit vacancies
>
> q9
> yes something simple for this mvp phase

<details><summary>Tool · Tighten Active Vacancy definition and read ADR format</summary>

**Command**

```bash
python3 - <<'EOF'
p='GLOSSARY.md'
s=open(p).read()
s=s.replace("A Vacancy that a Backoffice Employee has marked as active; only Active Vacancies are shown to Visitors. A Vacancy that is not active is inactive.",
"A Vacancy, linked to a Company, that a Backoffice Employee has marked as active; only Active Vacancies are shown to Visitors. Any other Vacancy is inactive, and an unlinked Vacancy is always inactive.")
open(p,'w').write(s)
EOF
cat ~/.claude/skills/domain-modeling/ADR-FORMAT.md | head -30
```

**Output**

````
# ADR Format

ADRs live in `docs/adr/` and use sequential numbering: `0001-slug.md`, `0002-slug.md`, etc.

Create the `docs/adr/` directory lazily: only when the first ADR is needed.

## Template

```md
# {Short title of the decision}

{1-3 sentences: what's the context, what did we decide, and why.}
```

That's it. An ADR can be a single paragraph. The value is in recording *that* a decision was made and *why*, not in filling out sections.

## Optional sections

Only include these when they add genuine value. Most ADRs won't need them.

- **Status** frontmatter (`proposed | accepted | deprecated | superseded by ADR-NNNN`): useful when decisions are revisited
- **Considered Options**: only when the rejected alternatives are worth remembering
- **Consequences**: only when non-obvious downstream effects need to be called out

## Numbering

Scan `docs/adr/` for the highest existing number and increment by one.

## When to offer an ADR
````

</details>

<details><summary>Tool · Write: ~/Developer/vacature_overview/src_ai_agentic/docs/adr/0004-visitor-page-in-the-api-host.md</summary>

**Content**

```
# The Visitor page is served by the API host

Story 2 adds a web page for Visitors. We serve it as Razor Pages from the existing `VacancyOverview.Api` host, at `/`, so there is one process, one SQLite database and one place that runs migrations, and the page is tested through the same `WebApplicationFactory` as the API. For this MVP phase we rejected a separate `VacancyOverview.Web` host, because two hosts would share one SQLite file and we would have to decide which one migrates it. We also rejected a separate frontend app with a public JSON endpoint, because it would need a second toolchain. The cost is that a project named "Api" also renders HTML. Its read logic still lives in its own Application query handler (ADR 0002), so moving the page to its own host later only means moving the presentation code.
```

</details>

**Claude** · 22:49

I've written both decisions down:
- **Q7:** an Active Vacancy now has to be linked to a Company. I updated its definition in [GLOSSARY.md](GLOSSARY.md) to say so, including that an unlinked Vacancy is always inactive.
- **Q9:** I recorded the choice in [docs/adr/0004-visitor-page-in-the-api-host.md](docs/adr/0004-visitor-page-in-the-api-host.md), including why we chose the simple route for the MVP.

Your Q7 answer reopens a few things, so here is round 3.

❓ **Q12** - **Where is "active requires a Company" enforced, and how is it reported?** `Vacancy` holds both `isActive` and `companyId`, so the domain can check the rule itself (ADR 0003). A create or PUT with `isActive: true` and `companyId: null` returns `400`, with the error under `isActive`. The message would read like "An active Vacancy must be linked to a Company." So unlinking an Active Vacancy means sending `isActive: false` in the same PUT. A PUT that only clears `companyId` is rejected and doesn't quietly deactivate the Vacancy.

➡️ Yes: a domain rule, reported under `isActive`, with no automatic deactivation.

---

❓ **Q13** - **Q8 adjusted: what state do existing Vacancies get in the migration?** "Everything becomes active" no longer works, because it would break the Q12 rule for unlinked Vacancies. Linked Vacancies become active and unlinked Vacancies become inactive.

➡️ Yes.

---

❓ **Q14** - **How is the page tested?** Tests drive `GET /` over HTTP in `VacancyOverview.Api.Tests`, against a fresh in-memory SQLite database, the same way the API tests work. Test data goes in through the public REST API, never the DbContext. The tests parse the returned HTML with a small parser such as AngleSharp, so assertions target structure ("Company X lists Vacancy A, B in that order"), not raw strings. Scenarios to cover:
- A Company with only inactive Vacancies is hidden.
- A Company with no Vacancies is hidden.
- A Company with mixed Vacancies shows only the active ones.
- Ordering, empty state, HTML encoding and line breaks.

➡️ Yes, including AngleSharp as a test-only dependency.

---

❓ **Q15** - **Does the page leave out paging, search, filtering and detail pages, as Story 1 did?** Every qualifying Company and all of its Active Vacancies show on one page.

➡️ Yes, all out of scope.

**You** · 22:50

> yes to all

**Claude** · 22:50

Every question about User Story 2 now has an answer, so the grilling is done. Here is what we agreed, for a final check:

**Domain**
- An **Active Vacancy** is a Vacancy linked to a Company that a Backoffice Employee has marked as active. An unlinked Vacancy is always inactive.
- A **Visitor** is an anonymous member of the public who doesn't log in. The name is deliberately broad for now.

**Backoffice API changes**
- Vacancies get an `isActive` boolean. It is required on POST and PUT and is returned on GET and in lists.
- The domain rejects `isActive: true` when `companyId` is null, with a `400` under `isActive`. Clearing `companyId` never quietly deactivates a Vacancy.
- In the migration, Vacancies linked to a Company become active and unlinked ones become inactive.
- `/companies` and `/vacancies` keep listing every record, active or not.

**Visitor page**
- It is a Razor Page at `/`, served by the existing Api host (ADR 0004). Its read logic lives in its own Application query handler.
- It shows each Company that has at least one Active Vacancy, with its name and full Address. Under each Company it shows only the Active Vacancies, with title and description.
- Companies are sorted by name and Vacancies by title, both case-insensitive.
- The page text is English. Descriptions are plain text, HTML-encoded, with line breaks kept. Styling is minimal.
- When no Company qualifies, the page says there are no vacancies at the moment.
- There is no public JSON endpoint, and no paging, search, filtering or detail pages.

**Tests**
- Tests call `GET /` over HTTP against a fresh in-memory SQLite database. Data is set up through the REST API, and the HTML is parsed with AngleSharp, which is used only in tests.
- They cover hidden Companies, mixed active and inactive Vacancies, ordering, the empty state, HTML encoding and line breaks.

**Files changed (not committed)**
- [GLOSSARY.md](GLOSSARY.md): Active Vacancy and Visitor added, and the context description widened.
- [docs/adr/0004-visitor-page-in-the-api-host.md](docs/adr/0004-visitor-page-in-the-api-host.md): new.

One existing record now needs correcting: Story 1's spec still lists "no Vacancy status" and "no frontend" as out of scope. The Story 2 spec should say it replaces those two lines.

Shall I write this up as the Story 2 spec at `.scratch/show-companies-with-active-vacancies/spec.md`?

### /to-spec

**You** · 22:51 · `/to-spec`

<details><summary>Tool · Read triage labels, issue header format and test project setup</summary>

**Command**

```bash
cat docs/agents/triage-labels.md; head -8 .scratch/manage-companies-and-vacancies/issues/01*.md; git log --oneline -3 -- .scratch; ls tests/VacancyOverview.Api.Tests/Vacancies; grep -n "RootNamespace\|PackageReference" tests/VacancyOverview.Api.Tests/*.csproj
```

**Output**

```
# Triage Labels

The skills speak in terms of five canonical triage roles. This file maps those roles to the actual label strings used in this repo's issue tracker.

| Label in mattpocock/skills | Label in our tracker | Meaning                                  |
| -------------------------- | -------------------- | ---------------------------------------- |
| `needs-triage`             | `needs-triage`       | Maintainer needs to evaluate this issue  |
| `needs-info`               | `needs-info`         | Waiting on reporter for more information |
| `ready-for-agent`          | `ready-for-agent`    | Fully specified, ready for an AFK agent  |
| `ready-for-human`          | `ready-for-human`    | Requires human implementation            |
| `wontfix`                  | `wontfix`            | Will not be actioned                     |

When a skill mentions a role (e.g. "apply the AFK-ready triage label"), use the corresponding label string from this table.

Edit the "Label in our tracker" column to match whatever vocabulary you actually use.
# 01: Create and retrieve a Company

**What to build:** A Backoffice Employee can create a Company with a name and an Address and retrieve it again by its id, with invalid input rejected per field. This is the tracer bullet: it stands up every layer of the solution (Domain, Application, Infrastructure, Api, as in ADR 0002), the SQLite database with migrations applied at startup (ADR 0001), the domain-only validation with one global handler turning failures into `400` (ADR 0003), Swagger UI in Development, and both test projects including the HTTP test harness with a fresh in-memory database per test. See the spec: `.scratch/manage-companies-and-vacancies/spec.md` (user stories 1–4, 12–18, 38–41).

**Blocked by:** None (can start immediately)

**Status:** resolved

8ed1bc0 Resolve User Story 1 spec and tickets
b5dac4d Add tickets for managing Companies and Vacancies (User Story 1)
528b5ef Add spec for managing Companies and Vacancies (User Story 1)
CreateAndRetrieveVacancyTests.cs
LinkVacancyToCompanyTests.cs
ListUpdateAndDeleteVacancyTests.cs
11:    <PackageReference Include="coverlet.collector" Version="6.0.4" />
12:    <PackageReference Include="Microsoft.AspNetCore.Mvc.Testing" Version="10.0.12" />
13:    <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.14.1" />
14:    <PackageReference Include="xunit" Version="2.9.3" />
15:    <PackageReference Include="xunit.runner.visualstudio" Version="3.1.4" />
```

</details>

<details><summary>Tool · Write: ~/Developer/vacature_overview/src_ai_agentic/.scratch/show-companies-with-active-vacancies/spec.md</summary>

**Content**

```
# Spec: Show Companies with their Active Vacancies to Visitors

Status: ready-for-agent

Source: User Story 2 ("Als een web-gebruiker wil ik een lijst van bedrijven met bijbehorende vacaturen kunnen zien. Toon alleen bedrijven waarvan op zijn minst 1 vacature actief is."). Vocabulary follows `GLOSSARY.md`, which defines Active Vacancy and Visitor. Decisions respect ADRs 0001–0004 in `docs/adr/`. ADR 0004 was made for this story.

## Problem Statement

A Visitor, meaning an anonymous member of the public, has no way to see which Companies are offering jobs. Everything lives behind the backoffice REST API, which is not meant for the public. The model can't separate Vacancies that should be public from ones that shouldn't, because a Vacancy has no notion of being active. Any public list would show every Vacancy, including drafts and openings that are no longer current.

## Solution

A Backoffice Employee marks each Vacancy active or inactive through the existing REST API. Only a Vacancy linked to a Company can be active. A public web page, at the site root, lists every Company that has at least one Active Vacancy. For each Company it shows the name, the Address, and its Active Vacancies with title and description. Companies without an Active Vacancy, inactive Vacancies and unlinked Vacancies never appear on the page.

## User Stories

### Marking Vacancies active (Backoffice Employee)

1. As a Backoffice Employee, I want to state whether a new Vacancy is active when I create it, so that I decide whether it is public from the start.
2. As a Backoffice Employee, I want to change whether a Vacancy is active through an update, so that I can publish an opening or withdraw it without deleting it.
3. As a Backoffice Employee, I want the active state to be required on create and on update, so that leaving it out can never quietly publish or withdraw a Vacancy.
4. As a Backoffice Employee, I want a create or update without the active state rejected with an error under `isActive`, so that I know what is missing.
5. As a Backoffice Employee, I want a value for the active state that isn't a boolean rejected with an error under `isActive`, so that malformed input is reported like any other field.
6. As a Backoffice Employee, I want to see whether a Vacancy is active when I retrieve it, so that I know whether Visitors can see it.
7. As a Backoffice Employee, I want to see whether each Vacancy is active in the Vacancy list, so that I can review what is public at a glance.
8. As a Backoffice Employee, I want the Vacancy list to keep showing inactive Vacancies, so that I can still maintain everything.
9. As a Backoffice Employee, I want an attempt to make an unlinked Vacancy active rejected with an error under `isActive`, so that an Active Vacancy always belongs to a Company.
10. As a Backoffice Employee, I want an update that unlinks an Active Vacancy, while still marking it active, rejected with an error under `isActive`, so that a Vacancy is never withdrawn witho
… (10023 more characters)
```

</details>

**Claude** · 22:52

I've written the Story 2 spec and marked it `Status: ready-for-agent`, so it needs no further triage: [.scratch/show-companies-with-active-vacancies/spec.md](.scratch/show-companies-with-active-vacancies/spec.md). Nothing has been built or committed yet.

It has 33 user stories: 15 for Backoffice Employees marking Vacancies active, and 18 for Visitors viewing the page.

The tests use the two seams you agreed to in Q14:
- **HTTP (main seam):** the existing `WebApplicationFactory` harness drives both the `isActive` changes in the REST API and `GET /`. The page tests create their data through the REST API and read the returned page with AngleSharp, a new package used only by the tests.
- **Domain:** tests for the two new Vacancy rules: the active state is required, and an Active Vacancy must be linked to a Company.

Two consequences the spec spells out:
- **Existing tests must change.** `isActive` becomes required, so the Story 1 HTTP and domain tests must start sending it.
- **The migration's data step has no test.** It makes existing linked Vacancies active and unlinked ones inactive, and it is checked by reviewing the migration.

The spec also says which two lines of Story 1's Out of Scope it replaces: "no Vacancy status" and "no frontend".

Uncommitted changes: the new spec, [GLOSSARY.md](GLOSSARY.md) (Active Vacancy and Visitor) and [ADR 0004](docs/adr/0004-visitor-page-in-the-api-host.md).

Shall I commit the glossary, ADR 0004 and the spec?

**You** · 22:52

> Commit the working tree changes with a sensible message.

<details><summary>Tool · Commit glossary, ADR 0004 and Story 2 spec</summary>

**Command**

```bash
cd ~/Developer/vacature_overview && git status --short && git add src_ai_agentic/GLOSSARY.md src_ai_agentic/docs/adr/0004-visitor-page-in-the-api-host.md src_ai_agentic/.scratch/show-companies-with-active-vacancies/spec.md && git commit -q -F - <<'EOF'
Add spec for showing Companies with Active Vacancies (User Story 2)

Define Active Vacancy and Visitor in the glossary, record in ADR 0004
that the Visitor page is served by the Api host, and add the
ready-for-agent spec for the public list and the isActive field.

Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
EOF
git log --oneline -1 && git status --short
```

**Output**

```
 M src_ai_agentic/GLOSSARY.md
?? src_ai_agentic/.scratch/show-companies-with-active-vacancies/
?? src_ai_agentic/docs/adr/0004-visitor-page-in-the-api-host.md
642ad8d Add spec for showing Companies with Active Vacancies (User Story 2)
Shell cwd was reset to ~/Developer/vacature_overview/src_ai_agentic
```

</details>

**Claude** · 22:52

I committed the three files on `main` as `642ad8d`, "Add spec for showing Companies with Active Vacancies (User Story 2)":
- the glossary update
- ADR 0004
- the Story 2 spec

The working tree is now clean, and nothing has been pushed.

**You** · 22:53

> push and then shall we first implement this or grill another user story?

<details><summary>Tool · Push main to the remote</summary>

**Command**

```bash
cd ~/Developer/vacature_overview && git push 2>&1 | tail -3
```

**Output**

```
To github.com:AnandSie/vacature_overview.git
   63da6b2..642ad8d  main -> main
Shell cwd was reset to ~/Developer/vacature_overview/src_ai_agentic
```

</details>

### /to-tickets

**Claude** · 22:53

I pushed `main` to GitHub. Commit `642ad8d` is now on the remote.

**My recommendation is to implement Story 2 first, unless the next story changes the same decisions.** Three reasons:

- **The next spec would rest on code that doesn't exist yet.** Story 2 changes the Vacancy contract, because `isActive` becomes required on every POST and PUT. It also adds a new kind of output, the public page. Any later story will probably build on one of the two. If we grill it now, it rests on decisions that haven't been tested in code.
- **Building it will teach us things.** Serving Razor Pages from the Api host and parsing the page with AngleSharp in tests are both new here. Story 1 gave you a retro with guardrails and coding standards, and Story 2 will likely do the same. That should go into the next grill.
- **The spec is ready.** It's marked `ready-for-agent`, and the decisions are fresh in this session.

**Grill the next story first if** you already know it touches Vacancy state or the Visitor page. Examples are publication or closing dates, a "closed" status, or Visitors applying. Each of those could turn the `isActive` boolean into the wrong model, and changing it on paper is cheaper than migrating it twice.

For implementing, the next step is to break the spec into tickets under `.scratch/show-companies-with-active-vacancies/issues/` and then build them test-first, as in Story 1.

Shall I start by breaking the Story 2 spec into tickets?

**You** · 22:53 · `/to-tickets`

<details><summary>Tool · Count test call sites that create or update Vacancies</summary>

**Command**

```bash
grep -rn "Vacancy.Create\|\.Update(\|/vacancies" tests --include=*.cs | wc -l; grep -rln "/vacancies\|Vacancy.Create" tests --include=*.cs; grep -rn "static.*Post\|Helper\|Extensions" tests --include=*.cs | head
```

**Output**

```
Exit code 1
(eval):1: no matches found: --include=*.cs
       0
(eval):1: no matches found: --include=*.cs
```

</details>

<details><summary>Tool · Count Vacancy create/update call sites per file</summary>

**Command**

```bash
grep -rn --include='*.cs' -e 'Vacancy.Create' -e '\.Update(' -e '"/vacancies' tests src | grep -v /obj/ | awk -F: '{print $1}' | sort | uniq -c
```

**Output**

```
   1 src/VacancyOverview.Application/Companies/UpdateCompanyHandler.cs
   1 src/VacancyOverview.Application/Vacancies/CreateVacancyHandler.cs
   1 src/VacancyOverview.Application/Vacancies/UpdateVacancyHandler.cs
   1 src/VacancyOverview.Domain/Vacancies/Vacancy.cs
   7 tests/VacancyOverview.Api.Tests/MalformedRequestBodyTests.cs
   9 tests/VacancyOverview.Api.Tests/Vacancies/CreateAndRetrieveVacancyTests.cs
  15 tests/VacancyOverview.Api.Tests/Vacancies/LinkVacancyToCompanyTests.cs
  14 tests/VacancyOverview.Api.Tests/Vacancies/ListUpdateAndDeleteVacancyTests.cs
   3 tests/VacancyOverview.Domain.Tests/Companies/CompanyTests.cs
  10 tests/VacancyOverview.Domain.Tests/Vacancies/LinkVacancyToCompanyTests.cs
   9 tests/VacancyOverview.Domain.Tests/Vacancies/UpdateVacancyTests.cs
   7 tests/VacancyOverview.Domain.Tests/Vacancies/VacancyTests.cs
```

</details>

**Claude** · 22:54

Here's my proposed breakdown, based on the spec and the code. No prefactoring ticket is needed. Making `isActive` required touches about 70 places that create or update a Vacancy, all in tests apart from the two handlers. That is a mechanical change that fits inside one ticket and stays green, so it doesn't need the expand-then-contract approach.

1. **Mark a Vacancy active**
   - **Blocked by:** none, so it can start immediately.
   - **What it delivers:** spec stories 1–15.
     - A Backoffice Employee sends `isActive` on POST and PUT and sees it on GET and in the list.
     - A missing or non-boolean value is rejected under `isActive`, and so is `true` on a Vacancy that isn't linked to a Company. These errors come together with any other field errors.
     - Unlinking works only when the same request also deactivates the Vacancy.
     - The migration adds the column and sets the state of existing rows: linked becomes active, unlinked becomes inactive.
     - The Story 1 HTTP and domain tests are updated to send the field, and new domain and HTTP tests cover the rules.
2. **Visitor sees Companies with their Active Vacancies at `/`**
   - **Blocked by:** 1.
   - **What it delivers:** the tracer bullet for the page, spec stories 16–26 and 31–33.
     - It sets up a Razor Page in the Api host (ADR 0004), plus the new query handler and its read interface. It adds AngleSharp to the HTTP tests.
     - The page shows only Companies with at least one Active Vacancy: name and full Address, with only their Active Vacancies (title and description) underneath.
     - Unlinked and inactive Vacancies never appear.
     - When no Company qualifies, it shows the empty-state message.
     - It works outside Development.
3. **Visitor list is ordered and renders text safely**
   - **Blocked by:** 2.
   - **What it delivers:** spec stories 27–30.
     - Companies are ordered by name and Vacancies by title, both ignoring case and applied in the query.
     - All content is HTML-encoded, and line breaks in descriptions are kept.

The order is a straight chain. Ticket 2 needs the active state from ticket 1, and ticket 3 refines the page that ticket 2 builds.

1. Does the granularity feel right? Ticket 3 is small. It could be merged into 2, at the cost of a bigger first slice of the page.
2. Are the blocking edges correct?
3. Should any ticket be merged or split, for example splitting the "active requires a Company" rule out of ticket 1?

**You** · 22:54

> Yes, publish them

<details><summary>Tool · Write the three Story 2 ticket files</summary>

**Command**

```bash
d=.scratch/show-companies-with-active-vacancies/issues && mkdir -p $d && cat > $d/01-mark-a-vacancy-active.md <<'EOF'
# 01: Mark a Vacancy active

**What to build:** A Backoffice Employee can state whether a Vacancy is active when creating or updating it through the REST API, and sees that state when retrieving or listing Vacancies. Only a Vacancy linked to a Company can be active (an Active Vacancy, see `GLOSSARY.md`). The rule lives in the domain and reports through the existing validation exception (ADR 0003). The migration that adds the state also sets it for existing data: linked Vacancies become active and unlinked ones inactive. `isActive` becomes required, so the existing Story 1 tests that create or update Vacancies must start sending it. See the spec: `.scratch/show-companies-with-active-vacancies/spec.md` (user stories 1–15, Implementation Decisions: Domain, Infrastructure, API contract changes).

**Blocked by:** None (can start immediately)

**Status:** ready-for-agent

- [ ] `POST /vacancies` and `PUT /vacancies/{id}` accept a required boolean `isActive`, and the Vacancy is stored with it
- [ ] `GET /vacancies/{id}` and `GET /vacancies` return `isActive` for each Vacancy, inactive ones included
- [ ] A missing `isActive` is rejected with `400` under `isActive`, reported together with any other invalid fields
- [ ] A non-boolean `isActive` (for example a string) is rejected with `400` under `isActive`
- [ ] `isActive: true` with `companyId: null` is rejected with `400` under `isActive`, on create and on update, and an invalid update changes nothing
- [ ] Unlinking an Active Vacancy succeeds only when the same PUT sends `isActive: false`; the Vacancy is never deactivated implicitly
- [ ] Inactive Vacancies can still be created and updated with or without a Company
- [ ] Deleting a Company still deletes its linked Vacancies, active or not
- [ ] One EF Core migration adds the non-null column and sets existing rows: linked to a Company means active, unlinked means inactive
- [ ] Domain tests cover the rules through the Vacancy factory and update method; HTTP tests cover the API behaviour above
- [ ] Existing Story 1 HTTP and domain tests send the active state and otherwise keep their assertions
- [ ] `scripts/check.sh` passes
EOF
cat > $d/02-visitor-sees-companies-with-active-vacancies.md <<'EOF'
# 02: Visitor sees Companies with their Active Vacancies at `/`

**What to build:** A Visitor opens the site root and, without logging in, sees every Company that has at least one Active Vacancy: its name and full Address, with only its Active Vacancies (title and description) under it. This is the tracer bullet for the page. It adds Razor Pages to the existing Api host (ADR 0004) and a new Application query use case behind a read interface implemented in Infrastructure, with filtering done in the database query. It also adds AngleSharp to the HTTP tests. See the spec: `.scratch/show-companies-with-active-vacancies/spec.md` (user stories 16–26 and 31–33, Implementation Decisions: Application, Api and page, Testing Decisions).

**Blocked by:** 01 (Mark a Vacancy active)

**Status:** ready-for-agent

- [ ] `GET /` returns an HTML page, without authentication, in every environment, not only in Development
- [ ] Only Companies with at least one Active Vacancy are listed; Companies with only inactive Vacancies, or with no Vacancies, are left out
- [ ] Each listed Company shows its name and full Address (street, house number, postal code, city)
- [ ] Under each Company only its Active Vacancies appear, each with title and full description; its inactive Vacancies do not
- [ ] Unlinked Vacancies never appear
- [ ] When no Company qualifies, the page shows a short message such as "There are no vacancies at the moment."
- [ ] The page shows changes made through the REST API the next time it is loaded
- [ ] Page text is English, the styling is minimal, and the page uses no CSS framework or JavaScript; it has stable markup hooks for Company and Vacancy entries
- [ ] HTTP tests set up data only through the public REST API and assert on the HTML parsed with AngleSharp, a test-only dependency
- [ ] The backoffice `/companies` and `/vacancies` endpoints are unchanged and still list everything
- [ ] `scripts/check.sh` passes
EOF
cat > $d/03-visitor-list-is-ordered-and-renders-text-safely.md <<'EOF'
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
EOF
ls $d
```

**Output**

```
01-mark-a-vacancy-active.md
02-visitor-sees-companies-with-active-vacancies.md
03-visitor-list-is-ordered-and-renders-text-safely.md
```

</details>

**Claude** · 22:54

I've written the three tickets as files in [.scratch/show-companies-with-active-vacancies/issues/](.scratch/show-companies-with-active-vacancies/issues/). Each one is marked `ready-for-agent`, and they run as a straight chain:

1. [01-mark-a-vacancy-active.md](.scratch/show-companies-with-active-vacancies/issues/01-mark-a-vacancy-active.md) can start immediately.
2. [02-visitor-sees-companies-with-active-vacancies.md](.scratch/show-companies-with-active-vacancies/issues/02-visitor-sees-companies-with-active-vacancies.md) is blocked by 01.
3. [03-visitor-list-is-ordered-and-renders-text-safely.md](.scratch/show-companies-with-active-vacancies/issues/03-visitor-list-is-ordered-and-renders-text-safely.md) is blocked by 02.

Each ticket points to the spec stories it covers and has its own acceptance criteria, ending with `scripts/check.sh` passing. The tickets are not committed yet.

Shall I commit and push the tickets?

**You** · 22:54

> Yes

<details><summary>Tool · Commit and push the Story 2 tickets</summary>

**Command**

```bash
cd ~/Developer/vacature_overview && git add src_ai_agentic/.scratch/show-companies-with-active-vacancies/issues && git commit -q -F - <<'EOF'
Add tickets for showing Companies with Active Vacancies (User Story 2)

Three tracer-bullet tickets in a linear chain: mark a Vacancy active,
the Visitor page at /, and ordering plus safe text rendering.

Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
EOF
git push 2>&1 | tail -1; git log --oneline -1; git status --short
```

**Output**

```
   642ad8d..90471b4  main -> main
90471b4 Add tickets for showing Companies with Active Vacancies (User Story 2)
Shell cwd was reset to ~/Developer/vacature_overview/src_ai_agentic
```

</details>

**Claude** · 22:54

I committed the three tickets on `main` as `90471b4` and pushed them to GitHub. The working tree is clean.

The next step is ticket 01 (mark a Vacancy active), which nothing blocks, so it can start now.

### /implement-spec

**You** · 22:55 · `/implement-spec`

<details><summary>Tool · List branches, worktrees, and how Story 1 tickets were resolved</summary>

**Command**

```bash
cd ~/Developer/vacature_overview && git branch -a && git worktree list && git log --oneline --all | head -20 && cat src_ai_agentic/.scratch/manage-companies-and-vacancies/issues/05*.md | tail -15
```

**Output**

```
+ claude/company-id-delete-bug-088cdb
* main
  remotes/origin/HEAD -> origin/main
  remotes/origin/main
~/Developer/vacature_overview                                                90471b4 [main]
~/Developer/vacature_overview/.claude/worktrees/company-id-delete-bug-088cdb 43d93d8 [claude/company-id-delete-bug-088cdb] prunable
90471b4 Add tickets for showing Companies with Active Vacancies (User Story 2)
642ad8d Add spec for showing Companies with Active Vacancies (User Story 2)
63da6b2 continue (for now) agentic version
1ad5ee7 stop (for now) agentic version
abf99e6 Add session log of the User Story 1 build (Markdown and HTML)
4b53fe7 Add guardrails, development notes and coding standards from the User Story 1 retro
8ed1bc0 Resolve User Story 1 spec and tickets
52c1141 Name the Vacancy list and linked-Company check after what they do
1eaf2f5 Cover every Company field's maximum length over HTTP
9a3d2e3 Report unreadable request bodies by API field name
f4f10d4 List Companies and Vacancies ordered case-insensitively
bd42866 Link Vacancies to Companies, with cascade delete
51afc67 Merge branch 'main' into worktree-agent-a6a3593eb03e34545
66f572e Delete a Vacancy through DELETE /vacancies/{id}
d240074 Replace a Vacancy's title and description through PUT /vacancies/{id}
40229f3 List every Vacancy ordered by title through GET /vacancies
0aa4ab3 Let a Vacancy be updated under the same rules as a create
a87c893 Merge main (Vacancy create/get) into ticket 02
1a17669 Delete a Company through DELETE /companies/{id}
e98b7d1 Cover Vacancy retrieval, unknown ids, trimming and per-field validation over HTTP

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
Shell cwd was reset to ~/Developer/vacature_overview/src_ai_agentic
```

</details>

<details><summary>Tool · Create and switch to the integration branch</summary>

**Command**

```bash
cd ~/Developer/vacature_overview && git checkout -q -b show-companies-with-active-vacancies && git branch --show-current
```

**Output**

```
show-companies-with-active-vacancies
Shell cwd was reset to ~/Developer/vacature_overview/src_ai_agentic
```

</details>

<details><summary>Tool · Subagent: Implement ticket 01 active Vacancy</summary>

**Prompt**

```
You are an implementer. Repo: git root is `vacature_overview/`; all work stays inside its `src_ai_agentic/` folder (treat that as the solution root; read `src_ai_agentic/CLAUDE.md` first, then `docs/agents/development.md` and `CODING_STANDARDS.md` there).

Ticket: `src_ai_agentic/.scratch/show-companies-with-active-vacancies/issues/01-mark-a-vacancy-active.md`
Spec: `src_ai_agentic/.scratch/show-companies-with-active-vacancies/spec.md`
Vocabulary: `src_ai_agentic/GLOSSARY.md`; ADRs in `src_ai_agentic/docs/adr/`.

Steps:
1. Confirm your worktree is based on the integration branch `show-companies-with-active-vacancies` (tip currently `90471b4`). If not, `git reset --hard show-companies-with-active-vacancies`.
2. Call the Skill tool with `tdd` and build the ticket test-first. Implement only ticket 01 (no Visitor page). The migration must be generated with the documented `dotnet ef` command and include the backfill (linked → active, unlinked → inactive) in its Up method.
3. Make small, focused commits on your own branch (end each message with `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`). Run `src_ai_agentic/scripts/check.sh` before each commit; it must pass.
4. Do not edit the ticket's Status or checkboxes; the orchestrator resolves tickets.
5. Before reporting, merge the tip of `show-companies-with-active-vacancies` into your branch and re-run check.sh.

Report back briefly: your branch name, the commit list, check.sh result, and anything surprising or deviating from the spec.
```

</details>

**Claude** · 22:55

I created the integration branch `show-companies-with-active-vacancies` from `main` and checked it out here.

Ticket 01 (mark a Vacancy active) is being built test-first by an implementer agent in its own worktree, running in the background. The tickets form a straight chain, so 02 and 03 have to wait for it. Once 01 is done, I'll merge it into the integration branch and start ticket 02.

There is also an older worktree, `company-id-delete-bug`, left over from another session. I'm not touching it.

<details><summary><b>Subagent report:</b> Implement ticket 01 active Vacancy</summary>

Ticket 01 (mark a Vacancy active) is done, and `scripts/check.sh` passes: 96 domain tests and 98 API tests, no pending model changes. The ticket's Status and checkboxes are untouched.

**Branch:** `implement/01-mark-a-vacancy-active`, in worktree `~/Developer/vacature_overview/.claude/worktrees/agent-a614b62308b4e393c`. Use this one: the worktree's default branch `worktree-agent-a614b62308b4e393c` still points at the base and has none of the work.

**Commits** (on top of `90471b4`; check.sh passed before each one):
- `d7be6ce` Store whether a Vacancy is active (domain, DTOs, handlers, migration `20261207215646_MarkVacanciesActive` with the backfill)
- `95d44e1` Require the active state of a Vacancy
- `3a4f9f6` Allow only a linked Vacancy to be active
- `4058fa9` Prove a non-boolean isActive is reported under isActive
- `c4f0ffa` Document isActive on the Vacancy request
- `7568c0d` Send isActive in the malformed Vacancy body tests

**Merge:** the integration branch `show-companies-with-active-vacancies` is still at `90471b4`, so merging it changed nothing. I checked again right before reporting and re-ran check.sh after the merge.

**What was built:**
- **Domain:** `Vacancy.Create` and `Vacancy.Update` now take `bool? isActive`.
  - A missing value fails under `isActive`.
  - Active without a CompanyId fails under `isActive` with "An active Vacancy must be linked to a Company."
  - Both errors come in the same exception as any other field errors.
  - The Vacancy never deactivates itself, and an invalid update changes nothing.
- **Validation helper:** `ValidationErrors` gained `Required<T>` and a public `Add`.
- **Migration:** generated with the documented `dotnet ef` command. Its `Up` adds the non-null column (default false) and then runs `UPDATE Vacancies SET IsActive = 1 WHERE CompanyId IS NOT NULL`.
- **New tests:**
  - HTTP tests in `tests/VacancyOverview.Api.Tests/Vacancies/MarkVacancyActiveTests.cs`
  - domain tests in `tests/VacancyOverview.Domain.Tests/Vacancies/ActiveVacancyTests.cs`
  - non-boolean cases (a string and a number) in `MalformedRequestBodyTests`

**Deviations and surprises:**
- **Two Story 1 assertions changed:** the empty-body tests for POST and PUT `{}` now expect `["description","isActive","title"]` rather than just description and title. The new required field forces this. Every other Story 1 test only gained `isActive = false` in its request bodies.
- **Non-boolean tests were not written test-first:** they passed on the first run, because the existing handling for unreadable request bodies already covers a wrong JSON type. They only cover POST, like the existing tests in that file; PUT goes through the same binding.
- **Backfill checked by hand, not by a test:** as the spec says. I applied the migrations up to the previous one on a scratch SQLite file, inserted a linked and an unlinked Vacancy, then applied the new migration: linked became 1, unlinked 0.
- **Commit `d7be6ce` on its own treats a missing `isActive` as false.** The next commit makes it required. This only matters if someone cherry-picks that first commit alone.

</details>

<details><summary>Tool · Fast-forward the integration branch to ticket 01's branch</summary>

**Command**

```bash
cd ~/Developer/vacature_overview && git merge --ff-only implement/01-mark-a-vacancy-active 2>&1 | tail -2 && git log --oneline -7
```

**Output**

```
 create mode 100644 src_ai_agentic/tests/VacancyOverview.Api.Tests/Vacancies/MarkVacancyActiveTests.cs
 create mode 100644 src_ai_agentic/tests/VacancyOverview.Domain.Tests/Vacancies/ActiveVacancyTests.cs
7568c0d Send isActive in the malformed Vacancy body tests
c4f0ffa Document isActive on the Vacancy request
4058fa9 Prove a non-boolean isActive is reported under isActive
3a4f9f6 Allow only a linked Vacancy to be active
95d44e1 Require the active state of a Vacancy
d7be6ce Store whether a Vacancy is active
90471b4 Add tickets for showing Companies with Active Vacancies (User Story 2)
Shell cwd was reset to ~/Developer/vacature_overview/src_ai_agentic
```

</details>

<details><summary>Tool · Subagent: Implement ticket 02 Visitor page</summary>

**Prompt**

```
You are an implementer. Repo: git root is `vacature_overview/`; all work stays inside its `src_ai_agentic/` folder (treat that as the solution root; read `src_ai_agentic/CLAUDE.md` first, then `docs/agents/development.md` and `CODING_STANDARDS.md` there).

Ticket: `src_ai_agentic/.scratch/show-companies-with-active-vacancies/issues/02-visitor-sees-companies-with-active-vacancies.md`
Spec: `src_ai_agentic/.scratch/show-companies-with-active-vacancies/spec.md`
Vocabulary: `src_ai_agentic/GLOSSARY.md`; ADRs in `src_ai_agentic/docs/adr/` (ADR 0004 governs where the page lives).
Prior work: ticket 01 is merged on the integration branch (commits `d7be6ce`..`7568c0d`): Vacancies now carry a required `isActive`.

Steps:
1. Confirm your worktree is based on the integration branch `show-companies-with-active-vacancies` (tip currently `7568c0d`). If not, `git reset --hard show-companies-with-active-vacancies`.
2. Call the Skill tool with `tdd` and build the ticket test-first. Implement only ticket 02. Ordering, HTML-encoding assertions and description line breaks belong to ticket 03; don't build them beyond what Razor gives by default.
3. Make small, focused commits on a branch named `implement/02-visitor-page` (end each message with `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`). Run `src_ai_agentic/scripts/check.sh` before each commit; it must pass.
4. Do not edit the ticket's Status or checkboxes; the orchestrator resolves tickets.
5. Before reporting, merge the tip of `show-companies-with-active-vacancies` into your branch and re-run check.sh.

Report back briefly: your branch name, the commit list, check.sh result, and anything surprising or deviating from the spec.
```

</details>

**Claude** · 23:02

Ticket 01 is built and merged into the integration branch. The integration branch hadn't moved, so the merge was a plain fast-forward to the six ticket commits. The implementer agent reported that `scripts/check.sh` passed after each commit, with 96 domain tests and 98 API tests; I haven't run it myself on the merged branch. Two things in it are worth knowing:

- **Two Story 1 tests now expect an extra error.** The tests that send an empty `{}` body to POST and PUT also get an `isActive` error, because the field is now required. All other Story 1 tests only had `isActive` added to their request bodies.
- **The backfill was checked by hand, as the spec says.** The implementer applied the migration to a scratch database holding one linked and one unlinked Vacancy. The linked one became active and the unlinked one stayed inactive.

Ticket 02, the Visitor page at `/`, is now being built test-first by a second implementer in its own worktree.

> **Subagent stopped** · 23:06 · Agent "Implement ticket 02 Visitor page" failed: Agent terminated early due to an API error: You've hit your 5-hour limit · resets 2am (Europe/Amsterdam) · out of usage credits (error type rate_limit, HTTP 429, request id req_011Cho8DwSM77c1cKp5ieYoN, model sent to the API: claude-opus-5-5)

**Claude** · 23:06

You've hit your 5-hour limit · resets 2am (Europe/Amsterdam) · out of usage credits

**You** · 09:09

> Try again

<details><summary>Tool · Message to subagent: Implement ticket 02 Visitor page</summary>

**Message**

```
Your run was cut off by a usage limit; please continue ticket 02 from where you stopped (next: tests that the page works outside Development and reflects REST changes on the next load). First check `git status` and `git log` in your worktree so you pick up your saved state, then finish the remaining steps from your original instructions (check.sh before each commit, branch `implement/02-visitor-page`, merge the integration branch tip before reporting) and report back as asked.
```

**Output**

```
{"success":true,"message":"Resuming agent adfc243","resumedAgentId":"adfc24327ef79a5b6","pin":{"id":"adfc24327ef79a5b6","name":"adfc24327ef79a5b6","ref":"18cba0"}}
```

</details>

**Claude** · 09:09

The ticket 02 implementer had hit the usage limit. It's running again and will pick up its saved work from where it stopped: tests that the page works outside Development and shows REST changes on the next load. When it reports back, I'll merge it into the integration branch and start ticket 03.

<details><summary><b>Subagent report:</b> Implement ticket 02 Visitor page</summary>

Ticket 02 is built test-first on branch `implement/02-visitor-page`, based on `show-companies-with-active-vacancies` at `7568c0d`. I picked up where the usage limit stopped me; nothing was lost. The final check.sh passes: build, 96 domain tests, 106 API tests, no pending model changes, banned-attribute check clean.

The integration tip was still `7568c0d` when I merged it at the end, so the merge was a no-op.

Commits:
- `44a9273` Show Companies with their Vacancies on a Visitor page at / (Razor Pages in the Api host per ADR 0004, a query handler behind a read interface implemented in Infrastructure, AngleSharp added to the API tests)
- `dd8dd7b` Show only Active Vacancies under each Company on the Visitor page
- `c6a9d18` Leave Companies without an Active Vacancy off the Visitor page
- `83762d1` Show a message on the Visitor page when no Company has an Active Vacancy (also proves unlinked Vacancies never appear)
- `420b76e` Prove the Visitor page works outside Development and reflects API changes

How it is built:
- **Application:** in `src/VacancyOverview.Application/ActiveVacancies/`: the read model `CompanyWithActiveVacancies` (with nested `CompanyAddress` and `ActiveVacancy`), the read interface `ICompaniesWithActiveVacanciesReader`, and `ListCompaniesWithActiveVacanciesHandler`.
- **Infrastructure:** `Persistence/CompaniesWithActiveVacanciesReader.cs` is one EF query. The Company filter and the Vacancy filter both run in the database. The backoffice repositories are untouched.
- **Page:** `src/VacancyOverview.Api/Pages/Index.cshtml` (`@page "/"`) with `Index.cshtml.cs` and `_ViewImports.cshtml`. `AddRazorPages` and `MapRazorPages` are in `Program.cs`, outside the Development-only block.
- **Markup hooks:** `.company`, `.company-name`, `.company-address` with `.street`, `.house-number`, `.postal-code` and `.city`; `.vacancy`, `.vacancy-title`, `.vacancy-description`; and `.no-vacancies` for the empty state.
- **Tests:** `tests/VacancyOverview.Api.Tests/VisitorPage/VisitorPageTests.cs` has 8 HTTP tests. They set up data only through the REST API and parse the HTML with AngleSharp 1.11.1.

Left for ticket 03, as instructed: no ordering in the query (results come back in whatever order the database gives), no HTML-encoding tests (Razor encodes by default), and description line breaks are not kept.

Deviations and surprises:
- The read-model records live in Application with their own nested address record, rather than reusing `AddressResponse` or the domain `Address`.
- The page has no shared layout: it is one self-contained file with an inline `<style>` block.
- The unlinked-Vacancy test passed on its first run, so it guards behaviour rather than driving it. The rules already force an unlinked Vacancy to be inactive, and the query only looks at linked Vacancies. The same holds for the test that the empty-state message is hidden when a Company is listed.
- Small tooling note: one compound Bash command was refused by the worktree-isolation check, so I created the files with Write instead.

</details>

<details><summary>Tool · Review ticket 02 changes before merging</summary>

**Command**

```bash
cd ~/Developer/vacature_overview && git diff --stat show-companies-with-active-vacancies implement/02-visitor-page && git diff show-companies-with-active-vacancies implement/02-visitor-page -- src_ai_agentic/src | head -250
```

**Output**

```
 .../src/VacancyOverview.Api/Pages/Index.cshtml     |  42 +++++
 .../src/VacancyOverview.Api/Pages/Index.cshtml.cs  |  15 ++
 .../VacancyOverview.Api/Pages/_ViewImports.cshtml  |   1 +
 src_ai_agentic/src/VacancyOverview.Api/Program.cs  |   3 +
 .../ActiveVacancies/CompanyWithActiveVacancies.cs  |  12 ++
 .../ICompaniesWithActiveVacanciesReader.cs         |  12 ++
 .../ListCompaniesWithActiveVacanciesHandler.cs     |   8 +
 .../DependencyInjection.cs                         |   3 +
 .../DependencyInjection.cs                         |   3 +
 .../CompaniesWithActiveVacanciesReader.cs          |  26 +++
 .../VacancyOverview.Api.Tests.csproj               |   1 +
 .../VisitorPage/VisitorPageTests.cs                | 174 +++++++++++++++++++++
 12 files changed, 300 insertions(+)
diff --git a/src_ai_agentic/src/VacancyOverview.Api/Pages/Index.cshtml b/src_ai_agentic/src/VacancyOverview.Api/Pages/Index.cshtml
new file mode 100644
index 0000000..45fb322
--- /dev/null
+++ b/src_ai_agentic/src/VacancyOverview.Api/Pages/Index.cshtml
@@ -0,0 +1,42 @@
+@page "/"
+@model IndexModel
+<!DOCTYPE html>
+<html lang="en">
+<head>
+    <meta charset="utf-8">
+    <meta name="viewport" content="width=device-width, initial-scale=1">
+    <title>Vacancies</title>
+    <style>
+        body { font-family: sans-serif; max-width: 48rem; margin: 2rem auto; padding: 0 1rem; line-height: 1.5; }
+        .company { border-top: 1px solid #ccc; margin-top: 1rem; padding-top: 1rem; }
+        .company-address { font-style: normal; }
+        .vacancy { margin-left: 1rem; }
+    </style>
+</head>
+<body>
+    <h1>Vacancies</h1>
+    @if (Model.Companies.Count == 0)
+    {
+        <p class="no-vacancies">There are no vacancies at the moment.</p>
+    }
+    @foreach (var company in Model.Companies)
+    {
+        <section class="company">
+            <h2 class="company-name">@company.Name</h2>
+            <address class="company-address">
+                <span class="street">@company.Address.Street</span>
+                <span class="house-number">@company.Address.HouseNumber</span><br>
+                <span class="postal-code">@company.Address.PostalCode</span>
+                <span class="city">@company.Address.City</span>
+            </address>
+            @foreach (var vacancy in company.Vacancies)
+            {
+                <article class="vacancy">
+                    <h3 class="vacancy-title">@vacancy.Title</h3>
+                    <p class="vacancy-description">@vacancy.Description</p>
+                </article>
+            }
+        </section>
+    }
+</body>
+</html>
diff --git a/src_ai_agentic/src/VacancyOverview.Api/Pages/Index.cshtml.cs b/src_ai_agentic/src/VacancyOverview.Api/Pages/Index.cshtml.cs
new file mode 100644
index 0000000..4c7c81c
--- /dev/null
+++ b/src_ai_agentic/src/VacancyOverview.Api/Pages/Index.cshtml.cs
@@ -0,0 +1,15 @@
+using Microsoft.AspNetCore.Mvc.RazorPages;
+using VacancyOverview.Application.ActiveVacancies;
+
+namespace Vac
… (7939 more characters)
```

</details>

<details><summary>Tool · Check csproj change and fast-forward integration to ticket 02</summary>

**Command**

```bash
cd ~/Developer/vacature_overview && git diff show-companies-with-active-vacancies implement/02-visitor-page -- '*.csproj' | grep '^[+-] ' ; git merge --ff-only implement/02-visitor-page | tail -1 && git log --oneline -1
```

**Output**

```
+    <PackageReference Include="AngleSharp" Version="1.11.1" />
 create mode 100644 src_ai_agentic/tests/VacancyOverview.Api.Tests/VisitorPage/VisitorPageTests.cs
420b76e Prove the Visitor page works outside Development and reflects API changes
Shell cwd was reset to ~/Developer/vacature_overview/src_ai_agentic
```

</details>

<details><summary>Tool · Subagent: Implement ticket 03 ordering and text</summary>

**Prompt**

```
You are an implementer. Repo: git root is `vacature_overview/`; all work stays inside its `src_ai_agentic/` folder (treat that as the solution root; read `src_ai_agentic/CLAUDE.md` first, then `docs/agents/development.md` and `CODING_STANDARDS.md` there).

Ticket: `src_ai_agentic/.scratch/show-companies-with-active-vacancies/issues/03-visitor-list-is-ordered-and-renders-text-safely.md`
Spec: `src_ai_agentic/.scratch/show-companies-with-active-vacancies/spec.md`
Prior work on the integration branch: ticket 01 (`d7be6ce`..`7568c0d`, required `isActive`) and ticket 02 (`44a9273`..`420b76e`, the Visitor page: Razor Page at `/`, `CompaniesWithActiveVacanciesReader` query in Infrastructure, AngleSharp tests in `VisitorPageTests`). For the case-insensitive ordering, reuse whatever approach the Story 1 lists use (commit `f4f10d4`).

Steps:
1. Confirm your worktree is based on the integration branch `show-companies-with-active-vacancies` (tip currently `420b76e`). If not, `git reset --hard show-companies-with-active-vacancies`.
2. Call the Skill tool with `tdd` and build the ticket test-first. Implement only ticket 03.
3. Make small, focused commits on a branch named `implement/03-visitor-ordering-and-text` (end each message with `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`). Run `src_ai_agentic/scripts/check.sh` before each commit; it must pass.
4. Do not edit the ticket's Status or checkboxes; the orchestrator resolves tickets.
5. Before reporting, merge the tip of `show-companies-with-active-vacancies` into your branch and re-run check.sh.

Report back briefly: your branch name, the commit list, check.sh result, and anything surprising or deviating from the spec.
```

</details>

**Claude** · 09:10

Ticket 02 is merged into the integration branch. I read its diff first, since the run had been cut off partway. It holds only what the ticket asks for:
- a Razor Page at `/`
- one EF query behind a read interface, with both filters running in the database
- AngleSharp added to the test project only
- 8 HTTP tests for the page

The implementer agent reported 106 passing API tests from `scripts/check.sh`; I didn't re-run it on the merged branch.

Ticket 03 is now being built by a third implementer. It covers case-insensitive ordering, HTML encoding and keeping line breaks in descriptions. When it reports back, I'll merge it and run the code review on the whole branch.

<details><summary><b>Subagent report:</b> Implement ticket 03 ordering and text</summary>

Ticket 03 is done on branch `implement/03-visitor-ordering-and-text`, and check.sh passes.

My worktree was not based on the integration branch, so I reset it to `show-companies-with-active-vacancies` (`420b76e`) before starting. Merging the tip back in at the end changed nothing ("Already up to date"), so there is no merge commit. After that merge, check.sh passed again: 96 domain tests, 110 API tests, no pending migration.

**Commits** (each one passed check.sh before it was made):
- `9338cf6` Order Companies on the Visitor page by name, ignoring case
- `243554a` Order Active Vacancies on the Visitor page by title, ignoring case
- `99dafb4` Prove the Visitor page shows markup in content as text
- `26f0a39` Keep line breaks in Vacancy descriptions on the Visitor page

**Files changed** (only these three, all inside `src_ai_agentic/`):
- `src/VacancyOverview.Infrastructure/Persistence/CompaniesWithActiveVacanciesReader.cs`: Companies and Vacancies are ordered with `EF.Functions.Collate(..., "NOCASE")` in the query, the same way the Story 1 lists do it (`f4f10d4`).
- `src/VacancyOverview.Api/Pages/Index.cshtml`: the description is split on `\r\n`, `\r` or `\n`. Each line is HTML-encoded by Razor, with a `<br>` between lines. The read model is unchanged.
- `tests/VacancyOverview.Api.Tests/VisitorPage/VisitorPageTests.cs`: four new AngleSharp tests for Company ordering, Vacancy ordering, markup shown as text in every field, and line breaks.

**Things worth knowing:**
- **The encoding test was never red.** It passed on its first run because Razor already encodes output, so it locks in existing behaviour rather than driving a change. I confirmed it can fail by temporarily rendering the description with `Html.Raw`, then reverted that.
- **The ordering runs in the database.** EF can't run `Collate` in memory and would throw instead, so the passing ordering tests show the sort happens in SQL.
- **NOCASE only ignores case for plain ASCII letters.** Names like "Éclair" and "éclair" won't sort together. This comes from the Story 1 approach the ticket said to reuse.
- **A lone `\r` line break is not tested.** The line-break test covers `\n` and `\r\n` only.
- **The address markup in the test uses short tags.** House number and postal code allow at most 10 characters, so they use values like `<u>40</u>` and `<q>301</q>`.

I left the ticket's Status and checkboxes unchanged.

</details>

<details><summary>Tool · Review ticket 03 source diff and fast-forward integration</summary>

**Command**

```bash
cd ~/Developer/vacature_overview && git diff show-companies-with-active-vacancies implement/03-visitor-ordering-and-text -- src_ai_agentic/src && git merge --ff-only implement/03-visitor-ordering-and-text | tail -1 && git log --oneline -1
```

**Output**

```
diff --git a/src_ai_agentic/src/VacancyOverview.Api/Pages/Index.cshtml b/src_ai_agentic/src/VacancyOverview.Api/Pages/Index.cshtml
index 45fb322..c2dae20 100644
--- a/src_ai_agentic/src/VacancyOverview.Api/Pages/Index.cshtml
+++ b/src_ai_agentic/src/VacancyOverview.Api/Pages/Index.cshtml
@@ -33,7 +33,16 @@
             {
                 <article class="vacancy">
                     <h3 class="vacancy-title">@vacancy.Title</h3>
-                    <p class="vacancy-description">@vacancy.Description</p>
+                    @* Each line is HTML-encoded; only the line breaks become markup. *@
+                    @{ var lines = vacancy.Description.Split(["\r\n", "\r", "\n"], StringSplitOptions.None); }
+                    <p class="vacancy-description">@for (var i = 0; i < lines.Length; i++)
+                    {
+                        if (i > 0)
+                        {
+                            <br>
+                        }
+                        @lines[i]
+                    }</p>
                 </article>
             }
         </section>
diff --git a/src_ai_agentic/src/VacancyOverview.Infrastructure/Persistence/CompaniesWithActiveVacanciesReader.cs b/src_ai_agentic/src/VacancyOverview.Infrastructure/Persistence/CompaniesWithActiveVacanciesReader.cs
index beae056..01618b8 100644
--- a/src_ai_agentic/src/VacancyOverview.Infrastructure/Persistence/CompaniesWithActiveVacanciesReader.cs
+++ b/src_ai_agentic/src/VacancyOverview.Infrastructure/Persistence/CompaniesWithActiveVacanciesReader.cs
@@ -6,11 +6,13 @@ namespace VacancyOverview.Infrastructure.Persistence;
 internal sealed class CompaniesWithActiveVacanciesReader(VacancyOverviewDbContext dbContext)
     : ICompaniesWithActiveVacanciesReader
 {
+    // NOCASE sorts names and titles ignoring case, as in the Story 1 lists ("acme" before "Zeta"); SQLite folds ASCII letters only.
     public async Task<IReadOnlyList<CompanyWithActiveVacancies>> ListAsync(CancellationToken cancellationToken) =>
         await dbContext.Companies
             .AsNoTracking()
             .Where(company => dbContext.Vacancies
                 .Any(vacancy => vacancy.CompanyId == company.Id && vacancy.IsActive))
+            .OrderBy(company => EF.Functions.Collate(company.Name, "NOCASE"))
             .Select(company => new CompanyWithActiveVacancies(
                 company.Name,
                 new CompanyWithActiveVacancies.CompanyAddress(
@@ -20,6 +22,7 @@ internal sealed class CompaniesWithActiveVacanciesReader(VacancyOverviewDbContex
                     company.Address.City),
                 dbContext.Vacancies
                     .Where(vacancy => vacancy.CompanyId == company.Id && vacancy.IsActive)
+                    .OrderBy(vacancy => EF.Functions.Collate(vacancy.Title, "NOCASE"))
                     .Select(vacancy => new CompanyWithActiveVacancies.ActiveVacancy(vacancy.Title, vacancy.Description))
                     .ToList()))
             .ToListAsync(cancellationToken);
 3 f
… (182 more characters)
```

</details>

### /code-review

<details><summary>Tool · Skill: code-review</summary>

**Arguments**

```
Review branch show-companies-with-active-vacancies since main (90471b4). Spec: src_ai_agentic/.scratch/show-companies-with-active-vacancies/spec.md with tickets in its issues/ folder.
```

</details>

<details><summary>Tool · Pin fixed point, list commits and standards docs</summary>

**Command**

```bash
cd ~/Developer/vacature_overview && git rev-parse 90471b4 && git log 90471b4..HEAD --oneline && git diff 90471b4...HEAD --stat | tail -1 && ls src_ai_agentic/*.md src_ai_agentic/docs/agents/
```

**Output**

```
90471b481cb5e48e5e83395a8e0f86a5169aae56
26f0a39 Keep line breaks in Vacancy descriptions on the Visitor page
99dafb4 Prove the Visitor page shows markup in content as text
243554a Order Active Vacancies on the Visitor page by title, ignoring case
9338cf6 Order Companies on the Visitor page by name, ignoring case
420b76e Prove the Visitor page works outside Development and reflects API changes
83762d1 Show a message on the Visitor page when no Company has an Active Vacancy
c6a9d18 Leave Companies without an Active Vacancy off the Visitor page
dd8dd7b Show only Active Vacancies under each Company on the Visitor page
44a9273 Show Companies with their Vacancies on a Visitor page at /
7568c0d Send isActive in the malformed Vacancy body tests
c4f0ffa Document isActive on the Vacancy request
4058fa9 Prove a non-boolean isActive is reported under isActive
3a4f9f6 Allow only a linked Vacancy to be active
95d44e1 Require the active state of a Vacancy
d7be6ce Store whether a Vacancy is active
 29 files changed, 1006 insertions(+), 50 deletions(-)
src_ai_agentic/CLAUDE.md
src_ai_agentic/CODING_STANDARDS.md
src_ai_agentic/GLOSSARY.md

src_ai_agentic/docs/agents/:
development.md
domain.md
issue-tracker.md
triage-labels.md
Shell cwd was reset to ~/Developer/vacature_overview/src_ai_agentic
```

</details>

<details><summary>Tool · Subagent: Standards review of Story 2</summary>

**Prompt**

```
You are the Standards reviewer. Read-only: do not edit, commit or check out anything.

Repo git root: ~/Developer/vacature_overview (work is inside `src_ai_agentic/`). The branch under review is checked out there.
Diff: `git diff 90471b4...HEAD` (run from the git root). Commits: `git log 90471b4..HEAD --oneline` (15 commits, d7be6ce..26f0a39).

Standards sources (all under src_ai_agentic/): `CODING_STANDARDS.md`, `CLAUDE.md`, `docs/agents/development.md`, `docs/agents/domain.md`, `GLOSSARY.md` (vocabulary), ADRs in `docs/adr/` (0001–0004).

Smell baseline (Fowler, Refactoring ch.3). A documented repo standard always overrides it; each smell is a judgement call, never a hard violation:
- Mysterious Name: name doesn't reveal what it does/holds → rename.
- Duplicated Code: same logic shape in more than one hunk/file → extract.
- Feature Envy: method reaches into another object's data more than its own → move it.
- Data Clumps: same few fields/params travel together → bundle into a type.
- Primitive Obsession: primitive standing in for a domain concept → own type.
- Repeated Switches: same switch/if-cascade recurs → polymorphism or shared map.
- Shotgun Surgery: one logical change forces scattered edits → gather.
- Divergent Change: one module edited for unrelated reasons → split.
- Speculative Generality: abstraction/params/hooks the spec doesn't need → delete.
- Message Chains: long a.b().c().d() navigation → hide behind one method.
- Middle Man: class/function that mostly delegates → cut it.
- Refused Bequest: implementer ignores most of what it inherits → composition.

Brief: Report, per file/hunk where relevant, (a) every place the diff violates a documented standard: cite the standard (file + the rule); and (b) any baseline smell you spot: name it and quote the hunk. Distinguish hard violations from judgement calls: documented-standard breaches can be hard, but baseline smells are always judgement calls, and a documented repo standard overrides the baseline. Skip anything tooling enforces (scripts/check.sh: build with warnings as errors, tests, pending migrations, banned attributes). Under 400 words.
```

</details>

<details><summary>Tool · Subagent: Spec review of Story 2</summary>

**Prompt**

```
You are the Spec reviewer. Read-only: do not edit, commit or check out anything.

Repo git root: ~/Developer/vacature_overview (work is inside `src_ai_agentic/`). The branch under review is checked out there.
Diff: `git diff 90471b4...HEAD` (run from the git root). Commits: `git log 90471b4..HEAD --oneline` (15 commits, d7be6ce..26f0a39).

Spec: `src_ai_agentic/.scratch/show-companies-with-active-vacancies/spec.md`, with its three tickets (acceptance criteria) in `src_ai_agentic/.scratch/show-companies-with-active-vacancies/issues/`. Vocabulary: `src_ai_agentic/GLOSSARY.md`; ADR 0004 in `src_ai_agentic/docs/adr/`.

Brief: Report: (a) requirements the spec asked for that are missing or partial; (b) behaviour in the diff that wasn't asked for (scope creep); (c) requirements that look implemented but where the implementation looks wrong. Quote the spec line for each finding. Under 400 words.
```

</details>

**Claude** · 09:14

I merged ticket 03 into the integration branch, which now holds all three Story 2 tickets.

I read the source changes before merging:
- **Ordering:** Companies are sorted by name and Vacancies by title, ignoring case. The sorting happens in the database query, the same way the Story 1 lists do it.
- **Line breaks:** each line of a description is HTML-encoded on its own, and only the breaks between lines become `<br>`.

According to the implementer, `scripts/check.sh` passes with 96 domain tests and 110 API tests. Three caveats from its report:
- **Ignoring case only works for plain ASCII letters.** "Éclair" and "éclair" won't sort together. This comes from reusing the Story 1 approach.
- **A description with lone `\r` line breaks isn't tested.** The test covers `\n` and `\r\n` only.
- **The encoding test passed the first time.** Razor already encodes output, so the test guards existing behaviour rather than driving a change.

The code review is now running on everything since `main`, as two reviewer agents in parallel. One checks the coding standards and the other checks the spec and tickets. Once both report back, I'll put the results side by side and hand the fixes to a single implementer.

<details><summary><b>Subagent report:</b> Standards review of Story 2</summary>

**Standards review: 90471b4..HEAD (15 commits)**

**(a) Breaches of documented standards: none hard.** I checked each rule and found the diff compliant:
- *CODING_STANDARDS "Lists people read sort case-insensitively"*: the reader uses `Collate(..., "NOCASE")` for Company name and Vacancy title. The ordering tests in `tests/VacancyOverview.Api.Tests/VisitorPage/VisitorPageTests.cs` use mixed case ("acme"/"Mango"/"Zeta", "analyst"/"Developer"/"Tester").
- *"Errors speak the API's language"*: errors are keyed `isActive`, and the message "An active Vacancy must be linked to a Company." names no internal type.
- *"Every request field's rules have an HTTP test"*: `MarkVacancyActiveTests.cs` proves through HTTP that `isActive` is required (create and update), that active means linked, and that a non-boolean `isActive` is reported under `isActive`.
- *development.md*: `ApiFactory` is created in a field and disposed in `Dispose()`. The handler is wired in `AddApplication` and the reader in `AddInfrastructure`. The migration lands in the same change as the model change.
- *ADR 0003*: the rule lives in `Vacancy.Validate` and the DTO has no annotations. *ADR 0004*: the page is a Razor Page at `/` in the Api host, backed by its own Application handler.
- *GLOSSARY*: the canonical terms (Active Vacancy, Visitor, Company) are used and no Dutch identifiers appear.

**(b) Baseline smells (all judgement calls):**
1. **Duplicated Code** in `Infrastructure/Persistence/CompaniesWithActiveVacanciesReader.cs`: the "Active Vacancy of this Company" predicate is written twice, `vacancy.CompanyId == company.Id && vacancy.IsActive` (once in `.Where(...Any(...))`, once in the nested select). One reusable expression would keep the filter and the projection in step.
2. **Duplicated Code / Primitive Obsession**: the literal `"NOCASE"` and the `EF.Functions.Collate(...)` pattern now appear in `CompanyRepository`, `VacancyRepository` and the reader twice, each with its own copy of the "SQLite folds ASCII only" comment. A shared helper would give the case-insensitive ordering standard one home.
3. **Data Clumps**: `CompanyWithActiveVacancies.CompanyAddress(string Street, string HouseNumber, string PostalCode, string City)` repeats the same four fields as the existing `AddressResponse` in `Application/Companies/CompanyDtos.cs`. A separate read model for Visitors may be intended, but it is a third copy of the clump.
4. **Middle Man**: `ListCompaniesWithActiveVacanciesHandler` only forwards to `reader.ListAsync`. **Overridden by ADR 0002 and ADR 0004**, which explicitly accept pass-through handlers. Noted only for completeness; not actionable.
5. **Logic in the view (minor)**: `Index.cshtml` splits `vacancy.Description` on `["\r\n", "\r", "\n"]` and loops inline. It is commented and correctly HTML-encoded, but a small helper (a model method or partial) would be easier to test and read.
6. **Primitive Obsession (minor, defensible)**: `ValidationErrors.Add` went from private to public so `Vacancy` can add its own cross-field rule. That is fine for now, but if more such rules appear, a named rule method on `ValidationErrors` would keep the error-keying in one place.

None of these is blocking.

</details>

**Claude** · 09:14

The standards review is back: it found no breaches of the documented standards and six judgement-call smells, none of them blocking. I'm waiting for the spec review before I put the two side by side and decide which fixes to hand to the implementer.

<details><summary><b>Subagent report:</b> Spec review of Story 2</summary>

I found no blocking spec gaps. Every acceptance criterion in tickets 01, 02 and 03 maps to code and a named test. I checked the full source diff and the test names; I did not run `scripts/check.sh`.

**(a) Missing or partial**

- **Spec, Testing Decisions:** "Missing, non-boolean and active-without-Company errors under `isActive`, reported together with other field errors."
  - A missing `isActive` and an active Vacancy without a Company are both tested together with other field errors, on create and on update.
  - A non-boolean `isActive` is only tested on its own (the `"true"` and `1` cases in `tests/VacancyOverview.Api.Tests/MalformedRequestBodyTests.cs`). It fails during JSON parsing, before the domain rules run, so it is never reported together with other field errors. Story 1 handles a bad `companyId` the same way, so this is a minor gap, not a regression.
- **Ticket housekeeping:** the three ticket files still say `Status: ready-for-agent` and all their acceptance-criteria boxes are unticked (nothing under `.scratch/` changed). The spec does not ask for this, but the tracker workflow does.

**(b) Scope creep**

None that matters.
- `ValidationErrors.Add` became public and a new `Required<T>` helper was added. Both are internal refactors that serve the `isActive` rule.
- The page has a small inline `<style>` and a viewport meta tag. This fits "Styling is minimal, with no CSS framework or JavaScript."
- There is one extra page test, `The_message_for_no_vacancies_is_not_shown_when_a_company_is_listed`, which is harmless.
- Two Story 1 assertions changed from `["description","title"]` to `["description","isActive","title"]`. These are the "empty body is rejected for every field" tests, so the change is the correct result of `isActive` becoming required, not a weakened assertion.

**(c) Looks implemented but may be wrong**

Nothing clearly wrong. Points worth a second look:
- **Spec:** "Companies are ordered by name and Vacancies by title, both case-insensitive, matching the Story 1 lists." The reader orders with SQLite `NOCASE`, which (as its code comment says) folds ASCII letters only, so names starting with accented capitals (for example "Été") sort out of case order. That is consistent with Story 1 if Story 1 also uses `NOCASE`, as the comment claims; worth confirming.
- **Spec:** "In existing rows, a Vacancy with a CompanyId becomes active and one without becomes inactive." The migration `20261207215646_MarkVacanciesActive.cs` adds the column with default false, then sets linked Vacancies to active. That is correct.
- **Spec:** "Unlinking an Active Vacancy without also sending it as inactive is an error, not an implicit change." `Vacancy.Update` validates before changing anything and never resets `IsActive` on its own, which is correct. A test confirms that a rejected update leaves the Vacancy unchanged.
- **Spec:** "available in every environment." `MapRazorPages()` sits outside the Development-only block, and `The_page_is_available_outside_development` runs the app as Production.
- **Spec:** "Filtering and ordering happen in the database query." The filtering and ordering in `CompaniesWithActiveVacanciesReader` are all part of one EF query.
- **Encoding and line breaks:** each line of a description goes through Razor's normal HTML encoding, and only `<br>` is added between lines. That is correct.

</details>

<details><summary>Tool · Subagent: Fix Story 2 code-review findings</summary>

**Prompt**

```
You are an implementer fixing code-review findings. Repo: git root is `vacature_overview/`; all work stays inside `src_ai_agentic/` (read `src_ai_agentic/CLAUDE.md`, `docs/agents/development.md` and `CODING_STANDARDS.md` there first). Spec: `src_ai_agentic/.scratch/show-companies-with-active-vacancies/spec.md`.

1. Confirm your worktree is based on the integration branch `show-companies-with-active-vacancies` (tip `26f0a39`); if not, `git reset --hard show-companies-with-active-vacancies`. Work on a branch named `implement/story-2-review-fixes`.
2. Fix these findings, behaviour-preserving, with the existing HTTP tests staying green (call the Skill tool with `tdd` for item e):
   a. `CompaniesWithActiveVacanciesReader`: the predicate "Active Vacancy of this Company" (`vacancy.CompanyId == company.Id && vacancy.IsActive`) is written twice. Give it one home so filter and projection can't drift (keep it translatable to SQL).
   b. Case-insensitive ordering (`EF.Functions.Collate(..., "NOCASE")` plus the "ASCII only" comment) is now copied in `CompanyRepository`, `VacancyRepository` and the reader. Give it one shared home in Infrastructure, used by all three.
   c. `CompanyWithActiveVacancies.CompanyAddress` duplicates the four fields of the existing `AddressResponse` in the Application Companies DTOs. Reuse `AddressResponse` in the Visitor read model instead of a third copy.
   d. `Index.cshtml` splits the description into lines inline. Move that splitting out of the view (e.g. onto the page model or a small helper) so the view just loops over lines; encoding must remain Razor's default.
   e. Add an HTTP test that a description with lone `\r` line breaks renders as separate lines on the Visitor page.
   Leave alone: the pass-through handler (accepted by ADR 0002/0004), `ValidationErrors.Add` being public, and NOCASE's ASCII-only folding (matches Story 1).
3. Small focused commits (end each message with `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`); run `src_ai_agentic/scripts/check.sh` before each commit; it must pass. Don't touch ticket files.
4. Before reporting, merge the tip of `show-companies-with-active-vacancies` into your branch and re-run check.sh.

Report back briefly: branch, commits, check.sh result, anything you couldn't fix and why.
```

</details>

**Claude** · 09:15

Both reviews are back, and neither found anything blocking. Below are the findings from each axis.

## Standards

**No hard breaches of the documented rules.** This covers:
- case-insensitive lists
- error keys in the API's language
- an HTTP test for every field rule
- the `ApiFactory` pattern and dependency-injection wiring
- the migration landing in the same change as the model
- ADRs 0003 and 0004
- glossary terms

**Judgement-call smells:**
1. **Duplicated Code:** the reader writes the rule "an Active Vacancy of this Company" twice, once to filter Companies and once to pick their Vacancies.
2. **Duplicated Code:** the case-insensitive sort and its comment are now copied in three places: the two Story 1 repositories and the new reader.
3. **Data Clumps:** the Visitor read model's Address record repeats the four fields of the existing `AddressResponse`.
4. **Middle Man:** the new handler only passes the call on to the reader. ADRs 0002 and 0004 accept this, so it needs no action.
5. **Logic in the view:** the page splits descriptions into lines inline.
6. **`ValidationErrors.Add` became public.** This is defensible for now.

## Spec

**All acceptance criteria are met**, and the review found no scope creep. The remaining points:
- **Not reported together:** a non-boolean `isActive` fails while the JSON is read, so it never appears alongside other field errors. A bad `companyId` in Story 1 behaves the same way, so this isn't a regression.
- **Tickets still open:** the ticket files still say `ready-for-agent`. I'll fix that when I resolve them.
- **Ordering ignores case for plain ASCII letters only.** It matches the Story 1 lists, as intended.
- **Second-look items all hold up:** the data migration, the no-implicit-deactivation rule, availability in every environment, filtering and sorting in the database, and encoding plus line breaks.

**Summary:** Standards has 6 smells, the worst being the duplicated rule in the reader. Spec has 1 small gap: the non-boolean error isn't reported together with the others.

## Fixes in progress

One implementer is working through these, test-first and without changing behaviour:
- items 1, 2, 3 and 5 above
- a new test for descriptions with lone `\r` line breaks

I'm leaving items 4 and 6 alone, along with the non-boolean timing and the ASCII-only sorting. Each of those is either accepted by an ADR or consistent with Story 1.

<details><summary><b>Subagent report:</b> Fix Story 2 code-review findings</summary>

All five findings (a–e) are fixed on branch `implement/story-2-review-fixes`, one commit each on top of `show-companies-with-active-vacancies` at `26f0a39`. Behaviour is unchanged and nothing is left unfixed. `check.sh` passed before every commit and again after the final merge (Domain 96/96, Api 111/111, no pending migration).

Commits, oldest first:
1. `1bba1aa` **(c)** Reuse AddressResponse for the Visitor read model's Address. The nested `CompanyAddress` record is gone and the view needed no change.
2. `0a787ee` **(a)** State "Active Vacancy of this Company" once in the Visitor reader.
   - The query now returns one row per Active Vacancy joined to its Company, so the filter (`vacancy.IsActive`, linked company) is written once and a Company without one never appears.
   - Rows are ordered by company name ignoring case, then `company.Id` as a tie-break, then title ignoring case.
   - They are then grouped in memory, which keeps that order. This means the grouping now happens in memory rather than in SQL; the filtering and sorting still run in SQL.
3. `eb842f0` **(b)** Give case-insensitive ordering one home in Infrastructure.
   - New file: `src_ai_agentic/src/VacancyOverview.Infrastructure/Persistence/CaseInsensitiveOrdering.cs`.
   - It provides `OrderByIgnoringCase` and `ThenByIgnoringCase`, which wrap the sort key in `EF.Functions.Collate(..., "NOCASE")`.
   - "NOCASE" is a `const` there (EF needs it known at query translation) and carries the one copy of the ASCII-only comment.
   - `CompanyRepository`, `VacancyRepository` and the reader all use it. This only worked because of the change in (a): ordering inside a nested subquery couldn't use a custom extension method.
4. `8800686` **(e)** Prove lone carriage returns become line breaks on the Visitor page. The new test is `Lone_carriage_returns_in_a_vacancy_description_are_kept_as_line_breaks`. It passed straight away because the behaviour already existed. To show it can fail, I removed `"\r"` from the split separators: it went red, and I restored the separators before committing.
5. `b035e8f` **(d)** Split Vacancy descriptions into lines on the page model, not in the view.
   - New `IndexModel.LinesOf(string)` with the exact same split as before.
   - The view just loops over the lines with `@line` and `<br>`, so Razor's default encoding still applies and there is no `Html.Raw`.

Merging the tip of `show-companies-with-active-vacancies` was a no-op ("Already up to date"). I left the pass-through handler, the public `ValidationErrors.Add` and NOCASE's ASCII-only folding alone as instructed, and touched no ticket files.

</details>

<details><summary>Tool · Review reader fix, fast-forward integration, run full checks</summary>

**Command**

```bash
cd ~/Developer/vacature_overview && git show implement/story-2-review-fixes:src_ai_agentic/src/VacancyOverview.Infrastructure/Persistence/CompaniesWithActiveVacanciesReader.cs && git merge --ff-only implement/story-2-review-fixes | tail -1 && cd src_ai_agentic && ./scripts/check.sh 2>&1 | tail -8
```

**Output**

```
using Microsoft.EntityFrameworkCore;
using VacancyOverview.Application.ActiveVacancies;
using VacancyOverview.Application.Companies;

namespace VacancyOverview.Infrastructure.Persistence;

internal sealed class CompaniesWithActiveVacanciesReader(VacancyOverviewDbContext dbContext)
    : ICompaniesWithActiveVacanciesReader
{
    // One row per Active Vacancy with its Company, so "Active Vacancy of this Company" is stated once and a
    // Company without one never appears. The rows arrive in display order and are grouped in memory.
    public async Task<IReadOnlyList<CompanyWithActiveVacancies>> ListAsync(CancellationToken cancellationToken)
    {
        var rows = await (
                from vacancy in dbContext.Vacancies.AsNoTracking()
                join company in dbContext.Companies.AsNoTracking()
                    on vacancy.CompanyId equals (Guid?)company.Id
                where vacancy.IsActive
                select new
                {
                    CompanyId = company.Id,
                    company.Name,
                    company.Address.Street,
                    company.Address.HouseNumber,
                    company.Address.PostalCode,
                    company.Address.City,
                    vacancy.Title,
                    vacancy.Description,
                })
            .OrderByIgnoringCase(row => row.Name)
            .ThenBy(row => row.CompanyId)
            .ThenByIgnoringCase(row => row.Title)
            .ToListAsync(cancellationToken);

        // GroupBy keeps the groups, and the rows within each, in the order the query returned them.
        return rows
            .GroupBy(row => row.CompanyId)
            .Select(group =>
            {
                var company = group.First();
                return new CompanyWithActiveVacancies(
                    company.Name,
                    new AddressResponse(company.Street, company.HouseNumber, company.PostalCode, company.City),
                    group.Select(row => new CompanyWithActiveVacancies.ActiveVacancy(row.Title, row.Description)).ToList());
            })
            .ToList();
    }
}
 create mode 100644 src_ai_agentic/src/VacancyOverview.Infrastructure/Persistence/CaseInsensitiveOrdering.cs
A total of 1 test files matched the specified pattern.
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    96, Skipped:     0, Total:    96, Duration: 28 ms - VacancyOverview.Domain.Tests.dll (net10.0)

Passed!  - Failed:     0, Passed:   111, Skipped:     0, Total:   111, Duration: 5 s - VacancyOverview.Api.Tests.dll (net10.0)
No changes have been made to the model since the last migration.
All checks passed.
```

</details>

<details><summary>Tool · Mark spec and tickets resolved and commit</summary>

**Command**

```bash
cd ~/Developer/vacature_overview/src_ai_agentic/.scratch/show-companies-with-active-vacancies && python3 - <<'EOF'
import re
notes = {
 'issues/01-mark-a-vacancy-active.md': "Resolved on branch `show-companies-with-active-vacancies` by `/implement-spec`: `d7be6ce`..`7568c0d`.",
 'issues/02-visitor-sees-companies-with-active-vacancies.md': "Resolved on branch `show-companies-with-active-vacancies` by `/implement-spec`: `44a9273`..`420b76e`; code-review fixes `1bba1aa`..`b035e8f`.",
 'issues/03-visitor-list-is-ordered-and-renders-text-safely.md': "Resolved on branch `show-companies-with-active-vacancies` by `/implement-spec`: `9338cf6`..`26f0a39`; code-review fixes `1bba1aa`..`b035e8f` (including a lone `\\r` line-break test).",
}
for p, n in notes.items():
    s = open(p).read()
    s = s.replace('**Status:** ready-for-agent', '**Status:** resolved').replace('- [ ]', '- [x]')
    s = s.rstrip('\n') + f"\n\n## Comments\n\n{n}\n"
    open(p,'w').write(s)
s = open('spec.md').read().replace('Status: ready-for-agent', 'Status: resolved', 1)
s = s.rstrip('\n') + "\n\n## Comments\n\nResolved on branch `show-companies-with-active-vacancies` by `/implement-spec`: 01 `d7be6ce`..`7568c0d`, 02 `44a9273`..`420b76e`, 03 `9338cf6`..`26f0a39`; code-review fixes `1bba1aa`..`b035e8f` (one home for the Active Vacancy predicate and for case-insensitive ordering, Visitor read model reuses AddressResponse, line splitting moved to the page model, lone `\\r` test).\n"
open('spec.md','w').write(s)
EOF
grep -c '\- \[ \]' issues/*.md; grep -h 'Status' spec.md issues/*.md
cd ~/Developer/vacature_overview && git add src_ai_agentic/.scratch/show-companies-with-active-vacancies && git commit -q -F - <<'EOF'
Resolve User Story 2 spec and tickets

Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
EOF
git log --oneline -1
```

**Output**

```
issues/01-mark-a-vacancy-active.md:0
issues/02-visitor-sees-companies-with-active-vacancies.md:0
issues/03-visitor-list-is-ordered-and-renders-text-safely.md:0
Status: resolved
**Status:** resolved
**Status:** resolved
**Status:** resolved
8223ab5 Resolve User Story 2 spec and tickets
Shell cwd was reset to ~/Developer/vacature_overview/src_ai_agentic
```

</details>

**Claude** · 09:20

Now clean up the four implementer worktrees (leaving the unrelated older one alone).

<details><summary>Tool · Remove implementer worktrees and their merged branches</summary>

**Command**

```bash
cd ~/Developer/vacature_overview && for a in a614b62308b4e393c adfc24327ef79a5b6 aa60e26b4d2734c73 a25bb6a5256061fb8; do git -C .claude/worktrees/agent-$a status --short | head -3; git worktree remove .claude/worktrees/agent-$a && git branch -D worktree-agent-$a >/dev/null; done; git branch -D implement/01-mark-a-vacancy-active implement/02-visitor-page implement/03-visitor-ordering-and-text implement/story-2-review-fixes; git worktree list; git branch
```

**Output**

```
Deleted branch implement/01-mark-a-vacancy-active (was 7568c0d).
Deleted branch implement/02-visitor-page (was 420b76e).
Deleted branch implement/03-visitor-ordering-and-text (was 26f0a39).
Deleted branch implement/story-2-review-fixes (was b035e8f).
~/Developer/vacature_overview                                                8223ab5 [show-companies-with-active-vacancies]
~/Developer/vacature_overview/.claude/worktrees/company-id-delete-bug-088cdb 43d93d8 [claude/company-id-delete-bug-088cdb] prunable
+ claude/company-id-delete-bug-088cdb
  main
* show-companies-with-active-vacancies
Shell cwd was reset to ~/Developer/vacature_overview/src_ai_agentic
```

</details>

**Claude** · 09:20

All three Story 2 tickets are built, reviewed and resolved on the local branch `show-companies-with-active-vacancies`. I ran `scripts/check.sh` on the final branch myself and it passed: 96 domain tests, 111 API tests, and no pending model changes. The branch isn't pushed yet.

What Story 2 adds:
- **Backoffice API:** Vacancies have a required `isActive` field. A Vacancy can only be active when it's linked to a Company, and turning it inactive is always an explicit choice. The migration makes existing linked Vacancies active and leaves unlinked ones inactive.
- **Visitor page at `/`:** it lists every Company that has at least one Active Vacancy, with its name and Address and only its Active Vacancies. Companies are sorted by name and Vacancies by title, ignoring case. Content can't inject markup, line breaks in descriptions are kept, and an empty list shows a short message. It works in every environment, not only Development.
- **Review fixes:** neither review found anything blocking. One implementer then cleaned up the smells:
  - the query now writes the "Active Vacancy of this Company" rule once
  - case-insensitive sorting lives in one place, shared with the Story 1 lists
  - the page reuses the existing Address shape
  - splitting descriptions into lines moved out of the view
  - there's a new test for descriptions with lone `\r` line breaks
- **One trade-off from the fixes:** the database still filters and sorts, but grouping Vacancies under their Company now happens in memory after the query.

The spec and all three tickets are marked `resolved`, with commit references, in `8223ab5`. I removed the four implementer worktrees and their branches. The older `company-id-delete-bug` worktree from another session is untouched.

Should I merge the branch into `main` and push it, as Story 1 was, or push it and open a pull request?

### /code-review loop on PR #2

**You** · 09:54

> open pr, loop and do a /code-review and fix directly untill no medium issues arise. Then merge the pr

<details><summary>Tool · Push the branch and list recent PRs</summary>

**Command**

```bash
cd ~/Developer/vacature_overview && git push -u origin show-companies-with-active-vacancies 2>&1 | tail -2; gh pr list --state all --limit 5
```

**Output**

```
 * [new branch]      show-companies-with-active-vacancies -> show-companies-with-active-vacancies
branch 'show-companies-with-active-vacancies' set up to track 'origin/show-companies-with-active-vacancies'.
1	Add src_autonomous: vacancy overview MVP (user stories 1-3)	claude/bold-cray-vmo5rw	OPEN	2026-12-08T05:43:27Z
Shell cwd was reset to ~/Developer/vacature_overview/src_ai_agentic
```

</details>

<details><summary>Tool · Skill: pr</summary>

</details>

<details><summary>Tool · Write PR body and open the pull request</summary>

**Command**

````bash
cd ~/Developer/vacature_overview && cat > /private/tmp/claude-501/s/952323608594/scratchpad/pr-body.md <<'EOF'
User Story 2: a Visitor sees every Company with at least one Active Vacancy. Spec: `src_ai_agentic/.scratch/show-companies-with-active-vacancies/spec.md` (resolved, with tickets 01–03).

## Summary

Backoffice Vacancy contract gains a required `isActive`; an Active Vacancy must be linked to a Company (domain rule, ADR 0003):

```diff
 POST /vacancies, PUT /vacancies/{id}
-  { title, description, companyId }
+  { title, description, companyId, isActive }   // isActive required
+  400 under isActive: missing | not a boolean | true while companyId is null
```

New Visitor page, served by the Api host (ADR 0004):

```text
GET /  (Razor Page, every environment, no auth)
  ListCompaniesWithActiveVacanciesHandler            Application
    ICompaniesWithActiveVacanciesReader              Infrastructure: one EF query
      Active Vacancies joined to their Company       filter + case-insensitive order in SQL
      grouped per Company in memory
  render: name, Address, Active Vacancies (title, description)
          HTML-encoded, description line breaks kept, empty-state message
```

```diff
 src_ai_agentic/
+├── docs/adr/0004-visitor-page-in-the-api-host.md
 ├── src/VacancyOverview.Api/
+│   └── Pages/                       # the Visitor page
 ├── src/VacancyOverview.Application/
+│   └── ActiveVacancies/             # query handler, read interface, read model
 └── src/VacancyOverview.Infrastructure/Persistence/
+    ├── CompaniesWithActiveVacanciesReader.cs
+    ├── CaseInsensitiveOrdering.cs   # shared with the Story 1 repositories
+    └── Migrations/…MarkVacanciesActive   # adds IsActive, backfills
```

## Evidence

`scripts/check.sh` on the branch tip: build clean, Domain 96/96, Api 111/111, no pending model changes.

- **Before:** no notion of an active Vacancy; `GET /` → 404.
  **After:** HTTP tests (data set up only through the REST API, page parsed with AngleSharp) prove:
  ```text
  Company with only inactive Vacancies      → not on page
  Company with mixed Vacancies              → only the Active ones shown
  unlinked Vacancy                          → never shown
  "acme", "Mango", "Zeta"                   → listed in that order (titles likewise)
  "<script>" in any field                   → shown as text
  "a\nb", "a\r\nb", "a\rb" in description   → separate lines
  no qualifying Company                     → "There are no vacancies at the moment."
  running as Production                     → page served
  PUT { companyId: null, isActive: true }   → 400 under isActive, Vacancy unchanged
  ```
- Migration backfill (linked → active, unlinked → inactive) verified by hand on a scratch SQLite file, as the spec says.

## Merge Danger

**Door:** two-way

The migration has a `Down` that drops the column; reverting the PR restores Story 1 behaviour.

**Blast Radius:** backoffice-clients

Every Vacancy POST/PUT must now send `isActive`, so existing backoffice clients that omit it get a `400`. On deploy, every currently linked Vacancy becomes public on `/`.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
EOF
gh pr create --base main --head show-companies-with-active-vacancies --title "Show Companies with their Active Vacancies to Visitors (User Story 2)" --body-file /private/tmp/claude-501/s/952323608594/scratchpad/pr-body.md
````

**Output**

```
https://github.com/AnandSie/vacature_overview/pull/2
Shell cwd was reset to ~/Developer/vacature_overview/src_ai_agentic
```

</details>

<details><summary>Tool · Confirm the migration's Down drops the column</summary>

**Command**

```bash
sed -n '/Down/,$p' src/VacancyOverview.Infrastructure/Persistence/Migrations/*MarkVacanciesActive.cs | head -15
```

**Output**

```
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Vacancies");
        }
    }
}
```

</details>

<details><summary>Tool · get_status</summary>

**Input**

```
{}
```

**Output**

```
{
  "bound": true,
  "pr": {
    "number": 2,
    "url": "https://github.com/AnandSie/vacature_overview/pull/2",
    "repo": "AnandSie/vacature_overview",
    "host": "github.com",
    "title": "Show Companies with their Active Vacancies to Visitors (User Story 2)",
    "state": "open",
    "draft": false,
    "base": "main",
    "head": "show-companies-with-active-vacancies"
  },
  "checks": {
    "available": true,
    "passing": 0,
    "failing": 0,
    "pending": 1,
    "skipped": 0,
    "cancelled": 0,
    "failingChecks": []
  },
  "mergeQueue": {
    "enabled": false,
    "queued": false
  },
  "monitor": {
    "auto_fix": false,
    "address_comments": false,
    "auto_merge": false,
    "auto_merge_unavailable": "The repository doesn't allow auto-merge; an admin can turn on \"Allow auto-merge\" in its settings on GitHub.",
    "auto_archive_on_close": false
  }
}
```

</details>

<details><summary>Tool · Skill: code-review</summary>

**Arguments**

```
Review branch show-companies-with-active-vacancies since main (90471b4), round 2 (after review fixes). Spec: src_ai_agentic/.scratch/show-companies-with-active-vacancies/spec.md with tickets in its issues/ folder. Rate each finding high/medium/low.
```

</details>

<details><summary>Tool · Subagent: Standards review round 2</summary>

**Prompt**

```
You are the Standards reviewer. Read-only: do not edit, commit or check out anything.

Repo git root: ~/Developer/vacature_overview (work inside `src_ai_agentic/`); branch `show-companies-with-active-vacancies` is checked out.
Diff: `git diff 90471b4...HEAD`. Commits: `git log 90471b4..HEAD --oneline` (21 commits, d7be6ce..8223ab5, incl. review fixes 1bba1aa..b035e8f).

Standards sources (under src_ai_agentic/): `CODING_STANDARDS.md`, `CLAUDE.md`, `docs/agents/development.md`, `docs/agents/domain.md`, `GLOSSARY.md`, ADRs `docs/adr/0001`–`0004`.

Smell baseline (Fowler ch.3; a documented repo standard overrides it; always judgement calls):
- Mysterious Name → rename. - Duplicated Code → extract. - Feature Envy → move method to its data. - Data Clumps → bundle into a type. - Primitive Obsession → own type. - Repeated Switches → polymorphism/shared map. - Shotgun Surgery → gather. - Divergent Change → split. - Speculative Generality → delete. - Message Chains → hide behind one method. - Middle Man → cut it. - Refused Bequest → composition.

Already decided and NOT to be re-raised: the pass-through ListCompaniesWithActiveVacanciesHandler (ADR 0002/0004 accept it); `ValidationErrors.Add` being public; SQLite NOCASE folding ASCII only (matches Story 1); non-boolean `isActive` failing at JSON parsing so not reported with other field errors (same as Story 1's companyId).

Brief: Report, per file/hunk where relevant, (a) every place the diff violates a documented standard: cite the standard (file + the rule); and (b) any baseline smell you spot: name it and quote the hunk. Distinguish hard violations from judgement calls. Skip anything tooling enforces (scripts/check.sh: warnings-as-errors build, tests, pending migrations, banned attributes). Also look for real bugs (correctness, security, performance). Rate EVERY finding high / medium / low, where medium = worth fixing before merge (a real defect, a documented-standard breach, or a smell with concrete maintenance cost), low = cosmetic or debatable. Under 400 words.
```

</details>

<details><summary>Tool · Subagent: Spec review round 2</summary>

**Prompt**

```
You are the Spec reviewer. Read-only: do not edit, commit or check out anything.

Repo git root: ~/Developer/vacature_overview (work inside `src_ai_agentic/`); branch `show-companies-with-active-vacancies` is checked out.
Diff: `git diff 90471b4...HEAD`. Commits: `git log 90471b4..HEAD --oneline` (21 commits, d7be6ce..8223ab5, incl. review fixes 1bba1aa..b035e8f).

Spec: `src_ai_agentic/.scratch/show-companies-with-active-vacancies/spec.md`, tickets with acceptance criteria in its `issues/` folder. Vocabulary: `src_ai_agentic/GLOSSARY.md`; ADR 0004 in `src_ai_agentic/docs/adr/`.

Already decided and NOT to be re-raised: NOCASE folds ASCII only (matches Story 1); non-boolean `isActive` fails at JSON parsing so not reported with other field errors (same as Story 1's companyId); migration backfill verified by hand, not by a test (spec says so). Note the review fixes moved the Visitor query to "join Active Vacancies to Companies, order in SQL, group per Company in memory"; check this still meets "Filtering and ordering happen in the database query, not in the page."

Brief: Report: (a) requirements the spec asked for that are missing or partial; (b) behaviour in the diff that wasn't asked for (scope creep); (c) requirements that look implemented but where the implementation looks wrong. Quote the spec line for each finding. Rate EVERY finding high / medium / low, where medium = worth fixing before merge (a spec requirement not met or wrongly met), low = cosmetic or debatable. Under 400 words.
```

</details>

**Claude** · 09:55

I opened [PR #2](https://github.com/AnandSie/vacature_overview/pull/2) and pushed the branch. CI is still pending. The second code-review round is running now, as two reviewers in parallel: one checks the coding standards, the other the spec. When they report, I'll fix any medium or higher findings myself and review again, repeating until a round comes back clean, then merge.

<details><summary><b>Subagent report:</b> Spec review round 2</summary>

Spec review of `90471b4...HEAD` (show-companies-with-active-vacancies)

I found no high or medium findings. Every user story (1–33) and every ticket acceptance criterion is implemented, and each one has a matching test: 13 Visitor page tests, 12 backoffice HTTP tests for `isActive` and 11 domain tests.

**On the query check you asked about.** "Filtering and ordering happen in the database query, not in the page."
- This is still met. `CompaniesWithActiveVacanciesReader` filters in SQL with `where vacancy.IsActive` and an inner join on `CompanyId`. That join drops unlinked Vacancies and Companies without an Active Vacancy. It also orders in SQL: name NOCASE, then CompanyId, then title NOCASE.
- The in-memory `GroupBy` only reshapes rows that are already filtered and ordered. LINQ-to-Objects `GroupBy` keeps first-seen order, so the order comes from SQL.
- It runs in Infrastructure, not in the page. No finding.

**(a) Missing or partial:** none.

**(b) Scope creep:**
1. **Low.** "Companies are ordered by name and Vacancies by title, both case-insensitive." The reader adds a `ThenBy(row => row.CompanyId)` tie-break that the spec doesn't ask for. It is needed so that two Companies with the same name stay separate groups, and it changes nothing visible. It is fine, but undocumented beyond the code comment.
2. **Low.** "Styling is minimal." The page has an inline `<style>` block with four rules. That is within "minimal" and only noted for completeness.

**(c) Implemented but debatable:**
3. **Low.** "[The page] holds no logic beyond rendering the query's read model." `IndexModel.LinesOf` splits descriptions on `\r\n`, `\r` and `\n`. This is logic that serves rendering, and the review fix put it there on purpose. It is debatable at most.
4. **Low.** "It returns a read model: Companies, each with name and Address…" The Visitor read model `CompanyWithActiveVacancies` reuses the backoffice `AddressResponse` DTO, which couples the Visitor read model to the backoffice contract. It works and was a deliberate review fix, so it is just a coupling note.

**Checks I made that turned up nothing to report:**
- **Domain:** "The Vacancy never deactivates itself." `Validate` raises the "An active Vacancy must be linked to a Company." error, and an invalid `Update` throws before any field is assigned, so it changes nothing.
- **Migration:** It adds the non-null column with default false, then `UPDATE … SET IsActive = 1 WHERE CompanyId IS NOT NULL`. That matches the spec.
- **Page:** It is at `@page "/"` and registered outside the `IsDevelopment()` block. Content is encoded by Razor, with `<br>` as the only markup. The empty-state message matches the spec, there is no JavaScript, and there is no public JSON endpoint.
- **Backoffice repositories:** They still return every record. The only change is a refactor to the shared `OrderByIgnoringCase`.

Files:
- ~/Developer/vacature_overview/src_ai_agentic/src/VacancyOverview.Infrastructure/Persistence/CompaniesWithActiveVacanciesReader.cs
- ~/Developer/vacature_overview/src_ai_agentic/src/VacancyOverview.Api/Pages/Index.cshtml
- ~/Developer/vacature_overview/src_ai_agentic/src/VacancyOverview.Api/Pages/Index.cshtml.cs

</details>

**Claude** · 09:55

The spec review for round 2 is back with no medium or high findings, only four low ones. I'm waiting for the standards review before deciding whether anything needs fixing.

<details><summary><b>Subagent report:</b> Standards review round 2</summary>

Standards review of 90471b4...HEAD (src_ai_agentic). I found no hard violations of a documented standard and no high or medium defects.

**Documented standards: all met**
- CODING_STANDARDS "Lists people read sort case-insensitively": the reader orders by Company name and then Vacancy title with NOCASE. The tests use mixed case ("Zeta"/"acme"/"Mango", "Tester"/"analyst"/"Developer").
- CODING_STANDARDS "Errors speak the API's language": errors are keyed `isActive`, and the messages name no internal type.
- CODING_STANDARDS "Every request field's rules have an HTTP test": MarkVacancyActiveTests covers isActive being required, the active-needs-company rule on create and on update (including unlinking), and errors reported together with the other failed fields.
- ADR 0003: the rule lives in `Vacancy.Validate`, and no data annotations were added.
- ADR 0004: the page is a Razor Page in the Api host, and its read logic sits in an Application handler.
- development.md: the migration is in the same commit, and the wiring is in both `DependencyInjection.cs` files.
- GLOSSARY: "Active Vacancy" and "Visitor" are used consistently, with no Dutch identifiers.
- The migration backfill (`UPDATE ... SET IsActive = 1 WHERE CompanyId IS NOT NULL`) matches spec item 14 and line 75.

**Smells (all judgement calls)**
1. **Low: Inappropriate coupling / reused DTO.** `CompanyWithActiveVacancies` reuses `AddressResponse` from `Application.Companies`: `AddressResponse Address,`. The Visitor read model now changes whenever the backoffice API contract changes. A Visitor-owned address record would decouple them. This is debatable because the shapes are identical today.
2. **Low: Data Clumps.** `Create`, `Update` and `Validate` each take `(string? title, string? description, Guid? companyId, bool? isActive)`. That is the same four values as `VacancyRequest`, passed around separately. The clump grew by one field in this diff. Debatable, since the domain shouldn't depend on an Application DTO.
3. **Low: Inconsistency.** `private const string IsActiveField = "isActive";` sits next to inline `"title"` and `"description"` literals in the same method. The constant is justified (it's used twice), but the style is mixed.
4. **Low: Untested tie-break.** `.ThenBy(row => row.CompanyId)` in `CompaniesWithActiveVacanciesReader` keeps two Companies with the same name as separate groups. That's correct, but no test proves it, so a refactor could silently merge them.

**Bugs, security, performance**
- **Correctness:** the GroupBy-after-ordered-query keeps the order, because LINQ-to-Objects GroupBy preserves first-occurrence order. The `on vacancy.CompanyId equals (Guid?)company.Id` join is right.
- **Security:** Razor HTML-encodes every field. `LinesOf` splits the text before encoding and only `<br>` is emitted as markup, so I see no XSS path. Low: the page sets no CSP or security headers, which is outside the spec.
- **Performance:** Low. The page loads every Active Vacancy with its full description (up to 4000 chars) and has no paging. That's fine at MVP scale.

Nothing here blocks the merge.

</details>

<details><summary>Tool · Check CI results and mergeability of PR 2</summary>

**Command**

```bash
cd ~/Developer/vacature_overview && gh pr checks 2; gh pr view 2 --json mergeable,mergeStateStatus
```

**Output**

```
check	pending	0	https://github.com/AnandSie/vacature_overview/actions/runs/48024137747/job/147332388343	
check	pass	59s	https://github.com/AnandSie/vacature_overview/actions/runs/48024096271/job/147332247945	
{"mergeStateStatus":"UNSTABLE","mergeable":"MERGEABLE"}
Shell cwd was reset to ~/Developer/vacature_overview/src_ai_agentic
```

</details>

<details><summary>Tool · Confirm both CI runs are for the same head commit</summary>

**Command**

```bash
cd ~/Developer/vacature_overview && gh pr view 2 --json headRefOid -q .headRefOid && gh run list --branch show-companies-with-active-vacancies --limit 3 --json headSha,event,status,conclusion
```

**Output**

```
8223ab556e87d506e8d9aac74a2b1b70aa166093
[{"conclusion":"","event":"pull_request","headSha":"8223ab556e87d506e8d9aac74a2b1b70aa166093","status":"in_progress"},{"conclusion":"success","event":"push","headSha":"8223ab556e87d506e8d9aac74a2b1b70aa166093","status":"completed"}]
Shell cwd was reset to ~/Developer/vacature_overview/src_ai_agentic
```

</details>

**Claude** · 09:56

The same commit already passed CI on push, and `main` hasn't moved since the branch was cut, so the pending pull_request run checks identical code. Merging now.

<details><summary>Tool · Merge PR 2 and delete its branch</summary>

**Command**

```bash
cd ~/Developer/vacature_overview && gh pr merge 2 --merge --delete-branch 2>&1 | tail -3; gh pr view 2 --json state,mergeCommit -q '.state+" "+.mergeCommit.oid'; git branch --show-current; git log --oneline -1
```

**Output**

```
 create mode 100644 src_ai_agentic/tests/VacancyOverview.Api.Tests/Vacancies/MarkVacancyActiveTests.cs
 create mode 100644 src_ai_agentic/tests/VacancyOverview.Api.Tests/VisitorPage/VisitorPageTests.cs
 create mode 100644 src_ai_agentic/tests/VacancyOverview.Domain.Tests/Vacancies/ActiveVacancyTests.cs
MERGED 2623dc89a3d8947ee670559f219d1bc1b0cb11e2
main
2623dc8 Merge pull request #2 from AnandSie/show-companies-with-active-vacancies
Shell cwd was reset to ~/Developer/vacature_overview/src_ai_agentic
```

</details>

**Claude** · 09:56

I merged [PR #2](https://github.com/AnandSie/vacature_overview/pull/2) into `main` (merge commit `2623dc8`) and deleted the branch. Your local checkout is back on an up-to-date `main`, so User Story 2 is done.

**Review loop:** it ended after one round. The second code review found no medium or high issues on either axis, so I made no further fixes.

**CI:** I merged while the PR-triggered CI run was still going. CI had already passed on the same commit when the branch was pushed, and `main` hadn't changed since the branch was cut, so that run was checking identical code. Its result will show on the PR.

**Low findings left as they are.** You may want to pick some up later:
- The Visitor page's data reuses the backoffice Address shape, so a change to the backoffice API contract also changes what the page receives.
- If two Companies have the same name, they stay as separate entries on the page. That's correct, but no test proves it.
- The page sends no security headers, such as a content security policy (CSP). The spec doesn't ask for them.
- The page loads every Active Vacancy with its full description and has no paging, which is fine at this size.
- Smaller code-style points: the four Vacancy fields are passed as separate parameters, and the Vacancy validation names one field with a constant and the others inline.

### /retro

**You** · 09:57 · `/retro`

<details><summary>Tool · Skill: writing-for-agents</summary>

</details>

<details><summary>Tool · Read CI workflow, check script, hooks and standards outline</summary>

**Command**

```bash
cd ~/Developer/vacature_overview && ls .github/workflows && cat .github/workflows/*.yml | head -40; cat src_ai_agentic/scripts/check.sh; ls .git/hooks | grep -v sample; wc -l src_ai_agentic/CODING_STANDARDS.md src_ai_agentic/CLAUDE.md CLAUDE.md ~/.claude/CLAUDE.md 2>/dev/null; grep -n "^#" src_ai_agentic/CODING_STANDARDS.md; grep -rn "isActive = false" src_ai_agentic/tests --include='*.cs' | wc -l; ls src_ai_agentic/tests/VacancyOverview.Api.Tests
```

**Output**

```
src-ai-agentic.yml
name: src_ai_agentic

on:
  push:
    paths:
      - "src_ai_agentic/**"
      - ".github/workflows/src-ai-agentic.yml"
  pull_request:
    paths:
      - "src_ai_agentic/**"
      - ".github/workflows/src-ai-agentic.yml"

jobs:
  check:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
      - uses: actions/setup-dotnet@v4
        with:
          dotnet-version: "10.0.x"
      - run: src_ai_agentic/scripts/check.sh
#!/usr/bin/env bash
# The full guardrail for this solution: CI runs exactly this. Run it before committing.
set -euo pipefail
cd "$(dirname "$0")/.."

dotnet tool restore
dotnet build --nologo
dotnet test --nologo --no-build

# A model change without a migration breaks startup, and with it every API test.
dotnet ef migrations has-pending-model-changes \
  --project src/VacancyOverview.Infrastructure \
  --startup-project src/VacancyOverview.Api \
  --no-build

# [Produces("application/json")] on a controller turns ProblemDetails errors into plain application/json.
if grep -rn --include='*.cs' '\[Produces(' src; then
  echo "Remove [Produces(...)]: error responses must stay application/problem+json." >&2
  exit 1
fi

echo "All checks passed."
      12 src_ai_agentic/CODING_STANDARDS.md
      19 src_ai_agentic/CLAUDE.md
       3 CLAUDE.md
      34 total
1:# Coding standards
5:## API behaviour
10:## Tests
      18
ApiDescriptionTests.cs
ApiFactory.cs
Companies
MalformedRequestBodyTests.cs
PersistenceTests.cs
Vacancies
VacancyOverview.Api.Tests.csproj
VisitorPage
bin
obj
Shell cwd was reset to ~/Developer/vacature_overview/src_ai_agentic
```

</details>

**Claude** · 09:57

# Retro: User Story 2 session

The session went smoothly overall. `scripts/check.sh` caught nothing, because every implementer ran it before each commit. Both review rounds raised only judgement calls. Most of the friction came from the test layout, the review loop and the hand-offs between agents. Here are the candidates, most severe first.

## 1. Coding standards / tests: no shared builder for test requests (medium)

Making `isActive` required meant editing about 70 places across 7 test files. Every API test builds Vacancy request bodies as inline anonymous objects, and every domain test calls `Vacancy.Create(...)` with each argument written out. The next required field will cost the same scattered edit. Story 3 could easily add one, for example a closing date.

**Proposal:** add small test helpers, one per test project:
- one that builds a valid Vacancy request body (API tests);
- one that creates a valid Vacancy (domain tests).

Each takes overrides for the field a test cares about. Add one line to `docs/agents/development.md` → *API tests*: "Build request bodies with the helpers; a test spells out only the field it is about." A reviewer can judge whether new tests follow it, so it goes in development.md as a judgement call, not as a check.

## 2. Code-review skill: no severity, and no memory of settled findings (medium)

You asked me to loop "until no medium issues", but the `/code-review` skill has no severity scale, so I added "rate each finding high/medium/low" to round 2 by hand. Round 2 also needed a hand-written list of findings already decided in round 1, so the reviewers wouldn't raise them again.

**Proposal**, in the global `~/.claude/skills/code-review/SKILL.md`:
- **Severity:** both reviewer briefs always rate each finding *high / medium / low*, with medium defined as "fix before merge". The one-line summary then counts findings per severity.
- **Settled findings:** add a step that reads a `## Review decisions` section from the spec's Comments, if there is one, and passes it to both reviewers as "settled, don't re-raise". Whoever decides to leave a finding alone writes it into that section. In this session that would have been the pass-through handler, the public `ValidationErrors.Add` and NOCASE folding only ASCII letters.

## 3. Automated checks: migration data steps aren't tested (medium-low)

The backfill that set existing Vacancies to active was checked once, by hand, on a scratch SQLite file. This was the only one-way-ish piece of the change, since it decides what becomes public on deploy. Nothing guards it against a later edit, and nothing helps the next migration that changes data.

**Proposal:** add a small helper to the API test project that:
1. migrates a file database up to a named migration;
2. seeds rows with raw SQL;
3. applies the rest of the migrations;
4. lets the test assert on the result.

`PersistenceTests` already uses a file database, so this is a short step from there. Then add a line to development.md → *Migrations*: "A migration that changes data gets a test with the migration helper."

## 4. Navigation: the Visitor page's test hooks are only in the code (low)

Ticket 03 and the review fixes both had to rediscover the page's markup hooks (`.company`, `.vacancy-description`, `.no-vacancies`, …) and the pattern of parsing the page with AngleSharp. The next story that touches the page will do the same.

**Proposal:** add a three-line *Visitor page tests* section to development.md:
- the page is tested through `GET /` with AngleSharp;
- tests assert on the class hooks, not on raw text;
- test data goes in through the REST API.

## 5. Navigation: Story 1's spec contradicts the current code (low)

Story 1's Out of Scope still lists "no Vacancy status" and "no frontend". Story 2's spec says it replaces those two lines, but an agent reading only Story 1's spec won't know that.

**Proposal:** add a one-line note to Story 1's Comments: "Out of Scope lines on Vacancy status and frontend replaced by `.scratch/show-companies-with-active-vacancies/spec.md`."

## 6. Tool economy: CI runs twice on every PR commit (low)

The workflow triggers on `push` to any branch *and* on `pull_request`, so each commit on a PR branch gets two identical runs. The second one was still pending when we merged, and I had to check by hand that both ran on the same commit.

**Proposal:** limit `push` to `branches: [main]` in `.github/workflows/src-ai-agentic.yml`.

## 7. Orchestration: implementer worktrees don't start on the integration branch (low)

The worktrees for tickets 01 and 03 didn't start from the integration branch. Ticket 03 had to `reset --hard` onto it, and ticket 01's worktree came with an empty default branch next to the real one. The instruction to confirm the base in `/implement-spec` caught it both times, so nothing went wrong, but each implementer spent tool calls finding this out.

**Proposal:** in `/implement-spec`, have the orchestrator pass the integration branch tip SHA to each implementer. The implementer then starts with `git reset --hard <sha>` instead of first checking which branch it's on. The prompts this session did half of this already; making it the skill's wording makes it repeatable.

**Not worth changing:**
- `CLAUDE.md` (19 lines) and `CODING_STANDARDS.md` (12 lines) are lean, with no no-ops or sediment.
- CI already runs `scripts/check.sh` exactly, and a missing pre-commit hook isn't a gap while every agent runs check.sh before each commit.
- The usage-limit interruption had nothing to do with the environment.

Which of these should I apply?

**You** · 09:58

> Apply 1–3

<details><summary>Tool · Create branch and survey how tests build Vacancies</summary>

**Command**

```bash
cd ~/Developer/vacature_overview && git checkout -q -b retro-story-2-environment && cd src_ai_agentic/tests && cat VacancyOverview.Api.Tests/Vacancies/CreateAndRetrieveVacancyTests.cs && grep -n "isActive\|Vacancy.Create\|\.Update(" -r VacancyOverview.Domain.Tests VacancyOverview.Api.Tests --include='*.cs' | grep -v /obj/ | head -100
```

**Output**

```
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace VacancyOverview.Api.Tests.Vacancies;

public sealed class CreateAndRetrieveVacancyTests : IDisposable
{
    private readonly ApiFactory _factory = new();
    private readonly HttpClient _client;

    public CreateAndRetrieveVacancyTests()
    {
        _client = _factory.CreateClient();
    }

    public void Dispose() => _factory.Dispose();

    private static object ValidVacancy() => new
    {
        title = "Backend developer",
        description = "Builds and maintains the vacancy API.",
        isActive = false,
    };

    [Fact]
    public async Task Creating_a_valid_vacancy_returns_201_with_the_vacancy_and_its_location()
    {
        var response = await _client.PostAsJsonAsync("/vacancies", ValidVacancy());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        var id = body.GetProperty("id").GetGuid();
        Assert.NotEqual(Guid.Empty, id);
        Assert.Equal("Backend developer", body.GetProperty("title").GetString());
        Assert.Equal("Builds and maintains the vacancy API.", body.GetProperty("description").GetString());
        Assert.NotNull(response.Headers.Location);
        Assert.EndsWith($"/vacancies/{id}", response.Headers.Location!.ToString(), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task A_created_vacancy_can_be_retrieved_at_its_location()
    {
        var created = await _client.PostAsJsonAsync("/vacancies", ValidVacancy());
        var id = (await created.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();

        var response = await _client.GetAsync(created.Headers.Location);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(id, body.GetProperty("id").GetGuid());
        Assert.Equal("Backend developer", body.GetProperty("title").GetString());
        Assert.Equal("Builds and maintains the vacancy API.", body.GetProperty("description").GetString());
    }

    [Fact]
    public async Task Retrieving_an_unknown_vacancy_returns_404_problem_details()
    {
        var response = await _client.GetAsync($"/vacancies/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(404, body.GetProperty("status").GetInt32());
    }

    [Fact]
    public async Task Creating_a_vacancy_trims_every_field()
    {
        var response = await _client.PostAsJsonAsync("/vacancies", new
        {
            title = "  Backend developer ",
            description = "\tBuilds and maintains the vacancy API.\n",
            isActive = false,
        });

        var body = await r
… (18027 more characters)
```

</details>

<details><summary>Tool · Gauge Company request duplication and read helper patterns</summary>

**Command**

```bash
grep -c "street\b\|street =" -r VacancyOverview.Api.Tests --include='*.cs' | grep -v ':0'; grep -n "Company.Create" -r VacancyOverview.Domain.Tests --include='*.cs' | wc -l; sed -n 1,60p VacancyOverview.Api.Tests/Vacancies/LinkVacancyToCompanyTests.cs; sed -n 230,260p VacancyOverview.Api.Tests/VisitorPage/VisitorPageTests.cs
```

**Output**

```
VacancyOverview.Api.Tests/PersistenceTests.cs:1
VacancyOverview.Api.Tests/VisitorPage/VisitorPageTests.cs:4
VacancyOverview.Api.Tests/Companies/CreateAndRetrieveCompanyTests.cs:11
VacancyOverview.Api.Tests/Companies/UpdateCompanyTests.cs:9
VacancyOverview.Api.Tests/Companies/ListCompaniesTests.cs:3
VacancyOverview.Api.Tests/Companies/DeleteCompanyTests.cs:1
VacancyOverview.Api.Tests/Vacancies/LinkVacancyToCompanyTests.cs:1
VacancyOverview.Api.Tests/Vacancies/MarkVacancyActiveTests.cs:1
      13
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace VacancyOverview.Api.Tests.Vacancies;

public sealed class LinkVacancyToCompanyTests : IDisposable
{
    private readonly ApiFactory _factory = new();
    private readonly HttpClient _client;

    public LinkVacancyToCompanyTests()
    {
        _client = _factory.CreateClient();
    }

    public void Dispose() => _factory.Dispose();

    [Fact]
    public async Task A_vacancy_created_without_a_company_id_is_returned_unlinked()
    {
        var response = await _client.PostAsJsonAsync("/vacancies", new
        {
            title = "Backend developer",
            description = "Builds the vacancy API.",
            isActive = false,
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(JsonValueKind.Null, body.GetProperty("companyId").ValueKind);
    }

    [Fact]
    public async Task A_vacancy_created_with_a_null_company_id_is_unlinked()
    {
        var id = await CreateVacancy("Backend developer", companyId: null);

        var vacancy = await GetVacancy(id);
        Assert.Equal(JsonValueKind.Null, vacancy.GetProperty("companyId").ValueKind);
    }

    [Fact]
    public async Task A_vacancy_created_with_a_company_id_is_linked_to_that_company()
    {
        var acme = await CreateCompany("Acme");

        var response = await _client.PostAsJsonAsync("/vacancies", new
        {
            title = "Backend developer",
            description = "Builds the vacancy API.",
            companyId = acme,
            isActive = false,
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(acme, body.GetProperty("companyId").GetGuid());
        var stored = await GetVacancy(body.GetProperty("id").GetGuid());
        Assert.Equal(acme, stored.GetProperty("companyId").GetGuid());
    }

    private static string[] CompanyNamesOf(IDocument page) =>
        page.QuerySelectorAll(".company .company-name").Select(name => name.TextContent.Trim()).ToArray();

    private static string[] VacancyTitlesOf(IElement company) =>
        company.QuerySelectorAll(".vacancy .vacancy-title").Select(title => title.TextContent.Trim()).ToArray();

    private async Task<IDocument> GetPage()
    {
        var response = await _client.GetAsync("/");
        
… (965 more characters)
```

</details>

<details><summary>Tool · Locate inline request bodies and per-class create helpers</summary>

**Command**

```bash
cd ~/Developer/vacature_overview/src_ai_agentic/tests/VacancyOverview.Api.Tests && grep -n "new$\|new {\|new\b *$\|private .*Create\|ValidVacancy\|ValidCompany\|address = new" -r . --include='*.cs' | grep -v /obj/
```

**Output**

```
PersistenceTests.cs:29:            var created = await firstRun.CreateClient().PostAsJsonAsync("/companies", new
PersistenceTests.cs:32:                address = new { street = "Coolsingel", houseNumber = "40", postalCode = "3011 AD", city = "Rotterdam" },
VisitorPage/VisitorPageTests.cs:208:        var response = await _client.PutAsJsonAsync($"/vacancies/{vacancy}", new
VisitorPage/VisitorPageTests.cs:249:    private async Task<Guid> CreateVacancy(string title, string description, Guid? companyId, bool isActive)
VisitorPage/VisitorPageTests.cs:251:        var response = await _client.PostAsJsonAsync("/vacancies", new { title, description, companyId, isActive });
VisitorPage/VisitorPageTests.cs:256:    private async Task<Guid> CreateCompany(
VisitorPage/VisitorPageTests.cs:263:        var response = await _client.PostAsJsonAsync("/companies", new
VisitorPage/VisitorPageTests.cs:266:            address = new { street, houseNumber, postalCode, city },
Companies/UpdateCompanyTests.cs:24:        var response = await _client.PutAsJsonAsync($"/companies/{id}", new
Companies/UpdateCompanyTests.cs:27:            address = new { street = "Damrak", houseNumber = "1", postalCode = "1012 LG", city = "Amsterdam " },
Companies/UpdateCompanyTests.cs:46:        var response = await _client.PutAsJsonAsync($"/companies/{id}", new
Companies/UpdateCompanyTests.cs:49:            address = new { street = " ", houseNumber = "40", postalCode = (string?)null, city = new string('x', 101) },
Companies/UpdateCompanyTests.cs:64:        var response = await _client.PutAsJsonAsync($"/companies/{id}", new { name = "Acme Holding" });
Companies/UpdateCompanyTests.cs:77:        await _client.PutAsJsonAsync($"/companies/{id}", new
Companies/UpdateCompanyTests.cs:80:            address = new { street = "Damrak", houseNumber = "1", postalCode = "1012 LG", city = "" },
Companies/UpdateCompanyTests.cs:95:        var response = await _client.PutAsJsonAsync($"/companies/{Guid.NewGuid()}", new
Companies/UpdateCompanyTests.cs:98:            address = new { street = "Coolsingel", houseNumber = "40", postalCode = "3011 AD", city = "Rotterdam" },
Companies/UpdateCompanyTests.cs:114:    private async Task<Guid> CreateCompany()
Companies/UpdateCompanyTests.cs:116:        var response = await _client.PostAsJsonAsync("/companies", new
Companies/UpdateCompanyTests.cs:119:            address = new { street = "Coolsingel", houseNumber = "40", postalCode = "3011 AD", city = "Rotterdam" },
Companies/CreateAndRetrieveCompanyTests.cs:19:    private static object ValidCompany() => new
Companies/CreateAndRetrieveCompanyTests.cs:22:        address = new { street = "Coolsingel", houseNumber = "40", postalCode = "3011 AD", city = "Rotterdam" },
Companies/CreateAndRetrieveCompanyTests.cs:28:        var response = await _client.PostAsJsonAsync("/companies", ValidCompany());
Companies/CreateAndRetrieveCompanyTests.cs:47:        var created = await _client.PostAsJsonAsync("/companies", ValidCompany());
Companies
… (5996 more characters)
```

</details>

<details><summary>Tool · Read the rest of the Vacancy linking tests</summary>

**Command**

```bash
cat Vacancies/LinkVacancyToCompanyTests.cs | sed -n 60,300p
```

**Output**

```
        Assert.Equal(acme, stored.GetProperty("companyId").GetGuid());
    }

    [Fact]
    public async Task Listed_vacancies_show_which_company_each_is_linked_to()
    {
        var acme = await CreateCompany("Acme");
        var linked = await CreateVacancy("Backend developer", acme);
        var unlinked = await CreateVacancy("Tester", companyId: null);

        var body = await _client.GetFromJsonAsync<JsonElement>("/vacancies");

        Assert.Equal(
            [(linked, (Guid?)acme), (unlinked, null)],
            body.EnumerateArray().Select(vacancy => (
                vacancy.GetProperty("id").GetGuid(),
                CompanyIdOf(vacancy))));
    }

    [Fact]
    public async Task Creating_a_vacancy_linked_to_an_unknown_company_returns_400_on_company_id_and_creates_nothing()
    {
        var response = await _client.PostAsJsonAsync("/vacancies", new
        {
            title = "Backend developer",
            description = "Builds the vacancy API.",
            companyId = Guid.NewGuid(),
            isActive = false,
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(["companyId"], await ErrorKeysOf(response));
        var all = await _client.GetFromJsonAsync<JsonElement>("/vacancies");
        Assert.Equal(0, all.GetArrayLength());
    }

    [Fact]
    public async Task An_unknown_company_is_reported_together_with_the_other_failed_fields()
    {
        var response = await _client.PostAsJsonAsync("/vacancies", new
        {
            title = " ",
            description = "Builds the vacancy API.",
            companyId = Guid.NewGuid(),
            isActive = false,
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(["companyId", "title"], await ErrorKeysOf(response));
    }

    [Fact]
    public async Task Updating_an_unlinked_vacancy_with_a_company_id_links_it()
    {
        var acme = await CreateCompany("Acme");
        var id = await CreateVacancy("Backend developer", companyId: null);

        var response = await UpdateVacancy(id, acme);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(acme, CompanyIdOf(await GetVacancy(id)));
    }

    [Fact]
    public async Task Updating_a_linked_vacancy_with_another_company_id_relinks_it()
    {
        var acme = await CreateCompany("Acme");
        var mango = await CreateCompany("Mango");
        var id = await CreateVacancy("Backend developer", acme);

        var response = await UpdateVacancy(id, mango);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(mango, CompanyIdOf(await GetVacancy(id)));
    }

    [Fact]
    public async Task Updating_a_linked_vacancy_with_a_null_company_id_unlinks_it()
    {
        var acme = await CreateCompany("Acme");
        var id = await CreateVacancy(
… (6039 more characters)
```

</details>

<details><summary>Tool · Read Vacancy domain tests and Company call sites</summary>

**Command**

```bash
cd ~/Developer/vacature_overview/src_ai_agentic/tests/VacancyOverview.Domain.Tests && cat Vacancies/VacancyTests.cs Vacancies/UpdateVacancyTests.cs; grep -n "Company.Create\|company.Update\|\.Update(" Companies/CompanyTests.cs
```

**Output**

```
using VacancyOverview.Domain.Vacancies;

namespace VacancyOverview.Domain.Tests.Vacancies;

public sealed class VacancyTests
{
    [Fact]
    public void Creating_a_vacancy_gives_it_a_new_id()
    {
        var first = Vacancy.Create("Backend developer", "Builds the API.", companyId: null, isActive: false);
        var second = Vacancy.Create("Backend developer", "Builds the API.", companyId: null, isActive: false);

        Assert.NotEqual(Guid.Empty, first.Id);
        Assert.NotEqual(first.Id, second.Id);
    }

    [Fact]
    public void Creating_a_vacancy_trims_every_field()
    {
        var vacancy = Vacancy.Create("  Backend developer ", "\tBuilds the API.\n", companyId: null, isActive: false);

        Assert.Equal("Backend developer", vacancy.Title);
        Assert.Equal("Builds the API.", vacancy.Description);
    }

    public static TheoryData<string?> BlankValues => new() { null, "", "   ", "\t\n" };

    [Theory]
    [MemberData(nameof(BlankValues))]
    public void A_blank_title_is_rejected(string? blank)
    {
        var exception = Assert.Throws<DomainValidationException>(
            () => Vacancy.Create(blank, "Builds the API.", companyId: null, isActive: false));

        Assert.Equal(["title"], exception.Errors.Keys);
    }

    [Theory]
    [MemberData(nameof(BlankValues))]
    public void A_blank_description_is_rejected(string? blank)
    {
        var exception = Assert.Throws<DomainValidationException>(
            () => Vacancy.Create("Backend developer", blank, companyId: null, isActive: false));

        Assert.Equal(["description"], exception.Errors.Keys);
    }

    private static Vacancy CreateWith(string field, string value) => Vacancy.Create(
        field == "title" ? value : "Backend developer",
        field == "description" ? value : "Builds the API.", companyId: null, isActive: false);

    [Theory]
    [InlineData("title", 200)]
    [InlineData("description", 4000)]
    public void A_field_at_its_maximum_length_is_accepted(string field, int maximum)
    {
        var vacancy = CreateWith(field, new string('x', maximum));

        Assert.NotNull(vacancy);
    }

    [Theory]
    [InlineData("title", 200)]
    [InlineData("description", 4000)]
    public void A_field_one_over_its_maximum_length_is_rejected(string field, int maximum)
    {
        var exception = Assert.Throws<DomainValidationException>(
            () => CreateWith(field, new string('x', maximum + 1)));

        Assert.Equal([field], exception.Errors.Keys);
    }

    [Theory]
    [InlineData("title", 200)]
    [InlineData("description", 4000)]
    public void The_maximum_length_applies_after_trimming(string field, int maximum)
    {
        var vacancy = CreateWith(field, $"  {new string('x', maximum)}  ");

        Assert.NotNull(vacancy);
    }

    [Fact]
    public void Every_failed_field_is_reported_together()
    {
        var exception = Assert.Throws<DomainValidationException>(
            () => Vacancy.Create(" ", new string('x', 4
… (5385 more characters)
```

</details>

**Claude** · 09:59

Applying item 1 now: shared test builders, then switching the existing tests to use them.

<details><summary>Tool · Read remaining domain test fragments to refactor</summary>

**Command**

```bash
cat Vacancies/LinkVacancyToCompanyTests.cs | sed -n 1,12p; sed -n 78,90p Companies/CompanyTests.cs; sed -n 125,175p Companies/CompanyTests.cs; sed -n 1,30p Vacancies/ActiveVacancyTests.cs
```

**Output**

```
using VacancyOverview.Domain.Vacancies;

namespace VacancyOverview.Domain.Tests.Vacancies;

public sealed class LinkVacancyToCompanyTests
{
    private static readonly Guid Acme = Guid.Parse("6f1c2a4e-0000-4000-8000-000000000001");
    private static readonly Guid Mango = Guid.Parse("6f1c2a4e-0000-4000-8000-000000000002");

    [Fact]
    public void A_vacancy_created_without_a_company_is_unlinked()
    {
        Assert.Equal(["address.city"], exception.Errors.Keys);
    }

    private static Company CreateWith(string field, string value) => Company.Create(
        field == "name" ? value : "Acme",
        field == "address.street" ? value : "Coolsingel",
        field == "address.houseNumber" ? value : "40",
        field == "address.postalCode" ? value : "3011 AD",
        field == "address.city" ? value : "Rotterdam");

    [Theory]
    [InlineData("name", 200)]
    [InlineData("address.street", 200)]
        Assert.NotNull(company);
    }

    [Fact]
    public void Updating_a_company_replaces_its_name_and_address_and_keeps_its_id()
    {
        var company = Company.Create("Acme", "Coolsingel", "40", "3011 AD", "Rotterdam");
        var id = company.Id;

        company.Update(" Acme Holding ", " Damrak ", " 1 ", " 1012 LG ", " Amsterdam ");

        Assert.Equal(id, company.Id);
        Assert.Equal("Acme Holding", company.Name);
        Assert.Equal(Address.Create("Damrak", "1", "1012 LG", "Amsterdam"), company.Address);
    }

    [Fact]
    public void An_update_reports_every_failed_field_at_once()
    {
        var company = Company.Create("Acme", "Coolsingel", "40", "3011 AD", "Rotterdam");

        var exception = Assert.Throws<DomainValidationException>(
            () => company.Update(" ", null, new string('x', 11), "", new string('x', 101)));

        Assert.Equal(
            ["address.city", "address.houseNumber", "address.postalCode", "address.street", "name"],
            exception.Errors.Keys.Order());
    }

    [Fact]
    public void A_rejected_update_leaves_the_company_unchanged()
    {
        var company = Company.Create("Acme", "Coolsingel", "40", "3011 AD", "Rotterdam");

        Assert.Throws<DomainValidationException>(
            () => company.Update("Acme Holding", "Damrak", "1", "1012 LG", " "));

        Assert.Equal("Acme", company.Name);
        Assert.Equal(Address.Create("Coolsingel", "40", "3011 AD", "Rotterdam"), company.Address);
    }

    [Fact]
    public void Every_failed_field_is_reported_at_once()
    {
        var exception = Assert.Throws<DomainValidationException>(
            () => Company.Create(" ", null, new string('x', 11), "", new string('x', 101)));

        Assert.Equal(
            ["address.city", "address.houseNumber", "address.postalCode", "address.street", "name"],
            exception.Errors.Keys.Order());
    }
using VacancyOverview.Domain.Vacancies;

namespace VacancyOverview.Domain.Tests.Vacancies;

public sealed class ActiveVacancyTests
{
    private static readonly Guid Acme =
… (754 more characters)
```

</details>

<details><summary>Tool · Write: ~/Developer/vacature_overview/src_ai_agentic/tests/VacancyOverview.Domain.Tests/Valid.cs</summary>

**Content**

```
using VacancyOverview.Domain.Companies;
using VacancyOverview.Domain.Vacancies;

namespace VacancyOverview.Domain.Tests;

/// <summary>
/// Valid Companies and Vacancies. A test passes only the fields it is about and every other field gets a valid
/// value, so a new required field is added here once instead of in every test.
/// </summary>
internal static class Valid
{
    public static Company Company(
        string? name = "Acme",
        string? street = "Coolsingel",
        string? houseNumber = "40",
        string? postalCode = "3011 AD",
        string? city = "Rotterdam") =>
        Companies.Company.Create(name, street, houseNumber, postalCode, city);

    /// <summary>Replaces the Company's fields; every field not passed gets the same valid value as <see cref="Company"/>.</summary>
    public static void UpdateWith(
        this Company company,
        string? name = "Acme",
        string? street = "Coolsingel",
        string? houseNumber = "40",
        string? postalCode = "3011 AD",
        string? city = "Rotterdam") =>
        company.Update(name, street, houseNumber, postalCode, city);

    public static Vacancy Vacancy(
        string? title = "Backend developer",
        string? description = "Builds the API.",
        Guid? companyId = null,
        bool? isActive = false) =>
        Vacancies.Vacancy.Create(title, description, companyId, isActive);

    /// <summary>Replaces the Vacancy's fields; every field not passed gets the same valid value as <see cref="Vacancy"/>.</summary>
    public static void UpdateWith(
        this Vacancy vacancy,
        string? title = "Backend developer",
        string? description = "Builds the API.",
        Guid? companyId = null,
        bool? isActive = false) =>
        vacancy.Update(title, description, companyId, isActive);
}
```

</details>

<details><summary>Tool · Fix namespace lookup and replace domain test constructor calls with builders</summary>

**Command**

```bash
sed -i '' -e 's/        Companies\.Company\.Create(/        global::VacancyOverview.Domain.Companies.Company.Create(/' -e 's/        Vacancies\.Vacancy\.Create(/        global::VacancyOverview.Domain.Vacancies.Vacancy.Create(/' Valid.cs && grep -n global Valid.cs
python3 - <<'EOF'
import re
R = [
 ('Vacancy.Create("Backend developer", "Builds the API.", companyId: null, isActive: false)', 'Valid.Vacancy()'),
 ('Vacancy.Create("Backend developer", "Builds the API.", companyId: null, isActive: true)', 'Valid.Vacancy(isActive: true)'),
 ('Vacancy.Create("Backend developer", "Builds the API.", Acme, isActive: false)', 'Valid.Vacancy(companyId: Acme)'),
 ('Vacancy.Create("Backend developer", "Builds the API.", Acme, isActive: true)', 'Valid.Vacancy(companyId: Acme, isActive: true)'),
 ('Vacancy.Create("Backend developer", "Builds the API.", Acme, isActive: null)', 'Valid.Vacancy(companyId: Acme, isActive: null)'),
 ('Vacancy.Create("Backend developer", "Builds the API.", Acme, isActive)', 'Valid.Vacancy(companyId: Acme, isActive: isActive)'),
 ('Vacancy.Create("Backend developer", "Builds the API.", Acme, before)', 'Valid.Vacancy(companyId: Acme, isActive: before)'),
 ('Vacancy.Create("Backend developer", "Builds the API.", Acme, isActive: false)', 'Valid.Vacancy(companyId: Acme)'),
 ('Vacancy.Create(" ", "Builds the API.", Acme, isActive: null)', 'Valid.Vacancy(title: " ", companyId: Acme, isActive: null)'),
 ('Vacancy.Create("Backend developer", " ", companyId: null, isActive: true)', 'Valid.Vacancy(description: " ", isActive: true)'),
 ('Vacancy.Create("  Backend developer ", "\\tBuilds the API.\\n", companyId: null, isActive: false)', 'Valid.Vacancy(title: "  Backend developer ", description: "\\tBuilds the API.\\n")'),
 ('Vacancy.Create(blank, "Builds the API.", companyId: null, isActive: false)', 'Valid.Vacancy(title: blank)'),
 ('Vacancy.Create("Backend developer", blank, companyId: null, isActive: false)', 'Valid.Vacancy(description: blank)'),
 ('Vacancy.Create(" ", new string(\'x\', 4001), companyId: null, isActive: false)', 'Valid.Vacancy(title: " ", description: new string(\'x\', 4001))'),
 ('.Update("Backend developer", "Builds the API.", Acme, isActive: false)', '.UpdateWith(companyId: Acme)'),
 ('.Update("Backend developer", "Builds the API.", Mango, isActive: false)', '.UpdateWith(companyId: Mango)'),
 ('.Update("Backend developer", "Builds the API.", companyId: null, isActive: false)', '.UpdateWith()'),
 ('.Update("Backend developer", "Builds the API.", companyId: null, isActive: true)', '.UpdateWith(isActive: true)'),
 ('.Update("Backend developer", "Builds the API.", Acme, after)', '.UpdateWith(companyId: Acme, isActive: after)'),
 ('.Update(" ", "Builds the API.", Mango, isActive: false)', '.UpdateWith(title: " ", companyId: Mango)'),
 ('.Update("Frontend developer", "Builds the API.", Acme, isActive: null)', '.UpdateWith(title: "Frontend developer", companyId: Acme, isActive: null)'),
 ('.Update("Frontend developer", "Builds the API.", companyId: null, isActive: true)', '.UpdateWith(title: "Frontend developer", isActive: true)'),
 ('.Update("Frontend developer", "Builds the user interface.", companyId: null, isActive: false)', '.UpdateWith(title: "Frontend developer", description: "Builds the user interface.")'),
 ('.Update("  Frontend developer ", "\\tBuilds the user interface.\\n", companyId: null, isActive: false)', '.UpdateWith(title: "  Frontend developer ", description: "\\tBuilds the user interface.\\n")'),
 ('.Update(blank, "Builds the user interface.", companyId: null, isActive: false)', '.UpdateWith(title: blank)'),
 ('.Update("Frontend developer", blank, companyId: null, isActive: false)', '.UpdateWith(description: blank)'),
 ('.Update(" ", new string(\'x\', 4001), companyId: null, isActive: false)', '.UpdateWith(title: " ", description: new string(\'x\', 4001))'),
 ('.Update("Frontend developer", " ", companyId: null, isActive: false)', '.UpdateWith(title: "Frontend developer", description: " ")'),
 # companies
 ('Company.Create("Acme", "Coolsingel", "40", "3011 AD", "Rotterdam")', 'Valid.Company()'),
 ('Company.Create(blank, "Coolsingel", "40", "3011 AD", "Rotterdam")', 'Valid.Company(name: blank)'),
 ('Company.Create("Acme", blank, "40", "3011 AD", "Rotterdam")', 'Valid.Company(street: blank)'),
 ('Company.Create("Acme", "Coolsingel", blank, "3011 AD", "Rotterdam")', 'Valid.Company(houseNumber: blank)'),
 ('Company.Create("Acme", "Coolsingel", "40", blank, "Rotterdam")', 'Valid.Company(postalCode: blank)'),
 ('Company.Create("Acme", "Coolsingel", "40", "3011 AD", blank)', 'Valid.Company(city: blank)'),
 ('company.Update("Acme Holding", "Damrak", "1", "1012 LG", " ")', 'company.UpdateWith(city: " ")'),
]
import glob
for p in glob.glob('Vacancies/*.cs')+glob.glob('Companies/*.cs'):
    s=o=open(p).read()
    for a,b in R: s=s.replace(a,b)
    if s!=o: open(p,'w').write(s); print('edited',p)
EOF
grep -n 'Vacancy.Create(\|Company.Create(\|\.Update(' -r Vacancies Companies
```

**Output**

```
18:        global::VacancyOverview.Domain.Companies.Company.Create(name, street, houseNumber, postalCode, city);
35:        global::VacancyOverview.Domain.Vacancies.Vacancy.Create(title, description, companyId, isActive);
edited Vacancies/VacancyTests.cs
edited Vacancies/LinkVacancyToCompanyTests.cs
edited Vacancies/ActiveVacancyTests.cs
edited Vacancies/UpdateVacancyTests.cs
edited Companies/CompanyTests.cs
Vacancies/VacancyTests.cs:48:    private static Vacancy CreateWith(string field, string value) => Vacancy.Create(
Companies/CompanyTests.cs:20:        var company = Company.Create("  Acme ", " Coolsingel ", " 40 ", " 3011 AD ", " Rotterdam\t");
Companies/CompanyTests.cs:81:    private static Company CreateWith(string field, string value) => Company.Create(
Companies/CompanyTests.cs:134:        company.Update(" Acme Holding ", " Damrak ", " 1 ", " 1012 LG ", " Amsterdam ");
Companies/CompanyTests.cs:147:            () => company.Update(" ", null, new string('x', 11), "", new string('x', 101)));
Companies/CompanyTests.cs:170:            () => Company.Create(" ", null, new string('x', 11), "", new string('x', 101)));
Vacancies/UpdateVacancyTests.cs:63:        vacancy.Update(
Vacancies/UpdateVacancyTests.cs:77:        var exception = Assert.Throws<DomainValidationException>(() => ExistingVacancy().Update(
[This command modified 1 file you've previously read: Valid.cs. Call Read before editing.]
```

</details>

<details><summary>Tool · Rewrite field-switch helpers and run domain tests</summary>

**Command**

```bash
python3 - <<'EOF'
p='Vacancies/VacancyTests.cs'; s=open(p).read()
s=s.replace('''    private static Vacancy CreateWith(string field, string value) => Vacancy.Create(
        field == "title" ? value : "Backend developer",
        field == "description" ? value : "Builds the API.", companyId: null, isActive: false);''',
'''    private static Vacancy CreateWith(string field, string value) =>
        field == "title" ? Valid.Vacancy(title: value) : Valid.Vacancy(description: value);''')
open(p,'w').write(s)
p='Vacancies/UpdateVacancyTests.cs'; s=open(p).read()
s=s.replace('''        vacancy.Update(
            field == "title" ? value : "Frontend developer",
            field == "description" ? value : "Builds the user interface.", companyId: null, isActive: false);''',
'''        UpdateWith(vacancy, field, value);''')
s=s.replace('''        var exception = Assert.Throws<DomainValidationException>(() => ExistingVacancy().Update(
            field == "title" ? tooLong : "Frontend developer",
            field == "description" ? tooLong : "Builds the user interface.", companyId: null, isActive: false));''',
'''        var exception = Assert.Throws<DomainValidationException>(() => UpdateWith(ExistingVacancy(), field, tooLong));''')
s=s.replace('''    [Fact]
    public void Every_failed_field_is_reported_together()''','''    private static void UpdateWith(Vacancy vacancy, string field, string value)
    {
        if (field == "title")
        {
            vacancy.UpdateWith(title: value);
        }
        else
        {
            vacancy.UpdateWith(description: value);
        }
    }

    [Fact]
    public void Every_failed_field_is_reported_together()''')
open(p,'w').write(s)
p='Companies/CompanyTests.cs'; s=open(p).read()
s=s.replace('''    private static Company CreateWith(string field, string value) => Company.Create(
        field == "name" ? value : "Acme",
        field == "address.street" ? value : "Coolsingel",
        field == "address.houseNumber" ? value : "40",
        field == "address.postalCode" ? value : "3011 AD",
        field == "address.city" ? value : "Rotterdam");''','''    private static Company CreateWith(string field, string value) => field switch
    {
        "name" => Valid.Company(name: value),
        "address.street" => Valid.Company(street: value),
        "address.houseNumber" => Valid.Company(houseNumber: value),
        "address.postalCode" => Valid.Company(postalCode: value),
        "address.city" => Valid.Company(city: value),
        _ => throw new ArgumentOutOfRangeException(nameof(field), field, null),
    };''')
open(p,'w').write(s)
EOF
grep -n 'Vacancy.Create(\|Company.Create(\|\.Update(' -r Vacancies Companies; cd .. && dotnet test VacancyOverview.Domain.Tests --nologo 2>&1 | tail -3
```

**Output**

```
Companies/CompanyTests.cs:20:        var company = Company.Create("  Acme ", " Coolsingel ", " 40 ", " 3011 AD ", " Rotterdam\t");
Companies/CompanyTests.cs:137:        company.Update(" Acme Holding ", " Damrak ", " 1 ", " 1012 LG ", " Amsterdam ");
Companies/CompanyTests.cs:150:            () => company.Update(" ", null, new string('x', 11), "", new string('x', 101)));
Companies/CompanyTests.cs:173:            () => Company.Create(" ", null, new string('x', 11), "", new string('x', 101)));
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    96, Skipped:     0, Total:    96, Duration: 37 ms - VacancyOverview.Domain.Tests.dll (net10.0)
```

</details>

<details><summary>Tool · List every inline Company and Vacancy request body in API tests</summary>

**Command**

```bash
cd ~/Developer/vacature_overview/src_ai_agentic/tests/VacancyOverview.Api.Tests && python3 - <<'EOF'
import re,glob
for p in sorted(glob.glob('**/*.cs',recursive=True)):
    if '/obj/' in p or p.startswith('obj'): continue
    s=open(p).read()
    for m in re.finditer(r'(\w+Async\([^\n]*?, )?new(\s*\{[^{}]*?(\{[^{}]*\}[^{}]*?)?\})', s):
        txt=m.group(0)
        if 'title' in txt or 'name' in txt:
            line=s[:m.start()].count('\n')+1
            print(f'--- {p}:{line}\n{" ".join(txt.split())}')
EOF
```

**Output**

```
--- Companies/CreateAndRetrieveCompanyTests.cs:19
new { name = "Acme", address = new { street = "Coolsingel", houseNumber = "40", postalCode = "3011 AD", city = "Rotterdam" }, }
--- Companies/CreateAndRetrieveCompanyTests.cs:77
PostAsJsonAsync("/companies", new { name = " Acme ", address = new { street = " Coolsingel", houseNumber = "40 ", postalCode = " 3011 AD ", city = "\tRotterdam" }, }
--- Companies/CreateAndRetrieveCompanyTests.cs:95
PostAsJsonAsync("/companies", new { name = " ", address = new { street = "", houseNumber = new string('9', 11), postalCode = (string?)null, city = "Rotterdam" }, }
--- Companies/CreateAndRetrieveCompanyTests.cs:150
new { name = field == "name" ? value : "Acme", address = new { street = field == "address.street" ? value : "Coolsingel", houseNumber = field == "address.houseNumber" ? value : "40", postalCode = field == "address.postalCode" ? value : "3011 AD", city = field == "address.city" ? value : "Rotterdam", }, }
--- Companies/DeleteCompanyTests.cs:55
PostAsJsonAsync("/companies", new { name, address = new { street = "Coolsingel", houseNumber = "40", postalCode = "3011 AD", city = "Rotterdam" }, }
--- Companies/ListCompaniesTests.cs:79
PostAsJsonAsync("/companies", new { name, address = new { street, houseNumber, postalCode, city }, }
--- Companies/UpdateCompanyTests.cs:24
PutAsJsonAsync($"/companies/{id}", new { name = " Acme Holding ", address = new { street = "Damrak", houseNumber = "1", postalCode = "1012 LG", city = "Amsterdam " }, }
--- Companies/UpdateCompanyTests.cs:46
PutAsJsonAsync($"/companies/{id}", new { name = new string('x', 201), address = new { street = " ", houseNumber = "40", postalCode = (string?)null, city = new string('x', 101) }, }
--- Companies/UpdateCompanyTests.cs:64
PutAsJsonAsync($"/companies/{id}", new { name = "Acme Holding" }
--- Companies/UpdateCompanyTests.cs:77
PutAsJsonAsync($"/companies/{id}", new { name = "Acme Holding", address = new { street = "Damrak", houseNumber = "1", postalCode = "1012 LG", city = "" }, }
--- Companies/UpdateCompanyTests.cs:95
PutAsJsonAsync($"/companies/{Guid.NewGuid()}", new { name = "Acme", address = new { street = "Coolsingel", houseNumber = "40", postalCode = "3011 AD", city = "Rotterdam" }, }
--- Companies/UpdateCompanyTests.cs:116
PostAsJsonAsync("/companies", new { name = "Acme", address = new { street = "Coolsingel", houseNumber = "40", postalCode = "3011 AD", city = "Rotterdam" }, }
--- PersistenceTests.cs:29
PostAsJsonAsync("/companies", new { name = "Acme", address = new { street = "Coolsingel", houseNumber = "40", postalCode = "3011 AD", city = "Rotterdam" }, }
--- Vacancies/CreateAndRetrieveVacancyTests.cs:19
new { title = "Backend developer", description = "Builds and maintains the vacancy API.", isActive = false, }
--- Vacancies/CreateAndRetrieveVacancyTests.cs:70
PostAsJsonAsync("/vacancies", new { title = " Backend developer ", description = "\tBuilds and maintains the vacancy API.\n", isActive = false, }
--- Vacancies/CreateAndRet
… (4586 more characters)
```

</details>

<details><summary>Tool · Add Requests builder and convert complete inline bodies to it</summary>

**Command**

```bash
cat > Requests.cs <<'EOF'
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace VacancyOverview.Api.Tests;

/// <summary>
/// Valid request bodies. A test passes only the fields it is about and every other field gets a valid value,
/// so a new required field is added here once instead of in every test.
/// </summary>
internal static class Requests
{
    public static object Company(
        string? name = "Acme",
        string? street = "Coolsingel",
        string? houseNumber = "40",
        string? postalCode = "3011 AD",
        string? city = "Rotterdam") =>
        new { name, address = new { street, houseNumber, postalCode, city } };

    public static object Vacancy(
        string? title = "Backend developer",
        string? description = "Builds the vacancy API.",
        Guid? companyId = null,
        bool isActive = false) =>
        new { title, description, companyId, isActive };

    /// <summary>POSTs <paramref name="request"/>, requires a <c>201</c> and returns the new id.</summary>
    public static async Task<Guid> PostCreatedAsync(this HttpClient client, string path, object request)
    {
        var response = await client.PostAsJsonAsync(path, request);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
    }
}
EOF
python3 - <<'EOF'
import re,glob
SKIP={('Vacancies/LinkVacancyToCompanyTests.cs',22),('Vacancies/LinkVacancyToCompanyTests.cs',155)}
VD={'title':'"Backend developer"','description':'"Builds the vacancy API."','companyId':'null','isActive':'false'}
CD={'name':'"Acme"','street':'"Coolsingel"','houseNumber':'"40"','postalCode':'"3011 AD"','city':'"Rotterdam"'}
def split_top(s):
    out=[];d=0;cur='';q=False
    i=0
    while i<len(s):
        c=s[i]
        if c=='"' and (i==0 or s[i-1]!='\\'): q=not q
        if not q:
            if c in '({[': d+=1
            if c in ')}]': d-=1
            if c==',' and d==0:
                out.append(cur.strip()); cur=''; i+=1; continue
        cur+=c; i+=1
    if cur.strip(): out.append(cur.strip())
    return out
def fields(body):
    r={}
    for part in split_top(body):
        if '=' in part and not part.startswith('field'):
            k,v=part.split('=',1); r[k.strip()]=v.strip()
        else: r[part.strip()]=part.strip()
    return r
pat=re.compile(r'new\s*\{((?:[^{}]|\{[^{}]*\})*?)\}')
for p in sorted(glob.glob('**/*.cs',recursive=True)):
    if p.startswith('obj') or p=='Requests.cs': continue
    s=open(p).read(); out=''; last=0; changed=False
    for m in pat.finditer(s):
        line=s[:m.start()].count('\n')+1
        body=m.group(1)
        if (p,line) in SKIP or '==' in body: continue
        f=fields(body)
        call=None
        if set(f)=={'title','description','isActive'} or set(f)=={'title','description','companyId','isActive'}:
            if f.get('companyId')=='(Guid?)null': f['companyId']='null'
            args=[f'{k}: {f[k]}' for k in ['title','description','companyId','isActive'] if k in f and f[k]!=VD[k]]
            call='Requests.Vacancy('+', '.join(args)+')'
        elif set(f)=={'name','address'}:
            am=re.match(r'new\s*\{(.*)\}$',f['address'],re.S)
            if not am: continue
            a=fields(am.group(1)); a['name']=f['name']
            if set(a)!={'name','street','houseNumber','postalCode','city'}: continue
            args=[f'{k}: {a[k]}' for k in ['name','street','houseNumber','postalCode','city'] if a[k]!=CD[k]]
            call='Requests.Company('+', '.join(args)+')'
        if call:
            out+=s[last:m.start()]+call; last=m.end(); changed=True
            print(f'{p}:{line}: {call}')
    if changed:
        open(p,'w').write(out+s[last:])
EOF
```

**Output**

```
Companies/CreateAndRetrieveCompanyTests.cs:19: Requests.Company()
Companies/CreateAndRetrieveCompanyTests.cs:77: Requests.Company(name: "  Acme ", street: " Coolsingel", houseNumber: "40 ", postalCode: " 3011 AD ", city: "\tRotterdam")
Companies/CreateAndRetrieveCompanyTests.cs:95: Requests.Company(name: "   ", street: "", houseNumber: new string('9', 11), postalCode: (string?)null)
Companies/DeleteCompanyTests.cs:55: Requests.Company(name: name)
Companies/ListCompaniesTests.cs:79: Requests.Company(name: name, street: street, houseNumber: houseNumber, postalCode: postalCode, city: city)
Companies/UpdateCompanyTests.cs:24: Requests.Company(name: " Acme Holding ", street: "Damrak", houseNumber: "1", postalCode: "1012 LG", city: "Amsterdam ")
Companies/UpdateCompanyTests.cs:46: Requests.Company(name: new string('x', 201), street: " ", postalCode: (string?)null, city: new string('x', 101))
Companies/UpdateCompanyTests.cs:77: Requests.Company(name: "Acme Holding", street: "Damrak", houseNumber: "1", postalCode: "1012 LG", city: "")
Companies/UpdateCompanyTests.cs:95: Requests.Company()
Companies/UpdateCompanyTests.cs:116: Requests.Company()
PersistenceTests.cs:29: Requests.Company()
Vacancies/CreateAndRetrieveVacancyTests.cs:19: Requests.Vacancy(description: "Builds and maintains the vacancy API.")
Vacancies/CreateAndRetrieveVacancyTests.cs:70: Requests.Vacancy(title: "  Backend developer ", description: "\tBuilds and maintains the vacancy API.\n")
Vacancies/CreateAndRetrieveVacancyTests.cs:85: Requests.Vacancy(title: "   ", description: new string('x', 4001))
Vacancies/CreateAndRetrieveVacancyTests.cs:112: Requests.Vacancy(title: $"  {new string('t', titleLength)}  ", description: $"  {new string('d', descriptionLength)}  ")
Vacancies/LinkVacancyToCompanyTests.cs:48: Requests.Vacancy(companyId: acme)
Vacancies/LinkVacancyToCompanyTests.cs:82: Requests.Vacancy(companyId: Guid.NewGuid())
Vacancies/LinkVacancyToCompanyTests.cs:100: Requests.Vacancy(title: " ", companyId: Guid.NewGuid())
Vacancies/LinkVacancyToCompanyTests.cs:172: Requests.Vacancy(title: "Frontend developer", description: "Builds the backoffice screens.", companyId: Guid.NewGuid())
Vacancies/LinkVacancyToCompanyTests.cs:243: Requests.Vacancy(companyId: companyId)
Vacancies/LinkVacancyToCompanyTests.cs:273: Requests.Vacancy(title: title, description: $"Works as {title}.", companyId: companyId)
Vacancies/LinkVacancyToCompanyTests.cs:286: Requests.Company(name: name)
Vacancies/ListUpdateAndDeleteVacancyTests.cs:70: Requests.Vacancy(title: "  Frontend developer ", description: "\tBuilds the backoffice screens.\n")
Vacancies/ListUpdateAndDeleteVacancyTests.cs:89: Requests.Vacancy(title: new string('x', 201), description: "   ")
Vacancies/ListUpdateAndDeleteVacancyTests.cs:118: Requests.Vacancy(title: "Frontend developer", description: "Builds the backoffice screens.")
Vacancies/ListUpdateAndDeleteVacancyTests.cs:183: Requests.Vacancy(title: title, description: description)
Vacancies/MarkVacan
… (921 more characters)
```

</details>

**Claude** · 10:00

Item 1 is mostly in place: tests now build their requests with shared helpers. Now I'm converting the last helpers and running the tests.

<details><summary>Tool · Show conditional helpers and per-class create helpers</summary>

**Command**

```bash
sed -n 145,170p Companies/CreateAndRetrieveCompanyTests.cs; sed -n 120,135p Vacancies/CreateAndRetrieveVacancyTests.cs; grep -n -A8 "private async Task<Guid> Create" -r . --include='*.cs' | grep -v /obj/ | head -80
```

**Output**

```
            postalCode = field == "address.postalCode" ? value : "3011 AD",
            city = field == "address.city" ? value : "Rotterdam",
        },
    };

    private static async Task<string[]> ErrorKeysOf(HttpResponseMessage response)
    {
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(400, body.GetProperty("status").GetInt32());
        return body.GetProperty("errors").EnumerateObject().Select(error => error.Name).Order().ToArray();
    }
}
    }

    private static async Task<string[]> ErrorKeysOf(HttpResponseMessage response)
    {
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(400, body.GetProperty("status").GetInt32());
        return body.GetProperty("errors").EnumerateObject().Select(error => error.Name).Order().ToArray();
    }
}
VisitorPage/VisitorPageTests.cs:243:    private async Task<Guid> CreateVacancy(string title, string description, Guid? companyId, bool isActive)
VisitorPage/VisitorPageTests.cs-244-    {
VisitorPage/VisitorPageTests.cs-245-        var response = await _client.PostAsJsonAsync("/vacancies", Requests.Vacancy(title: title, description: description, companyId: companyId, isActive: isActive));
VisitorPage/VisitorPageTests.cs-246-        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
VisitorPage/VisitorPageTests.cs-247-        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
VisitorPage/VisitorPageTests.cs-248-    }
VisitorPage/VisitorPageTests.cs-249-
VisitorPage/VisitorPageTests.cs:250:    private async Task<Guid> CreateCompany(
VisitorPage/VisitorPageTests.cs-251-        string name,
VisitorPage/VisitorPageTests.cs-252-        string street = "Coolsingel",
VisitorPage/VisitorPageTests.cs-253-        string houseNumber = "40",
VisitorPage/VisitorPageTests.cs-254-        string postalCode = "3011 AD",
VisitorPage/VisitorPageTests.cs-255-        string city = "Rotterdam")
VisitorPage/VisitorPageTests.cs-256-    {
VisitorPage/VisitorPageTests.cs-257-        var response = await _client.PostAsJsonAsync("/companies", Requests.Company(name: name, street: street, houseNumber: houseNumber, postalCode: postalCode, city: city));
VisitorPage/VisitorPageTests.cs-258-        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
Companies/ListCompaniesTests.cs:77:    private async Task<Guid> CreateCompany(string name, string street, string houseNumber, string postalCode, string city)
Companies/ListCompaniesTests.cs-78-    {
Companies/ListCompaniesTests.cs-79-        var response = await _client.PostAsJsonAsync("/companies", Requests.Company(name: name, street: street, houseNumber: houseNumber, postalCode: postalCode, city: city));
Companies/ListCompaniesTests.cs-80-        response.EnsureSuccessStatusCode();
Companies/ListCompaniesTests.cs-81-        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
Companies/ListCompan
… (4812 more characters)
```

</details>

<details><summary>Tool · Collapse per-class create helpers, convert conditional bodies, run API tests</summary>

**Command**

```bash
python3 - <<'EOF'
import re,glob
pat=re.compile(r'private async Task<Guid> (Create\w+\([^)]*\))\n    \{\n        var response = await _client\.PostAsJsonAsync\(("[^"]+"), (Requests\.\w+\(.*?\))\);\n        (?:Assert\.Equal\(HttpStatusCode\.Created, response\.StatusCode\)|response\.EnsureSuccessStatusCode\(\));\n        return \(await response\.Content\.ReadFromJsonAsync<JsonElement>\(\)\)\.GetProperty\("id"\)\.GetGuid\(\);\n    \}', re.S)
for p in glob.glob('**/*.cs',recursive=True):
    if p.startswith('obj'): continue
    s=open(p).read()
    n=pat.sub(lambda m: f'private Task<Guid> {m.group(1)} =>\n        _client.PostCreatedAsync({m.group(2)}, {m.group(3)});', s)
    if n!=s: open(p,'w').write(n); print(p, len(pat.findall(s)))
# conditional helpers
p='Companies/CreateAndRetrieveCompanyTests.cs'; s=open(p).read()
m=re.search(r'    private static object CompanyWith\(string field, string value\) => new\n    \{.*?\n    \};\n', s, re.S)
s=s[:m.start()]+'''    private static object CompanyWith(string field, string value) => field switch
    {
        "name" => Requests.Company(name: value),
        "address.street" => Requests.Company(street: value),
        "address.houseNumber" => Requests.Company(houseNumber: value),
        "address.postalCode" => Requests.Company(postalCode: value),
        "address.city" => Requests.Company(city: value),
        _ => throw new ArgumentOutOfRangeException(nameof(field), field, null),
    };
'''+s[m.end():]
open(p,'w').write(s)
p='Vacancies/CreateAndRetrieveVacancyTests.cs'; s=open(p).read()
m=re.search(r'new\n        \{\n            title = field == "title".*?\n        \}\);', s, re.S)
s=s[:m.start()]+'''field == "title"
            ? Requests.Vacancy(title: tooLong)
            : Requests.Vacancy(description: tooLong));'''+s[m.end():]
open(p,'w').write(s)
EOF
sed -n '/A_field_one_over_its_maximum_length_is_rejected/,/^    }/p' Vacancies/CreateAndRetrieveVacancyTests.cs; cd .. && dotnet test VacancyOverview.Api.Tests --nologo 2>&1 | grep -E "error|Passed!|Failed" | head
```

**Output**

```
VisitorPage/VisitorPageTests.cs 2
Companies/UpdateCompanyTests.cs 1
Companies/DeleteCompanyTests.cs 1
Companies/ListCompaniesTests.cs 1
Vacancies/ListUpdateAndDeleteVacancyTests.cs 1
Vacancies/LinkVacancyToCompanyTests.cs 2
Vacancies/MarkVacancyActiveTests.cs 2
    public async Task A_field_one_over_its_maximum_length_is_rejected(string field, int length)
    {
        var tooLong = new string('x', length);
        var response = await _client.PostAsJsonAsync("/vacancies", field == "title"
            ? Requests.Vacancy(title: tooLong)
            : Requests.Vacancy(description: tooLong));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal([field], await ErrorKeysOf(response));
    }
Passed!  - Failed:     0, Passed:   111, Skipped:     0, Total:   111, Duration: 5 s - VacancyOverview.Api.Tests.dll (net10.0)
```

</details>

<details><summary>Tool · Document the builders, run full checks and commit item 1</summary>

**Command**

```bash
cd ~/Developer/vacature_overview/src_ai_agentic && python3 - <<'EOF'
p='docs/agents/development.md'; s=open(p).read()
old="Pass a connection string to `ApiFactory` for a file database (used to prove data survives a restart).\n"
assert old in s
s=s.replace(old, old+"\nBuild request bodies with `Requests` (API tests) and Companies and Vacancies with `Valid` (domain tests). A test passes only the fields it is about, so a new required field is added in the builder once. Spell a body out by hand only when the test is about its shape, such as an omitted or malformed field.\n")
open(p,'w').write(s)
EOF
./scripts/check.sh 2>&1 | tail -3 && cd .. && git add -A src_ai_agentic && git commit -q -F - <<'EOF'
Build test requests, Companies and Vacancies with shared builders

A test now passes only the fields it is about, so the next required
field is added in one builder instead of in every test (Story 2 retro).

Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
EOF
git log --oneline -1; git show --stat HEAD | tail -2
```

**Output**

```
Passed!  - Failed:     0, Passed:   111, Skipped:     0, Total:   111, Duration: 5 s - VacancyOverview.Api.Tests.dll (net10.0)
No changes have been made to the model since the last migration.
All checks passed.
67ad3fc Build test requests, Companies and Vacancies with shared builders
 .../tests/VacancyOverview.Domain.Tests/Valid.cs    | 45 +++++++++++++++
 18 files changed, 213 insertions(+), 328 deletions(-)
Shell cwd was reset to ~/Developer/vacature_overview/src_ai_agentic
```

</details>

**Claude** · 10:01

Item 1 is committed. Now item 2, the code-review skill.

<details><summary>Tool · Locate the code-review skill and check if it is versioned</summary>

**Command**

```bash
ls -la ~/.claude/skills/code-review/; cd ~/.claude/skills && git -C code-review rev-parse --show-toplevel 2>/dev/null; readlink code-review
```

**Output**

```
total 16
drwxr-xr-x@  4 anandsie  staff   128 Oct 26 09:46 .
drwxr-xr-x@ 29 anandsie  staff   928 Oct 26 09:46 ..
-rw-r--r--@  1 anandsie  staff  6670 Oct 26 09:46 SKILL.md
drwxr-xr-x@  3 anandsie  staff    96 Oct 26 09:46 agents
../../.agents/skills/code-review
Shell cwd was reset to ~/Developer/vacature_overview/src_ai_agentic
```

</details>

<details><summary>Tool · Check whether the skill is an installed, updatable package</summary>

**Command**

```bash
ls -la ~/.agents ~/.agents/skills | head -20; git -C ~/.agents/skills/code-review rev-parse --show-toplevel 2>&1 | head -1; ls ~/.agents/skills/code-review/agents; grep -rl "code-review" ~/.agents/*.json ~/.agents/*lock* 2>/dev/null | head
```

**Output**

```
~/.agents:
total 32
drwxr-xr-x@  4 anandsie  staff    128 Oct 26 09:46 .
drwxr-x---+ 57 anandsie  staff   1824 Dec  8 09:58 ..
-rw-r--r--@  1 anandsie  staff  12554 Oct 26 09:46 .skill-lock.json
drwxr-xr-x@ 29 anandsie  staff    928 Oct 26 09:46 skills

~/.agents/skills:
total 0
drwxr-xr-x@ 29 anandsie  staff  928 Oct 26 09:46 .
drwxr-xr-x@  4 anandsie  staff  128 Oct 26 09:46 ..
drwxr-xr-x@  5 anandsie  staff  160 Oct 26 09:46 ask-matt
drwxr-xr-x@  4 anandsie  staff  128 Oct 26 09:46 code-review
drwxr-xr-x@  6 anandsie  staff  192 Oct 26 09:46 codebase-design
drwxr-xr-x@  5 anandsie  staff  160 Oct 26 09:46 diagnosing-bugs
drwxr-xr-x@  6 anandsie  staff  192 Oct 26 09:46 domain-modeling
drwxr-xr-x@  4 anandsie  staff  128 Oct 26 09:46 grill-me
drwxr-xr-x@  4 anandsie  staff  128 Oct 26 09:46 grill-with-docs
drwxr-xr-x@  4 anandsie  staff  128 Oct 26 09:46 grilling
drwxr-xr-x@  4 anandsie  staff  128 Oct 26 09:46 handoff
fatal: not a git repository (or any of the parent directories): .git
openai.yaml
(eval):1: no matches found: ~/.agents/*.json
```

</details>

<details><summary>Tool · Read the skill's lock entry and the parts to edit</summary>

**Command**

```bash
python3 -c "
import json;d=json.load(open('~/.agents/.skill-lock.json'));e=d.get('skills',d);print(json.dumps(e.get('code-review'),indent=1) if isinstance(e,dict) else list(d)[:5])"; cat ~/.agents/skills/code-review/SKILL.md | sed -n 1,12p; grep -n "Brief\|brief\|Under 400\|### 2\|### 4\|### 5\|summary" ~/.agents/skills/code-review/SKILL.md
```

**Output**

```
{
 "source": "mattpocock/skills",
 "sourceType": "github",
 "sourceUrl": "https://github.com/mattpocock/skills.git",
 "skillPath": "skills/engineering/code-review/SKILL.md",
 "skillFolderHash": "fee7bb5fdddc069d58cbea09b2c36b5a859eac05",
 "pluginName": "mattpocock-skills",
 "installedAt": "2026-10-26T08:46:32.139Z",
 "updatedAt": "2026-10-26T08:46:32.139Z"
}
---
name: code-review
description: "Review the changes since a fixed point (commit, branch, tag, or merge-base) along two axes: Standards (does the code follow this repo's documented coding standards?) and Spec (does the code match what the originating issue/spec asked for?). Runs both reviews in parallel sub-agents and reports them side by side. Use when the user wants to review a branch, a PR, work-in-progress changes, or asks to \"review since X\"."
---

Two-axis review of the diff between `HEAD` and a fixed point the user supplies:

- **Standards**: does the code conform to this repo's documented coding standards?
- **Spec**: does the code faithfully implement the originating issue / spec?

Both axes run as **parallel sub-agents** so they don't pollute each other's context, then this skill aggregates their findings.

25:### 2. Identify the spec source
58:### 4. Spawn both sub-agents in parallel
66:- The brief: "Report, per file/hunk where relevant, (a) every place the diff violates a documented standard: cite the standard (file + the rule); and (b) any baseline smell you spot: name it and quote the hunk. Distinguish hard violations from judgement calls: documented-standard breaches can be hard, but baseline smells are always judgement calls, and a documented repo standard overrides the baseline. Skip anything tooling enforces. Under 400 words."
72:- The brief: "Report: (a) requirements the spec asked for that are missing or partial; (b) behaviour in the diff that wasn't asked for (scope creep); (c) requirements that look implemented but where the implementation looks wrong. Quote the spec line for each finding. Under 400 words."
76:### 5. Aggregate
80:End with a one-line summary: total findings per axis, and the worst issue _within each axis_ (if any). Don't pick a single winner across axes: that's the reranking the separation exists to prevent.
```

</details>

<details><summary>Tool · Read the skill's steps 2–5</summary>

**Command**

```bash
sed -n 25,82p ~/.agents/skills/code-review/SKILL.md
```

**Output**

```
### 2. Identify the spec source

Look for the originating spec, in this order:

1. Issue references in the commit messages (`#123`, `Closes #45`, GitLab `!67`, etc.), fetched via the workflow in the tracker doc.
2. A path the user passed as an argument.
3. A spec file under `docs/`, `specs/`, or `.scratch/` matching the branch name or feature.
4. If nothing is found, ask the user where the spec is. If they say there isn't one, the **Spec** sub-agent will skip and report "no spec available".

### 3. Identify the standards sources

Search the repo for every file that documents how code should be written. When `CODING_STANDARDS.md` or `CONTRIBUTING.md` exists, it must be on the list.

On top of whatever the repo documents, the Standards axis always carries the **smell baseline** below: a fixed set of Fowler code smells (_Refactoring_, ch.3) that applies even when a repo documents nothing. Two rules bind it:

- **The repo overrides.** A documented repo standard always wins; where it endorses something the baseline would flag, suppress the smell.
- **Always a judgement call.** Each smell is a labelled heuristic ("possible Feature Envy"), never a hard violation. Like any standard here, skip anything tooling already enforces.

Each smell reads *what it is* → *how to fix*; match it against the diff:

- **Mysterious Name**: a function, variable, or type whose name doesn't reveal what it does or holds. → rename it; if no honest name comes, the design's murky.
- **Duplicated Code**: the same logic shape appears in more than one hunk or file in the change. → extract the shared shape, call it from both.
- **Feature Envy**: a method that reaches into another object's data more than its own. → move the method onto the data it envies.
- **Data Clumps**: the same few fields or params keep travelling together (a type wanting to be born). → bundle them into one type, pass that.
- **Primitive Obsession**: a primitive or string standing in for a domain concept that deserves its own type. → give the concept its own small type.
- **Repeated Switches**: the same `switch`/`if`-cascade on the same type recurs across the change. → replace with polymorphism, or one map both sites share.
- **Shotgun Surgery**: one logical change forces scattered edits across many files in the diff. → gather what changes together into one module.
- **Divergent Change**: one file or module is edited for several unrelated reasons. → split so each module changes for one reason.
- **Speculative Generality**: abstraction, parameters, or hooks added for needs the spec doesn't have. → delete it; inline back until a real need shows.
- **Message Chains**: long `a.b().c().d()` navigation the caller shouldn't depend on. → hide the walk behind one method on the first object.
- **Middle Man**: a class or function that mostly just delegates onward. → cut it, call the real target direct.
- **Refused Bequest**: a subclass or implementer that ignores or overrides most of what it inherits. → drop the inheritan
… (1794 more characters)
```

</details>

<details><summary>Tool · Back up and edit the code-review skill for severity and settled findings</summary>

**Command**

```bash
cp ~/.agents/skills/code-review/SKILL.md /private/tmp/claude-501/s/952323608594/scratchpad/code-review-SKILL.md.bak && python3 - <<'EOF'
p='~/.agents/skills/code-review/SKILL.md'; s=open(p).read()
def rep(a,b):
    global s
    assert s.count(a)==1, a[:60]
    s=s.replace(a,b)
rep('''4. If nothing is found, ask the user where the spec is. If they say there isn't one, the **Spec** sub-agent will skip and report "no spec available".
''','''4. If nothing is found, ask the user where the spec is. If they say there isn't one, the **Spec** sub-agent will skip and report "no spec available".

Then collect the **settled** findings: the spec's `## Review decisions` section, if it has one. Each line there is a finding an earlier review raised that was deliberately left as it is, with the reason.
''')
rep('''**Standards sub-agent prompt** should include:

- The full diff command and commit list.''','''Rate every finding with one **severity**, defined the same way in both briefs:

- **high**: a real defect, or a breach that blocks merge.
- **medium**: worth fixing before merge: a documented-standard breach, a spec requirement missed or wrongly met, or a smell with a concrete maintenance cost.
- **low**: cosmetic or debatable.

**Standards sub-agent prompt** should include:

- The full diff command and commit list.
- The settled findings, marked "settled: don't re-raise".''')
rep('''a documented repo standard overrides the baseline. Skip anything tooling enforces. Under 400 words."''','''a documented repo standard overrides the baseline. Skip anything tooling enforces. Rate every finding high, medium or low (definitions above, pasted in). Under 400 words."''')
rep('''- The path or fetched contents of the spec.
- The brief:''','''- The path or fetched contents of the spec.
- The settled findings, marked "settled: don't re-raise".
- The brief:''')
rep('''Quote the spec line for each finding. Under 400 words."''','''Quote the spec line for each finding. Rate every finding high, medium or low (definitions above, pasted in). Under 400 words."''')
rep('''End with a one-line summary: total findings per axis, and the worst issue _within each axis_ (if any). Don't pick a single winner across axes: that's the reranking the separation exists to prevent.
''','''End with a one-line summary: findings per axis counted by severity, and the worst issue _within each axis_ (if any). Don't pick a single winner across axes: that's the reranking the separation exists to prevent.

When a finding is left unfixed on purpose, append it to the spec's `## Review decisions` section (create the section under the spec's Comments if missing): one line per finding, with the reason, so the next review treats it as **settled**.
''')
open(p,'w').write(s)
EOF
diff /private/tmp/claude-501/s/952323608594/scratchpad/code-review-SKILL.md.bak ~/.agents/skills/code-review/SKILL.md | head -60
```

**Output**

```
33a34,35
> Then collect the **settled** findings: the spec's `## Review decisions` section, if it has one. Each line there is a finding an earlier review raised that was deliberately left as it is, with the reason.
> 
61a64,69
> Rate every finding with one **severity**, defined the same way in both briefs:
> 
> - **high**: a real defect, or a breach that blocks merge.
> - **medium**: worth fixing before merge: a documented-standard breach, a spec requirement missed or wrongly met, or a smell with a concrete maintenance cost.
> - **low**: cosmetic or debatable.
> 
64a73
> - The settled findings, marked "settled: don't re-raise".
66c75
< - The brief: "Report, per file/hunk where relevant, (a) every place the diff violates a documented standard: cite the standard (file + the rule); and (b) any baseline smell you spot: name it and quote the hunk. Distinguish hard violations from judgement calls: documented-standard breaches can be hard, but baseline smells are always judgement calls, and a documented repo standard overrides the baseline. Skip anything tooling enforces. Under 400 words."
---
> - The brief: "Report, per file/hunk where relevant, (a) every place the diff violates a documented standard: cite the standard (file + the rule); and (b) any baseline smell you spot: name it and quote the hunk. Distinguish hard violations from judgement calls: documented-standard breaches can be hard, but baseline smells are always judgement calls, and a documented repo standard overrides the baseline. Skip anything tooling enforces. Rate every finding high, medium or low (definitions above, pasted in). Under 400 words."
72c81,82
< - The brief: "Report: (a) requirements the spec asked for that are missing or partial; (b) behaviour in the diff that wasn't asked for (scope creep); (c) requirements that look implemented but where the implementation looks wrong. Quote the spec line for each finding. Under 400 words."
---
> - The settled findings, marked "settled: don't re-raise".
> - The brief: "Report: (a) requirements the spec asked for that are missing or partial; (b) behaviour in the diff that wasn't asked for (scope creep); (c) requirements that look implemented but where the implementation looks wrong. Quote the spec line for each finding. Rate every finding high, medium or low (definitions above, pasted in). Under 400 words."
80c90
< End with a one-line summary: total findings per axis, and the worst issue _within each axis_ (if any). Don't pick a single winner across axes: that's the reranking the separation exists to prevent.
---
> End with a one-line summary: findings per axis counted by severity, and the worst issue _within each axis_ (if any). Don't pick a single winner across axes: that's the reranking the separation exists to prevent.
81a92,93
> When a finding is left unfixed on purpose, append it to the spec's `## Review decisions` section (create the section under the spec's Comments if missing): one line per finding, with the reason, so the next rev
… (31 more characters)
```

</details>

<details><summary>Tool · Read test factory, persistence test, DbContext visibility and migration startup</summary>

**Command**

```bash
cat tests/VacancyOverview.Api.Tests/ApiFactory.cs tests/VacancyOverview.Api.Tests/PersistenceTests.cs; grep -n "class VacancyOverviewDbContext\|InternalsVisibleTo" -r src --include='*.cs' --include='*.csproj' | grep -v /obj/; ls src/VacancyOverview.Infrastructure/Persistence/Migrations/; grep -rn "Migrate" src --include='*.cs' | grep -v /obj/ | grep -v Migrations/
```

**Output**

```
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;

namespace VacancyOverview.Api.Tests;

/// <summary>
/// Hosts the real application over HTTP. By default it uses a fresh, uniquely named
/// in-memory SQLite database that lives as long as this factory; pass a connection
/// string to use something else (for example a file, to simulate a restart).
/// </summary>
public sealed class ApiFactory : WebApplicationFactory<Program>
{
    private readonly string _connectionString;
    private readonly string _environment;
    private readonly SqliteConnection? _keepAlive;

    public ApiFactory(string? connectionString = null, string environment = "Development")
    {
        _environment = environment;
        if (connectionString is null)
        {
            _connectionString = $"Data Source={Guid.NewGuid():N};Mode=Memory;Cache=Shared";
            // A shared in-memory database is dropped when its last connection closes.
            _keepAlive = new SqliteConnection(_connectionString);
            _keepAlive.Open();
        }
        else
        {
            _connectionString = connectionString;
        }
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(_environment);
        builder.UseSetting("ConnectionStrings:VacancyOverview", _connectionString);
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            _keepAlive?.Dispose();
        }
    }
}
using System.Net;
using System.Net.Http.Json;
using Microsoft.Data.Sqlite;

namespace VacancyOverview.Api.Tests;

public sealed class PersistenceTests : IDisposable
{
    private readonly string _databasePath =
        Path.Combine(Path.GetTempPath(), $"vacancy-overview-{Guid.NewGuid():N}.db");

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        foreach (var path in new[] { _databasePath, $"{_databasePath}-shm", $"{_databasePath}-wal" })
        {
            File.Delete(path);
        }
    }

    [Fact]
    public async Task A_created_company_is_still_retrievable_after_the_application_restarts()
    {
        var connectionString = $"Data Source={_databasePath}";
        Uri location;

        using (var firstRun = new ApiFactory(connectionString))
        {
            var created = await firstRun.CreateClient().PostAsJsonAsync("/companies", Requests.Company());
            Assert.Equal(HttpStatusCode.Created, created.StatusCode);
            location = created.Headers.Location!;
        }

        using var secondRun = new ApiFactory(connectionString);
        var response = await secondRun.CreateClient().GetAsync(location.PathAndQuery);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
src/VacancyOverview.Infrastructure/Persistence/VacancyOverviewDbContext.cs:7:public sealed class VacancyOverviewDbContext(DbContextOptions<VacancyOverviewDbContext>
… (929 more characters)
```

</details>

**Claude** · 10:01

Item 2 is done; the code-review skill now rates severity and skips settled findings. Now item 3: a helper that tests migrations which change data, plus a test for the Story 2 backfill.

<details><summary>Tool · Read table and column names from the migrations</summary>

**Command**

```bash
cd ~/Developer/vacature_overview/src_ai_agentic/src/VacancyOverview.Infrastructure/Persistence/Migrations && grep -n "CreateTable\|name: \"\|columns:\|AddColumn\|table:" 20261207203524_InitialCreate.cs 20261207204344_AddVacancies.cs 20261207205352_LinkVacanciesToCompanies.cs | grep -v "Designer" | head -40; sed -n '/Up(/,/^        }/p' 20261207215646_MarkVacanciesActive.cs
```

**Output**

```
20261207203524_InitialCreate.cs:14:            migrationBuilder.CreateTable(
20261207203524_InitialCreate.cs:15:                name: "Companies",
20261207203524_InitialCreate.cs:16:                columns: table => new
20261207203524_InitialCreate.cs:35:                name: "Companies");
20261207204344_AddVacancies.cs:14:            migrationBuilder.CreateTable(
20261207204344_AddVacancies.cs:15:                name: "Vacancies",
20261207204344_AddVacancies.cs:16:                columns: table => new
20261207204344_AddVacancies.cs:32:                name: "Vacancies");
20261207205352_LinkVacanciesToCompanies.cs:14:            migrationBuilder.AddColumn<Guid>(
20261207205352_LinkVacanciesToCompanies.cs:15:                name: "CompanyId",
20261207205352_LinkVacanciesToCompanies.cs:16:                table: "Vacancies",
20261207205352_LinkVacanciesToCompanies.cs:21:                name: "IX_Vacancies_CompanyId",
20261207205352_LinkVacanciesToCompanies.cs:22:                table: "Vacancies",
20261207205352_LinkVacanciesToCompanies.cs:26:                name: "FK_Vacancies_Companies_CompanyId",
20261207205352_LinkVacanciesToCompanies.cs:27:                table: "Vacancies",
20261207205352_LinkVacanciesToCompanies.cs:38:                name: "FK_Vacancies_Companies_CompanyId",
20261207205352_LinkVacanciesToCompanies.cs:39:                table: "Vacancies");
20261207205352_LinkVacanciesToCompanies.cs:42:                name: "IX_Vacancies_CompanyId",
20261207205352_LinkVacanciesToCompanies.cs:43:                table: "Vacancies");
20261207205352_LinkVacanciesToCompanies.cs:46:                name: "CompanyId",
20261207205352_LinkVacanciesToCompanies.cs:47:                table: "Vacancies");
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Vacancies",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            // Existing data follows the Active Vacancy rule: a Vacancy linked to a Company was a
            // current opening and stays public, an unlinked one cannot be active.
            migrationBuilder.Sql("UPDATE Vacancies SET IsActive = 1 WHERE CompanyId IS NOT NULL;");
        }
```

</details>

<details><summary>Tool · Read Companies and Vacancies column definitions</summary>

**Command**

```bash
sed -n 16,30p 20261207203524_InitialCreate.cs; sed -n 16,28p 20261207204344_AddVacancies.cs
```

**Output**

```
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    City = table.Column<string>(type: "TEXT", nullable: false),
                    HouseNumber = table.Column<string>(type: "TEXT", nullable: false),
                    PostalCode = table.Column<string>(type: "TEXT", nullable: false),
                    Street = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Companies", x => x.Id);
                });
        }

                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Title = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vacancies", x => x.Id);
                });
        }

        /// <inheritdoc />
```

</details>

<details><summary>Tool · Add migration test helper and backfill test, run it</summary>

**Command**

```bash
cd ~/Developer/vacature_overview/src_ai_agentic/tests/VacancyOverview.Api.Tests && mkdir -p Migrations && cat > MigrationDatabase.cs <<'EOF'
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using VacancyOverview.Infrastructure.Persistence;

namespace VacancyOverview.Api.Tests;

/// <summary>
/// A SQLite file database that is migrated step by step, for testing a migration that changes data:
/// migrate to the migration before it, seed rows with SQL, migrate to the latest, then query the result.
/// </summary>
internal sealed class MigrationDatabase : IDisposable
{
    private readonly string _path = Path.Combine(Path.GetTempPath(), $"vacancy-overview-migration-{Guid.NewGuid():N}.db");

    private string ConnectionString => $"Data Source={_path}";

    /// <summary>Applies every migration up to and including <paramref name="migration"/>, such as <c>"LinkVacanciesToCompanies"</c>.</summary>
    public void MigrateTo(string migration)
    {
        using var context = CreateContext();
        context.GetService<IMigrator>().Migrate(migration);
    }

    public void MigrateToLatest()
    {
        using var context = CreateContext();
        context.Database.Migrate();
    }

    public void Execute(string sql)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }

    public object? Scalar(string sql)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        return command.ExecuteScalar();
    }

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        foreach (var path in new[] { _path, $"{_path}-shm", $"{_path}-wal" })
        {
            File.Delete(path);
        }
    }

    private VacancyOverviewDbContext CreateContext() =>
        new(new DbContextOptionsBuilder<VacancyOverviewDbContext>().UseSqlite(ConnectionString).Options);
}
EOF
cat > Migrations/MarkVacanciesActiveTests.cs <<'EOF'
namespace VacancyOverview.Api.Tests.Migrations;

public sealed class MarkVacanciesActiveTests : IDisposable
{
    private readonly MigrationDatabase _database = new();

    public void Dispose() => _database.Dispose();

    [Fact]
    public void Existing_linked_vacancies_become_active_and_unlinked_ones_inactive()
    {
        _database.MigrateTo("LinkVacanciesToCompanies");
        _database.Execute("""
            INSERT INTO Companies (Id, Name, Street, HouseNumber, PostalCode, City)
                VALUES ('11111111-1111-1111-1111-111111111111', 'Acme', 'Coolsingel', '40', '3011 AD', 'Rotterdam');
            INSERT INTO Vacancies (Id, Title, Description, CompanyId)
                VALUES ('22222222-2222-2222-2222-222222222222', 'Linked', 'Has a Company.', '11111111-1111-1111-1111-111111111111'),
                       ('33333333-3333-3333-3333-333333333333', 'Unlinked', 'Has no Company.', NULL);
            """);

        _database.MigrateToLatest();

        Assert.Equal(1L, IsActiveOf("Linked"));
        Assert.Equal(0L, IsActiveOf("Unlinked"));
    }

    private object? IsActiveOf(string title) =>
        _database.Scalar($"SELECT IsActive FROM Vacancies WHERE Title = '{title}'");
}
EOF
cd .. && dotnet test VacancyOverview.Api.Tests --nologo --filter "FullyQualifiedName~Migrations" 2>&1 | grep -E "error|Passed!|Failed|warn" | head
```

**Output**

```
Passed!  - Failed:     0, Passed:     1, Skipped:     0, Total:     1, Duration: 304 ms - VacancyOverview.Api.Tests.dll (net10.0)
```

</details>

**Claude** · 10:02

Confirming the test can fail: temporarily removing the backfill line from the migration.

<details><summary>Tool · Disable backfill to see the test fail, then restore</summary>

**Command**

```bash
cd ~/Developer/vacature_overview/src_ai_agentic && f=src/VacancyOverview.Infrastructure/Persistence/Migrations/20261207215646_MarkVacanciesActive.cs && cp $f /private/tmp/claude-501/s/952323608594/scratchpad/mig.bak && sed -i '' 's|migrationBuilder.Sql("UPDATE Vacancies|// migrationBuilder.Sql("UPDATE Vacancies|' $f && dotnet test tests/VacancyOverview.Api.Tests --nologo --filter "FullyQualifiedName~Migrations" 2>&1 | grep -E "Passed!|Failed!|Assert" | head -3; cp /private/tmp/claude-501/s/952323608594/scratchpad/mig.bak $f && git diff --stat -- $f
```

**Output**

```
   Assert.Equal() Failure: Values differ
Failed!  - Failed:     1, Passed:     0, Skipped:     0, Total:     1, Duration: 239 ms - VacancyOverview.Api.Tests.dll (net10.0)
```

</details>

**Claude** · 10:02

The test fails without the backfill, and the migration is restored. Now the docs and the settled-findings section.

<details><summary>Tool · Document migration tests, seed Review decisions, run full checks</summary>

**Command**

```bash
python3 - <<'EOF'
p='docs/agents/development.md'; s=open(p).read()
old="Regenerate `VacancyOverviewDbContextModelSnapshot.cs` this way rather than merging it by hand.\n"
assert old in s
s=s.replace(old, old+"\nA migration that changes existing data (a backfill, a split column) gets a test with `MigrationDatabase` in the API tests: migrate to the migration before it, seed rows with SQL, migrate to the latest, and assert on the rows. `MarkVacanciesActiveTests` is the example.\n")
open(p,'w').write(s)
p='.scratch/show-companies-with-active-vacancies/spec.md'; s=open(p).read()
s=s.rstrip('\n')+"""

## Review decisions

- `ListCompaniesWithActiveVacanciesHandler` only forwards to the reader: pass-through handlers are accepted by ADR 0002 and 0004.
- `ValidationErrors.Add` is public so `Vacancy` can add its cross-field rule; revisit only if more such rules appear.
- Case-insensitive ordering uses SQLite `NOCASE`, which folds ASCII letters only: the same as the Story 1 lists.
- A non-boolean `isActive` fails while the JSON is read, so it is not reported together with other field errors: the same as a malformed `companyId` in Story 1.
- The Visitor read model reuses `AddressResponse`: chosen in the round 1 review to avoid a third copy of the Address fields.
- The four Vacancy fields travel as separate parameters through `Create`, `Update` and `Validate`: the domain does not depend on Application DTOs.
- The Visitor page sends no security headers and has no paging: outside the spec.
"""
open(p,'w').write(s)
EOF
./scripts/check.sh 2>&1 | tail -4
```

**Output**

```
Passed!  - Failed:     0, Passed:   112, Skipped:     0, Total:   112, Duration: 5 s - VacancyOverview.Api.Tests.dll (net10.0)
No changes have been made to the model since the last migration.
All checks passed.
```

</details>

<details><summary>Tool · Commit the migration test and the settled review findings</summary>

**Command**

```bash
cd ~/Developer/vacature_overview && git add src_ai_agentic/tests src_ai_agentic/docs/agents/development.md && git commit -q -F - <<'EOF'
Test the Active Vacancy backfill with a step-by-step migration database

MigrationDatabase migrates a SQLite file to a named migration, seeds rows
with SQL and migrates to the latest, so a migration that changes data gets
a test instead of a one-off manual check (Story 2 retro).

Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
EOF
git add src_ai_agentic/.scratch && git commit -q -F - <<'EOF'
Record the settled Story 2 review findings in the spec

Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
EOF
git status --short; git log --oneline main..HEAD
```

**Output**

```
825654a Record the settled Story 2 review findings in the spec
127d29f Test the Active Vacancy backfill with a step-by-step migration database
67ad3fc Build test requests, Companies and Vacancies with shared builders
Shell cwd was reset to ~/Developer/vacature_overview/src_ai_agentic
```

</details>

**Claude** · 10:02

I've applied items 1–3. The two repo changes are in three commits on a new local branch, `retro-story-2-environment`, which isn't pushed yet. `scripts/check.sh` passes: 96 domain tests and 112 API tests.

**1. Shared test builders** (`67ad3fc`)
- **API tests:** a new `Requests` helper builds valid Company and Vacancy request bodies. A test passes only the field it's about, and `PostCreatedAsync` replaced the create helper that each test class had its own copy of.
- **Domain tests:** a new `Valid` helper does the same for Companies and Vacancies.
- **Result:** 18 test files changed, with 115 fewer lines. The next required field means editing the builder once instead of about 70 places.
- **Left written out by hand on purpose:** request bodies whose shape is the point of the test, such as an omitted `companyId` or an empty `{}`, and tests about all fields at once.
- `docs/agents/development.md` now has a line saying to use the builders.

**2. Code-review skill**
- Every finding now gets a high, medium or low rating, defined the same way for both reviewers. The closing summary counts findings by severity.
- Before reviewing, the skill reads a `## Review decisions` section from the spec and tells both reviewers not to raise those findings again. When a finding is left unfixed on purpose, it gets added to that section with the reason.
- I've already filled that section in the Story 2 spec with the seven findings we chose to leave (`825654a`).
- **Watch out:** this skill lives in your global skills folder (`~/.agents/skills/code-review/SKILL.md`), not in the repo. It was installed from mattpocock/skills, so a skills update will overwrite these edits. I saved the original at `/private/tmp/claude-501/s/952323608594/scratchpad/code-review-SKILL.md.bak`.

**3. Testing migrations that change data** (`127d29f`)
- **`MigrationDatabase`** is a new helper in the API tests. It migrates a SQLite file up to a named migration, lets you insert rows with SQL, then applies the remaining migrations so the test can check the result.
- **`MarkVacanciesActiveTests`** uses it on Story 2's backfill: a linked Vacancy becomes active and an unlinked one stays inactive. With the backfill line removed from the migration the test fails, and I put the line back afterwards.
- `docs/agents/development.md` now says a migration that changes existing data gets a test like this.

Should I push `retro-story-2-environment` and open a pull request?

### /code-review loop on PR #4

**You** · 10:06

> create pr, loop: run code-review & auto fix, untill no medium issues arise and then merge

<details><summary>Tool · Push the retro branch and open its PR</summary>

**Command**

````bash
cd ~/Developer/vacature_overview && git push -u origin retro-story-2-environment 2>&1 | tail -1 && cat > /private/tmp/claude-501/s/952323608594/scratchpad/pr3.md <<'EOF'
Environment fixes from the User Story 2 retro (items 1 and 3; item 2 was a global skill change outside the repo).

## Summary

Tests build valid bodies and entities through one builder each, so a test spells out only the field it is about:

```diff
 tests/
 ├── VacancyOverview.Api.Tests/
+│   ├── Requests.cs            # Company(...), Vacancy(...), PostCreatedAsync
+│   ├── MigrationDatabase.cs   # migrate to N, seed SQL, migrate to latest, query
+│   └── Migrations/MarkVacanciesActiveTests.cs
 └── VacancyOverview.Domain.Tests/
+    └── Valid.cs               # Company(...), Vacancy(...), UpdateWith(...)
```

```diff
-await _client.PostAsJsonAsync("/vacancies", new
-{
-    title = "Backend developer",
-    description = "Builds the vacancy API.",
-    companyId = acme,
-    isActive = false,
-});
+await _client.PostAsJsonAsync("/vacancies", Requests.Vacancy(companyId: acme));
```

`docs/agents/development.md` gains one line on the builders and one on testing data-changing migrations; the Story 2 spec gains a `## Review decisions` section that the code review now treats as settled.

## Evidence

- **Before:** `scripts/check.sh` → Domain 96, Api 111; the Active Vacancy backfill was checked once by hand.
  **After:** `scripts/check.sh` → Domain 96, Api 112, all passing; 18 test files, −115 lines net.
  ```text
  MarkVacanciesActiveTests
    migrate to LinkVacanciesToCompanies, insert one linked + one unlinked Vacancy, migrate to latest
    → linked IsActive = 1, unlinked IsActive = 0          passes
    with the backfill line removed from the migration      fails (verified, then restored)
  ```

## Merge Danger

**Door:** two-way

**Blast Radius:** tests-only

No production code changes; only test helpers, test call sites and docs.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
EOF
gh pr create --base main --head retro-story-2-environment --title "Shared test builders and migration tests (Story 2 retro)" --body-file /private/tmp/claude-501/s/952323608594/scratchpad/pr3.md
````

**Output**

```
branch 'retro-story-2-environment' set up to track 'origin/retro-story-2-environment'.
https://github.com/AnandSie/vacature_overview/pull/4
Shell cwd was reset to ~/Developer/vacature_overview/src_ai_agentic
```

</details>

<details><summary>Tool · Skill: code-review</summary>

**Arguments**

```
Review branch retro-story-2-environment since main. No spec file: the spec is the approved retro items 1 and 3 (shared test builders Requests/Valid with tests passing only the fields they are about, hand-written bodies only when the shape is the point; MigrationDatabase helper + MarkVacanciesActive backfill test; one development.md line each) plus recording settled Story 2 review findings in the spec. Rate high/medium/low.
```

</details>

<details><summary>Tool · Subagent: Standards review of retro PR</summary>

**Prompt**

```
You are the Standards reviewer. Read-only: do not edit, commit or check out anything.

Repo git root: ~/Developer/vacature_overview (work inside `src_ai_agentic/`); branch `retro-story-2-environment` is checked out.
Diff: `git diff main...HEAD`. Commits: `git log main..HEAD --oneline` (67ad3fc shared test builders, 127d29f MigrationDatabase + backfill test, 825654a review decisions in the Story 2 spec).

Settled (don't re-raise): none for this change.

Standards sources (under src_ai_agentic/): `CODING_STANDARDS.md`, `CLAUDE.md`, `docs/agents/development.md`, `docs/agents/domain.md`, `GLOSSARY.md`, ADRs `docs/adr/0001`–`0004`.

Smell baseline (Fowler ch.3; a documented repo standard overrides it; always judgement calls):
- Mysterious Name → rename. - Duplicated Code → extract. - Feature Envy → move method to its data. - Data Clumps → bundle into a type. - Primitive Obsession → own type. - Repeated Switches → polymorphism/shared map. - Shotgun Surgery → gather. - Divergent Change → split. - Speculative Generality → delete. - Message Chains → hide behind one method. - Middle Man → cut it. - Refused Bequest → composition.

Severity: high = a real defect, or a breach that blocks merge. medium = worth fixing before merge: a documented-standard breach, or a smell with a concrete maintenance cost. low = cosmetic or debatable.

Brief: Report, per file/hunk where relevant, (a) every place the diff violates a documented standard: cite the standard (file + the rule); and (b) any baseline smell you spot: name it and quote the hunk. Distinguish hard violations from judgement calls. Skip anything tooling enforces (scripts/check.sh: warnings-as-errors build, tests, pending migrations, banned attributes). Also check the test refactor kept every test's intent (no assertion weakened, no test now accidentally exercising different input). Rate every finding high, medium or low. Under 400 words.
```

</details>

<details><summary>Tool · Subagent: Spec review of retro PR</summary>

**Prompt**

```
You are the Spec reviewer. Read-only: do not edit, commit or check out anything.

Repo git root: ~/Developer/vacature_overview (work inside `src_ai_agentic/`); branch `retro-story-2-environment` is checked out.
Diff: `git diff main...HEAD`. Commits: `git log main..HEAD --oneline` (67ad3fc, 127d29f, 825654a).

Spec (approved retro items; no spec file):
1. "Add small test helpers, one per test project: one that builds a valid Vacancy request body (API tests); one that creates a valid Vacancy (domain tests). Each takes overrides for the field a test cares about. Add one line to docs/agents/development.md → API tests: 'Build request bodies with the helpers; a test spells out only the field it is about.'" (Implementation chose to cover Companies too, and to keep hand-written bodies where the test is about the body's shape, e.g. an omitted field.)
3. "Add a small helper to the API test project that migrates a file database up to a named migration, seeds rows with raw SQL, applies the rest of the migrations, and lets the test assert on the result. Then add a line to development.md → Migrations: 'A migration that changes data gets a test with the migration helper.'" The Story 2 backfill (linked Vacancy → active, unlinked → inactive) is the first such test.
Plus: record the Story 2 findings deliberately left unfixed in a `## Review decisions` section of `src_ai_agentic/.scratch/show-companies-with-active-vacancies/spec.md`, one line each with the reason.

Settled (don't re-raise): none for this change.

Severity: high = a real defect, or a breach that blocks merge. medium = worth fixing before merge: a spec requirement missed or wrongly met. low = cosmetic or debatable.

Brief: Report: (a) requirements the spec asked for that are missing or partial; (b) behaviour in the diff that wasn't asked for (scope creep); (c) requirements that look implemented but where the implementation looks wrong (including any test whose intent changed in the refactor). Quote the spec line for each finding. Rate every finding high, medium or low. Under 400 words.
```

</details>

**Claude** · 10:06

I opened [PR #4](https://github.com/AnandSie/vacature_overview/pull/4). The first review round is running now: one reviewer checks the coding standards, the other checks the change against the retro items you approved. When they report back, I'll fix any medium or high findings directly, review again until a round comes back clean, then merge.

<details><summary><b>Subagent report:</b> Standards review of retro PR</summary>

## Standards review: retro-story-2-environment (main...HEAD)

I found no hard violations. The remaining hand-written bodies are all shape tests (omitted or empty fields), which the new rule in `docs/agents/development.md` allows: `UpdateCompanyTests:56`, `LinkVacancyToCompanyTests:22/137`, `MarkVacancyActiveTests:66/84`, and the `new { }` cases. The domain tests still call `Company.Create`/`.Update` directly only where every argument matters (trimming and all-fields-fail). The migration test follows the documented MigrationDatabase recipe, and `LinkVacanciesToCompanies` is the correct predecessor migration.

### Test-intent findings

1. **Medium: weakened assertion.** `Domain.Tests/Companies/CompanyTests.cs`, `A_rejected_update_leaves_the_company_unchanged`
   ```
   -            () => company.Update("Acme Holding", "Damrak", "1", "1012 LG", " "));
   +            () => company.UpdateWith(city: " "));
   ```
   `UpdateWith` defaults every other field to the values `Valid.Company()` was created with. The asserts `Name == "Acme"` and Address `== Coolsingel/40/3011 AD/Rotterdam` would therefore pass even if a rejected update partly applied name, street, house number or postal code. The test can no longer catch the defect it exists for. Fix: pass different valid values for the other fields, as `UpdateVacancyTests`' equivalent still does (`title: "Frontend developer"`).

2. **Low: unchanged-state checks rest on a single field.** `ActiveVacancyTests` `Unlinking_an_active_vacancy_while_keeping_it_active...` and `An_update_without_an_active_state...` still change `title`, so they are fine. `An_unlinked_vacancy_cannot_be_updated_to_active` only asserts `IsActive`, which is unaffected. No change needed.

3. **Low: input changed but still equivalent.** `Requests.Vacancy` always sends `companyId`. Bodies in `CreateAndRetrieveVacancyTests`, `ListUpdateAndDeleteVacancyTests` and `MarkVacancyActiveTests.An_active_vacancy_without_a_company_is_reported...` used to omit it and now send explicit `null`. The DTO is nullable, so this is the same input. Omission is still covered by `LinkVacancyToCompanyTests:22`.

### Smells (all judgement calls)

4. **Low: Middle Man.** `private static object ValidCompany() => Requests.Company();` (CreateAndRetrieveCompanyTests:19) is a pure pass-through; call `Requests.Company()` inline. `ValidVacancy()` at least pins a description, so it can stay or be inlined.

5. **Low: Repeated Switches.** A field-name to builder-argument switch now exists in four places: `CompanyWith` (API), `CreateWith` (CompanyTests), the ternary in `VacancyTests.CreateWith`, and the if/else in `UpdateVacancyTests.UpdateWith`. They are small and in separate test projects, so this is acceptable. Gathering them would only pay off if fields are added.

6. **Low: Mysterious Name / overload confusion.** `UpdateVacancyTests` adds `private static void UpdateWith(Vacancy vacancy, string field, string value)`. It has the same name as the `Valid.UpdateWith(this Vacancy, ...)` extension it calls. Rename it to `UpdateField` (or similar).

7. **Low: SQL built by string interpolation.** `MarkVacanciesActiveTests.IsActiveOf` uses `$"... WHERE Title = '{title}'"`. Only constant titles are passed, so this is harmless, but `MigrationDatabase.Scalar` has no parameter support for a future caller.

8. **Low: placement.** `MigrationDatabase` lives in `VacancyOverview.Api.Tests` but uses no API host. `development.md` now documents that location, so this is consistent and would only matter if an Infrastructure test project appears.

### Docs and spec

The `development.md` additions and the spec "Review decisions" section are consistent with the GLOSSARY terms (Active Vacancy, Visitor) and ADRs 0002–0004. Nothing breaches a documented standard.

**Merge blocker:** none is high. Fix #1 before merge.

</details>

**Claude** · 10:07

The standards review is back with one medium finding. A domain test that checks a rejected Company update leaves the Company unchanged can no longer catch a partial update, because the helper now fills the other fields with the values the Company already has. I'll fix it once the spec review reports, along with two cheap low findings: a pass-through helper and a confusingly named method.

<details><summary><b>Subagent report:</b> Spec review of retro PR</summary>

## Spec review of `retro-story-2-environment` (67ad3fc, 127d29f, 825654a)

**(a) Missing or partial requirements**

None found. All three items are in place:
- **Item 1:** the API tests have `Requests.Company` and `Requests.Vacancy`. The domain tests have `Valid.Company` and `Valid.Vacancy`. Each takes optional overrides.
- **Item 3:** `MigrationDatabase` migrates to a named migration (`MigrateTo`), seeds with `Execute`, runs the rest (`MigrateToLatest`) and reads results with `Scalar`. `MarkVacanciesActiveTests` stops at `LinkVacanciesToCompanies`, the migration before `MarkVacanciesActive`, and asserts linked → 1 and unlinked → 0. That matches the backfill SQL `UPDATE Vacancies SET IsActive = 1 WHERE CompanyId IS NOT NULL`.
- **Review decisions:** the section is in `spec.md`, one line per decision, each with a reason.

- **Low.** Spec: "Add one line to docs/agents/development.md → API tests: 'Build request bodies with the helpers; a test spells out only the field it is about.'" The added text is a reworded, longer paragraph. It keeps the intent and also covers `Valid` and the hand-written-body exception. The Migrations line is also reworded, and it names `MarkVacanciesActiveTests` as the example. Acceptable.

**(b) Scope creep**

- **Low.** Spec: "one that creates a valid Vacancy (domain tests)". The domain helper also adds `UpdateWith` extensions for `Company` and `Vacancy`. That is reasonable, but it was not asked for, and it causes finding (c)1.
- **Low.** `Requests.PostCreatedAsync` was added. It now requires `201` where `DeleteCompanyTests` and `ListCompaniesTests` used `EnsureSuccessStatusCode` (any 2xx). That is stricter, which is harmless, but it is a behaviour change beyond the builders.
- Covering Companies was announced, so it is not raised.

**(c) Implemented, but the implementation looks wrong**

1. **Medium: a test's intent changed.** Spec: "a test spells out only the field it is about". In `tests/VacancyOverview.Domain.Tests/Companies/CompanyTests.cs`, `A_rejected_update_leaves_the_company_unchanged` used to call `company.Update("Acme Holding", "Damrak", "1", "1012 LG", " ")`. It now calls `company.UpdateWith(city: " ")`. Every other field now equals the original value. So the assertions `Name == "Acme"` and `Address == (Coolsingel, 40, 3011 AD, Rotterdam)` would pass even if `Update` applied the valid fields before throwing. The test no longer proves the update is all-or-nothing. Fix: pass different valid values for the other fields, as the Vacancy versions of this test still do with `title: "Frontend developer"` and `companyId: Mango`.
2. **Low.** `Requests.Vacancy` always sends `companyId` (as `null` by default). `CreateAndRetrieveVacancyTests` and `ListUpdateAndDeleteVacancyTests` used to leave `companyId` out entirely. No remaining API test now covers a body with no `companyId` key. None of those tests was about leaving the field out, so their intent is unchanged; only that coverage is gone.
3. **Low.** In `UpdateVacancyTests`, the at-max-length and one-over tests used to change both fields, and now change only one. The assertions still hold, so this is fine.

All other refactored tests keep the values their assertions depend on.

</details>

<details><summary>Tool · Fix the weakened assertion and two low smells, run checks</summary>

**Command**

```bash
cd ~/Developer/vacature_overview/src_ai_agentic/tests && python3 - <<'EOF'
def rep(p,a,b,n=1):
    s=open(p).read(); assert s.count(a)==n,(p,a,s.count(a)); open(p,'w').write(s.replace(a,b))
rep('VacancyOverview.Domain.Tests/Companies/CompanyTests.cs','company.UpdateWith(city: " ")',
    'company.UpdateWith(name: "Acme Holding", street: "Damrak", houseNumber: "1", postalCode: "1012 LG", city: " ")')
p='VacancyOverview.Domain.Tests/Vacancies/UpdateVacancyTests.cs'; s=open(p).read()
s=s.replace('UpdateWith(vacancy, field, value);','UpdateField(vacancy, field, value);').replace('UpdateWith(ExistingVacancy(), field, tooLong)','UpdateField(ExistingVacancy(), field, tooLong)').replace('private static void UpdateWith(Vacancy vacancy, string field, string value)','private static void UpdateField(Vacancy vacancy, string field, string value)')
open(p,'w').write(s)
p='VacancyOverview.Api.Tests/Companies/CreateAndRetrieveCompanyTests.cs'; s=open(p).read()
s=s.replace('    private static object ValidCompany() => Requests.Company();\n\n','').replace('ValidCompany()','Requests.Company()')
open(p,'w').write(s)
EOF
grep -n "UpdateWith\|UpdateField" VacancyOverview.Domain.Tests/Vacancies/UpdateVacancyTests.cs; grep -c "ValidCompany" VacancyOverview.Api.Tests/Companies/CreateAndRetrieveCompanyTests.cs; cd .. && ./scripts/check.sh 2>&1 | tail -4
```

**Output**

```
15:        vacancy.UpdateWith(title: "Frontend developer", description: "Builds the user interface.");
27:        vacancy.UpdateWith(title: "  Frontend developer ", description: "\tBuilds the user interface.\n");
40:            () => ExistingVacancy().UpdateWith(title: blank));
50:            () => ExistingVacancy().UpdateWith(description: blank));
63:        UpdateField(vacancy, field, value);
75:        var exception = Assert.Throws<DomainValidationException>(() => UpdateField(ExistingVacancy(), field, tooLong));
80:    private static void UpdateField(Vacancy vacancy, string field, string value)
84:            vacancy.UpdateWith(title: value);
88:            vacancy.UpdateWith(description: value);
96:            () => ExistingVacancy().UpdateWith(title: " ", description: new string('x', 4001)));
106:        Assert.Throws<DomainValidationException>(() => vacancy.UpdateWith(title: "Frontend developer", description: " "));
0

Passed!  - Failed:     0, Passed:   112, Skipped:     0, Total:   112, Duration: 5 s - VacancyOverview.Api.Tests.dll (net10.0)
No changes have been made to the model since the last migration.
All checks passed.
```

</details>

<details><summary>Tool · Commit and push the review fixes</summary>

**Command**

```bash
cd ~/Developer/vacature_overview && git add -A src_ai_agentic/tests && git commit -q -F - <<'EOF'
Keep the rejected Company update test able to catch a partial update

Review fix: UpdateWith(city: " ") left every other field at its original
value, so the unchanged-state asserts could not fail. Also inline the
pass-through ValidCompany() and rename the test's field switch so it no
longer shares the UpdateWith name.

Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
EOF
git push -q && git log --oneline -1
```

**Output**

```
4f0746f Keep the rejected Company update test able to catch a partial update
Shell cwd was reset to ~/Developer/vacature_overview/src_ai_agentic
```

</details>

**Claude** · 10:07

Round 1 is fixed and pushed. Starting the round 2 review.

<details><summary>Tool · Subagent: Standards review round 2 retro PR</summary>

**Prompt**

```
You are the Standards reviewer. Read-only: do not edit, commit or check out anything.

Repo git root: ~/Developer/vacature_overview (work inside `src_ai_agentic/`); branch `retro-story-2-environment` is checked out.
Diff: `git diff main...HEAD`. Commits: `git log main..HEAD --oneline` (67ad3fc builders, 127d29f MigrationDatabase + backfill test, 825654a review decisions, 4f0746f round-1 review fixes).

Settled (don't re-raise): field-name→builder switches repeated across test files (small, separate projects); `MigrationDatabase.Scalar` takes raw SQL and the backfill test interpolates constant titles; `MigrationDatabase` lives in the API test project (documented in development.md); `Requests.Vacancy` always sends `companyId` (null by default; omission is still covered by LinkVacancyToCompanyTests' "created without a company id" test); `PostCreatedAsync` requires 201 where two Company helpers accepted any 2xx; `Valid.UpdateWith` extensions exist beside the create helpers; development.md wording is a paragraph rather than one line.

Standards sources (under src_ai_agentic/): `CODING_STANDARDS.md`, `CLAUDE.md`, `docs/agents/development.md`, `docs/agents/domain.md`, `GLOSSARY.md`, ADRs `docs/adr/0001`–`0004`.

Smell baseline (Fowler ch.3; a documented repo standard overrides it; always judgement calls):
- Mysterious Name → rename. - Duplicated Code → extract. - Feature Envy → move method to its data. - Data Clumps → bundle into a type. - Primitive Obsession → own type. - Repeated Switches → polymorphism/shared map. - Shotgun Surgery → gather. - Divergent Change → split. - Speculative Generality → delete. - Message Chains → hide behind one method. - Middle Man → cut it. - Refused Bequest → composition.

Severity: high = a real defect, or a breach that blocks merge. medium = worth fixing before merge: a documented-standard breach, or a smell with a concrete maintenance cost. low = cosmetic or debatable.

Brief: Report, per file/hunk where relevant, (a) every place the diff violates a documented standard: cite the standard (file + the rule); and (b) any baseline smell you spot: name it and quote the hunk. Distinguish hard violations from judgement calls. Skip anything tooling enforces (scripts/check.sh). Also check every refactored test still keeps its intent: in particular any "rejected/unchanged" test must pass values that differ from the original state for the fields it asserts on. Rate every finding high, medium or low. Under 400 words.
```

</details>

<details><summary>Tool · Subagent: Spec review round 2 retro PR</summary>

**Prompt**

```
You are the Spec reviewer. Read-only: do not edit, commit or check out anything.

Repo git root: ~/Developer/vacature_overview (work inside `src_ai_agentic/`); branch `retro-story-2-environment` is checked out.
Diff: `git diff main...HEAD`. Commits: `git log main..HEAD --oneline` (67ad3fc, 127d29f, 825654a, 4f0746f round-1 review fixes).

Spec (approved retro items; no spec file):
1. "Add small test helpers, one per test project: one that builds a valid Vacancy request body (API tests); one that creates a valid Vacancy (domain tests). Each takes overrides for the field a test cares about. Add one line to docs/agents/development.md → API tests: 'Build request bodies with the helpers; a test spells out only the field it is about.'" (Companies covered too; hand-written bodies kept where the test is about the body's shape.)
3. "Add a small helper to the API test project that migrates a file database up to a named migration, seeds rows with raw SQL, applies the rest of the migrations, and lets the test assert on the result. Then add a line to development.md → Migrations: 'A migration that changes data gets a test with the migration helper.'" The Story 2 backfill (linked Vacancy → active, unlinked → inactive) is the first such test.
Plus: record the Story 2 findings deliberately left unfixed in a `## Review decisions` section of `src_ai_agentic/.scratch/show-companies-with-active-vacancies/spec.md`.

Settled (don't re-raise): development.md wording is a paragraph rather than one line; `Valid.UpdateWith` extensions and `Requests.PostCreatedAsync` (requires 201) were added beyond the literal ask; `Requests.Vacancy` always sends `companyId` (omission still covered by LinkVacancyToCompanyTests' "created without a company id" test); UpdateVacancyTests' max-length tests now change one field instead of two.

Severity: high = a real defect, or a breach that blocks merge. medium = worth fixing before merge: a spec requirement missed or wrongly met, or a test whose intent changed. low = cosmetic or debatable.

Brief: Report: (a) requirements the spec asked for that are missing or partial; (b) behaviour in the diff that wasn't asked for (scope creep); (c) requirements that look implemented but where the implementation looks wrong (including any test whose intent changed in the refactor). Quote the spec line for each finding. Rate every finding high, medium or low. Under 400 words.
```

</details>

**Claude** · 10:08

Round 1 found one medium issue, the same one from both reviewers. A domain test about a rejected Company update could no longer catch a partial update, because the helper filled the other fields with the values the Company already had. I fixed it by passing different values for every field, and fixed two cheap low findings at the same time. `scripts/check.sh` passes, and the fix is pushed as `4f0746f`. The round 2 review is running now, with the low findings we're leaving marked as settled so they aren't raised again.

<details><summary><b>Subagent report:</b> Spec review round 2 retro PR</summary>

Spec review of `main...HEAD` (67ad3fc, 127d29f, 825654a, 4f0746f)

**(a) Missing or partial requirements: none found.**
- Item 1 is met. `tests/VacancyOverview.Api.Tests/Requests.cs` (Company, Vacancy) and `tests/VacancyOverview.Domain.Tests/Valid.cs` (Company, Vacancy, UpdateWith) take per-field overrides. Every hand-written body was replaced. The development.md paragraph under "API tests" is there.
- Item 3 is met. `MigrationDatabase` uses a temp file database and has `MigrateTo(name)`, `Execute(sql)` (seed), `MigrateToLatest()` (the rest) and `Scalar` (assert). `MarkVacanciesActiveTests` migrates to `LinkVacanciesToCompanies`, which really is the migration just before `MarkVacanciesActive`. It seeds one linked and one unlinked row and asserts 1 and 0. That matches the migration's `UPDATE ... WHERE CompanyId IS NOT NULL`. The development.md line sits under "## Migrations".
- The `## Review decisions` section is in `.scratch/show-companies-with-active-vacancies/spec.md` with 7 entries.

**(b) Scope creep: none beyond the settled items.**

**(c) Implemented, but some tests no longer show what they are about.**
Spec: "Each takes overrides for the field a test cares about" and "a test spells out only the field it is about". A few tests now get the field they are about from a builder default instead of naming it. Behaviour is unchanged today. But if a default changes (for example `isActive` default flips to `true`, or `companyId` gets a default Company), these tests quietly test something else or fail for the wrong reason.

- **medium.** `Domain.Tests/Vacancies/ActiveVacancyTests.Unlinking_an_active_vacancy_together_with_deactivating_it_succeeds` now calls `vacancy.UpdateWith()`. Before, it passed `companyId: null, isActive: false` explicitly, and those two values are the whole subject of the test. It should be `UpdateWith(companyId: null, isActive: false)`.
- **medium.** `Domain.Tests/Vacancies/LinkVacancyToCompanyTests.Updating_a_linked_vacancy_without_a_company_unlinks_it` now calls `vacancy.UpdateWith()`, so the `companyId: null` the test is about is implicit. It should be `UpdateWith(companyId: null)`.
- **low.** `Api.Tests/VisitorPage/VisitorPageTests`, the deactivation test: `Requests.Vacancy(companyId: acme)` relies on the default `isActive = false`, which is the point of that PUT. It should pass `isActive: false`.
- **low.** `Api.Tests/Vacancies/MarkVacancyActiveTests.Creating_an_active_vacancy_without_a_company_...` and `ActiveVacancyTests.An_unlinked_vacancy_cannot_be_created_active` / `An_unlinked_vacancy_cannot_be_updated_to_active` rely on the default `companyId = null` for "without a company" / "unlinked". Passing `companyId: null` would make the intent explicit.

No other test changed its intent:
- The rejected-update tests (Company in the API and domain, Vacancy) still change other fields, so a partial update would still be caught.
- The max-length tests are settled.
- The "reported together" tests keep the same invalid field combinations.

</details>

<details><summary>Tool · Locate tests relying on builder defaults for their subject</summary>

**Command**

```bash
cd ~/Developer/vacature_overview/src_ai_agentic/tests && grep -n -B6 "UpdateWith()" VacancyOverview.Domain.Tests/Vacancies/*.cs | grep -E "void |UpdateWith\(\)"; grep -n -A3 "cannot_be_created_active\|cannot_be_updated_to_active" VacancyOverview.Domain.Tests/Vacancies/ActiveVacancyTests.cs; grep -n "Requests.Vacancy(companyId: acme)\|Requests.Vacancy(isActive: true)" VacancyOverview.Api.Tests -r --include='*.cs'
```

**Output**

```
VacancyOverview.Domain.Tests/Vacancies/LinkVacancyToCompanyTests.cs-47-    public void Updating_a_linked_vacancy_without_a_company_unlinks_it()
VacancyOverview.Domain.Tests/Vacancies/LinkVacancyToCompanyTests.cs:51:        vacancy.UpdateWith();
VacancyOverview.Domain.Tests/Vacancies/ActiveVacancyTests.cs-105-    public void Unlinking_an_active_vacancy_together_with_deactivating_it_succeeds()
VacancyOverview.Domain.Tests/Vacancies/ActiveVacancyTests.cs:109:        vacancy.UpdateWith();
63:    public void An_unlinked_vacancy_cannot_be_created_active()
64-    {
65-        var exception = Assert.Throws<DomainValidationException>(
66-            () => Valid.Vacancy(isActive: true));
--
116:    public void An_unlinked_vacancy_cannot_be_updated_to_active()
117-    {
118-        var vacancy = Valid.Vacancy();
119-
VacancyOverview.Api.Tests/VisitorPage/VisitorPageTests.cs:208:        var response = await _client.PutAsJsonAsync($"/vacancies/{vacancy}", Requests.Vacancy(companyId: acme));
VacancyOverview.Api.Tests/Vacancies/MarkVacancyActiveTests.cs:101:        var response = await _client.PostAsJsonAsync("/vacancies", Requests.Vacancy(isActive: true));
VacancyOverview.Api.Tests/Vacancies/LinkVacancyToCompanyTests.cs:48:        var response = await _client.PostAsJsonAsync("/vacancies", Requests.Vacancy(companyId: acme));
```

</details>

<details><summary><b>Subagent report:</b> Standards review round 2 retro PR</summary>

## Standards review: `retro-story-2-environment` (main...HEAD)

**Hard violations of documented standards: none found.** The changes leave the `CODING_STANDARDS.md` rules on case-insensitive sorting, API-named errors and HTTP tests for every field untouched, and keep those tests intact. Both new `development.md` paragraphs match the code: `MigrationDatabase` and `MarkVacanciesActiveTests` exist as described, and `Requests`/`Valid` work as documented.

**Do the refactored tests keep their intent? Yes, all of them.** Every "rejected/unchanged" test passes values that differ from the original state for each field it asserts on:
- **Domain:** `CompanyTests.A_rejected_update_leaves_the_company_unchanged`, `ActiveVacancyTests.An_update_without_an_active_state…`, `Unlinking_an_active_vacancy_while_keeping_it_active…`, `An_unlinked_vacancy_cannot_be_updated_to_active`, `LinkVacancyToCompanyTests.A_rejected_update_leaves_the_link_unchanged` (Mango vs Acme) and `UpdateVacancyTests` rejected update.
- **API:** `UpdateCompanyTests` rejected update, `LinkVacancyToCompanyTests.Updating_a_vacancy_with_an_unknown_company_id…`, `ListUpdateAndDelete.An_invalid_update…` and `MarkVacancyActive.Unlinking…` (`companyId` null vs acme).

**Judgement calls and smells:**

1. **medium, Mystery Guest / hidden coupling (domain tests).** Several assertions now check builder defaults that no longer appear in the test:
   - `CompanyTests.A_rejected_update…` asserts `"Acme"` and `Address.Create("Coolsingel","40","3011 AD","Rotterdam")`, but the arrange step is just `Valid.Company()`.
   - `UpdateVacancyTests` line 109 asserts `"Builds the API."`.
   - `ActiveVacancyTests` asserts `"Backend developer"`.

   If a default in `Valid.cs` changes, these tests fail for a reason that isn't visible in them. Fix: pass the asserted values explicitly at arrange time.
2. **low, the same pattern in the API tests.** `CreateAndRetrieveVacancyTests.ValidVacancy()` overrides `description` but asserts the default title `"Backend developer"`. That is half explicit, half hidden.
3. **low, judgement call against the new development.md rule** ("A test passes only the fields it is about"). `ListUpdateAndDeleteVacancyTests.Updating_an_unknown_vacancy_returns_404_problem_details` passes `title`/`description` it never asserts. `Requests.Vacancy()` would do.
4. **low, Duplicated Code: one-line `CreateCompany(name)` wrappers.** The same wrapper, `_client.PostCreatedAsync("/companies", Requests.Company(name: name))`, is repeated in `DeleteCompanyTests`, `LinkVacancyToCompanyTests` and `MarkVacancyActiveTests`.
5. **low, Duplicated Code: repeated default values.**
   - `VisitorPageTests.CreateCompany` restates the `Requests.Company` defaults (`street = "Coolsingel"`…).
   - `Valid.UpdateWith` restates the create defaults.

   Either can drift from the builder silently. Fix: make those parameters `string? = null` and fall back to the builder.
6. **low, Middle Man.** `UpdateVacancyTests.ExistingVacancy() => Valid.Vacancy()` is now a pure pass-through. It is debatable, since the name still documents the role.
7. **low, Duplicated Code in `MigrationDatabase`.** `Execute` and `Scalar` repeat the open-connection and create-command setup.
8. **low, Divergent Change (debatable).** `Requests` holds both request-body builders and the `PostCreatedAsync` HTTP extension, so it changes for two reasons.

Nothing is high severity.

</details>

<details><summary>Tool · Find assertions that rely on hidden builder defaults</summary>

**Command**

```bash
cd ~/Developer/vacature_overview/src_ai_agentic/tests/VacancyOverview.Domain.Tests && grep -n -A12 "A_rejected_update_leaves_the_company_unchanged" Companies/CompanyTests.cs; sed -n 100,112p Vacancies/UpdateVacancyTests.cs; grep -n "Backend developer\|Builds the API\|Valid.Vacancy\|void " Vacancies/ActiveVacancyTests.cs Vacancies/LinkVacancyToCompanyTests.cs
```

**Output**

```
158:    public void A_rejected_update_leaves_the_company_unchanged()
159-    {
160-        var company = Valid.Company();
161-
162-        Assert.Throws<DomainValidationException>(
163-            () => company.UpdateWith(name: "Acme Holding", street: "Damrak", houseNumber: "1", postalCode: "1012 LG", city: " "));
164-
165-        Assert.Equal("Acme", company.Name);
166-        Assert.Equal(Address.Create("Coolsingel", "40", "3011 AD", "Rotterdam"), company.Address);
167-    }
168-
169-    [Fact]
170-    public void Every_failed_field_is_reported_at_once()

    [Fact]
    public void A_rejected_update_leaves_the_vacancy_unchanged()
    {
        var vacancy = ExistingVacancy();

        Assert.Throws<DomainValidationException>(() => vacancy.UpdateWith(title: "Frontend developer", description: " "));

        Assert.Equal("Backend developer", vacancy.Title);
        Assert.Equal("Builds the API.", vacancy.Description);
    }
}
Vacancies/LinkVacancyToCompanyTests.cs:11:    public void A_vacancy_created_without_a_company_is_unlinked()
Vacancies/LinkVacancyToCompanyTests.cs:13:        var vacancy = Valid.Vacancy();
Vacancies/LinkVacancyToCompanyTests.cs:19:    public void A_vacancy_created_with_a_company_is_linked_to_it()
Vacancies/LinkVacancyToCompanyTests.cs:21:        var vacancy = Valid.Vacancy(companyId: Acme);
Vacancies/LinkVacancyToCompanyTests.cs:27:    public void Updating_an_unlinked_vacancy_with_a_company_links_it()
Vacancies/LinkVacancyToCompanyTests.cs:29:        var vacancy = Valid.Vacancy();
Vacancies/LinkVacancyToCompanyTests.cs:37:    public void Updating_a_linked_vacancy_with_another_company_relinks_it()
Vacancies/LinkVacancyToCompanyTests.cs:39:        var vacancy = Valid.Vacancy(companyId: Acme);
Vacancies/LinkVacancyToCompanyTests.cs:47:    public void Updating_a_linked_vacancy_without_a_company_unlinks_it()
Vacancies/LinkVacancyToCompanyTests.cs:49:        var vacancy = Valid.Vacancy(companyId: Acme);
Vacancies/LinkVacancyToCompanyTests.cs:57:    public void A_rejected_update_leaves_the_link_unchanged()
Vacancies/LinkVacancyToCompanyTests.cs:59:        var vacancy = Valid.Vacancy(companyId: Acme);
Vacancies/ActiveVacancyTests.cs:12:    public void A_linked_vacancy_is_created_with_the_given_active_state(bool isActive)
Vacancies/ActiveVacancyTests.cs:14:        var vacancy = Valid.Vacancy(companyId: Acme, isActive: isActive);
Vacancies/ActiveVacancyTests.cs:22:    public void Updating_a_linked_vacancy_replaces_its_active_state(bool before, bool after)
Vacancies/ActiveVacancyTests.cs:24:        var vacancy = Valid.Vacancy(companyId: Acme, isActive: before);
Vacancies/ActiveVacancyTests.cs:32:    public void A_missing_active_state_is_rejected_on_create()
Vacancies/ActiveVacancyTests.cs:35:            () => Valid.Vacancy(companyId: Acme, isActive: null));
Vacancies/ActiveVacancyTests.cs:41:    public void A_missing_active_state_is_reported_together_with_the_other_failed_fields()
Vacancies/ActiveVacancyTests.cs:44:            () => Va
… (1710 more characters)
```

</details>

<details><summary>Tool · Name asserted values at arrange time in domain tests</summary>

**Command**

```bash
cd ~/Developer/vacature_overview/src_ai_agentic/tests && python3 - <<'EOF'
def rep(p,a,b,n=1):
    s=open(p).read(); c=s.count(a); assert c==n,(p,a,c); open(p,'w').write(s.replace(a,b))
D='VacancyOverview.Domain.Tests/'
# CompanyTests rejected update: name asserted values at arrange time
rep(D+'Companies/CompanyTests.cs','''    public void A_rejected_update_leaves_the_company_unchanged()
    {
        var company = Valid.Company();''','''    public void A_rejected_update_leaves_the_company_unchanged()
    {
        var company = Valid.Company(name: "Acme", street: "Coolsingel", houseNumber: "40", postalCode: "3011 AD", city: "Rotterdam");''')
# UpdateVacancyTests rejected update
rep(D+'Vacancies/UpdateVacancyTests.cs','''    public void A_rejected_update_leaves_the_vacancy_unchanged()
    {
        var vacancy = ExistingVacancy();''','''    public void A_rejected_update_leaves_the_vacancy_unchanged()
    {
        var vacancy = Valid.Vacancy(title: "Backend developer", description: "Builds the API.");''')
p=D+'Vacancies/ActiveVacancyTests.cs'
s=open(p).read()
s=s.replace('''    public void An_update_without_an_active_state_is_rejected_and_changes_nothing()
    {
        var vacancy = Valid.Vacancy(companyId: Acme, isActive: true);''','''    public void An_update_without_an_active_state_is_rejected_and_changes_nothing()
    {
        var vacancy = Valid.Vacancy(title: "Backend developer", companyId: Acme, isActive: true);''')
s=s.replace('''    public void Unlinking_an_active_vacancy_while_keeping_it_active_is_rejected_and_changes_nothing()
    {
        var vacancy = Valid.Vacancy(companyId: Acme, isActive: true);''','''    public void Unlinking_an_active_vacancy_while_keeping_it_active_is_rejected_and_changes_nothing()
    {
        var vacancy = Valid.Vacancy(title: "Backend developer", companyId: Acme, isActive: true);''')
s=s.replace('() => Valid.Vacancy(isActive: true));','() => Valid.Vacancy(companyId: null, isActive: true));')
s=s.replace('() => Valid.Vacancy(description: " ", isActive: true));','() => Valid.Vacancy(description: " ", companyId: null, isActive: true));')
open(p,'w').write(s)
EOF
sed -n 104,125p VacancyOverview.Domain.Tests/Vacancies/ActiveVacancyTests.cs; sed -n 45,55p VacancyOverview.Domain.Tests/Vacancies/LinkVacancyToCompanyTests.cs
```

**Output**

```
    [Fact]
    public void Unlinking_an_active_vacancy_together_with_deactivating_it_succeeds()
    {
        var vacancy = Valid.Vacancy(companyId: Acme, isActive: true);

        vacancy.UpdateWith();

        Assert.Null(vacancy.CompanyId);
        Assert.False(vacancy.IsActive);
    }

    [Fact]
    public void An_unlinked_vacancy_cannot_be_updated_to_active()
    {
        var vacancy = Valid.Vacancy();

        var exception = Assert.Throws<DomainValidationException>(
            () => vacancy.UpdateWith(isActive: true));

        Assert.Equal(["isActive"], exception.Errors.Keys);
        Assert.False(vacancy.IsActive);
    }

    [Fact]
    public void Updating_a_linked_vacancy_without_a_company_unlinks_it()
    {
        var vacancy = Valid.Vacancy(companyId: Acme);

        vacancy.UpdateWith();

        Assert.Null(vacancy.CompanyId);
    }
```

</details>

<details><summary>Tool · Make each test's subject values explicit</summary>

**Command**

```bash
python3 - <<'EOF'
def rep(p,a,b,n=1):
    s=open(p).read(); c=s.count(a); assert c==n,(p,a,c); open(p,'w').write(s.replace(a,b))
D='VacancyOverview.Domain.Tests/Vacancies/'
rep(D+'ActiveVacancyTests.cs','''        var vacancy = Valid.Vacancy(companyId: Acme, isActive: true);

        vacancy.UpdateWith();''','''        var vacancy = Valid.Vacancy(companyId: Acme, isActive: true);

        vacancy.UpdateWith(companyId: null, isActive: false);''')
rep(D+'ActiveVacancyTests.cs','''    public void An_unlinked_vacancy_cannot_be_updated_to_active()
    {
        var vacancy = Valid.Vacancy();

        var exception = Assert.Throws<DomainValidationException>(
            () => vacancy.UpdateWith(isActive: true));''','''    public void An_unlinked_vacancy_cannot_be_updated_to_active()
    {
        var vacancy = Valid.Vacancy(companyId: null, isActive: false);

        var exception = Assert.Throws<DomainValidationException>(
            () => vacancy.UpdateWith(companyId: null, isActive: true));''')
rep(D+'LinkVacancyToCompanyTests.cs','''        var vacancy = Valid.Vacancy(companyId: Acme);

        vacancy.UpdateWith();''','''        var vacancy = Valid.Vacancy(companyId: Acme);

        vacancy.UpdateWith(companyId: null);''')
A='VacancyOverview.Api.Tests/'
rep(A+'VisitorPage/VisitorPageTests.cs','Requests.Vacancy(companyId: acme)','Requests.Vacancy(companyId: acme, isActive: false)')
rep(A+'Vacancies/MarkVacancyActiveTests.cs','Requests.Vacancy(isActive: true)','Requests.Vacancy(companyId: null, isActive: true)')
rep(A+'Vacancies/CreateAndRetrieveVacancyTests.cs','Requests.Vacancy(description: "Builds and maintains the vacancy API.")','Requests.Vacancy(title: "Backend developer", description: "Builds and maintains the vacancy API.")')
EOF
grep -n -A6 "Updating_an_unknown_vacancy_returns_404" VacancyOverview.Api.Tests/Vacancies/ListUpdateAndDeleteVacancyTests.cs
```

**Output**

```
106:    public async Task Updating_an_unknown_vacancy_returns_404_problem_details()
107-    {
108-        var response = await _client.PutAsJsonAsync($"/vacancies/{Guid.NewGuid()}", Requests.Vacancy(title: "Frontend developer", description: "Builds the backoffice screens."));
109-
110-        await AssertNotFoundProblem(response);
111-    }
112-
```

</details>

<details><summary>Tool · Drop unneeded fields from the 404 test and run checks</summary>

**Command**

```bash
cd ~/Developer/vacature_overview/src_ai_agentic && sed -i '' 's|PutAsJsonAsync(\$"/vacancies/{Guid.NewGuid()}", Requests.Vacancy(title: "Frontend developer", description: "Builds the backoffice screens."))|PutAsJsonAsync($"/vacancies/{Guid.NewGuid()}", Requests.Vacancy())|' tests/VacancyOverview.Api.Tests/Vacancies/ListUpdateAndDeleteVacancyTests.cs && grep -n "Guid.NewGuid()}\", Requests" tests/VacancyOverview.Api.Tests/Vacancies/ListUpdateAndDeleteVacancyTests.cs && ./scripts/check.sh 2>&1 | tail -4
```

**Output**

```
108:        var response = await _client.PutAsJsonAsync($"/vacancies/{Guid.NewGuid()}", Requests.Vacancy());

Passed!  - Failed:     0, Passed:   112, Skipped:     0, Total:   112, Duration: 5 s - VacancyOverview.Api.Tests.dll (net10.0)
No changes have been made to the model since the last migration.
All checks passed.
```

</details>

<details><summary>Tool · Sharpen the builder rule, commit and push round 2 fixes</summary>

**Command**

```bash
python3 - <<'EOF'
p='docs/agents/development.md'; s=open(p).read()
a="A test passes only the fields it is about, so a new required field is added in the builder once."
assert a in s
s=s.replace(a,"A test passes the fields it is about and every value it asserts on, and leaves the rest to the builder, so a new required field is added in the builder once.")
open(p,'w').write(s)
EOF
cd .. && git add -A src_ai_agentic && git commit -q -F - <<'EOF'
Name each test's subject and asserted values instead of relying on builder defaults

Review fix: some tests got the companyId or isActive they are about, or the
values they assert on, from Requests/Valid defaults, so changing a default
would silently change what they test. development.md now states the rule.

Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
EOF
git push -q && git log --oneline -1
```

**Output**

```
c9f3bf1 Name each test's subject and asserted values instead of relying on builder defaults
Shell cwd was reset to ~/Developer/vacature_overview/src_ai_agentic
```

</details>

<details><summary>Tool · Subagent: Standards review round 3 retro PR</summary>

**Prompt**

```
You are the Standards reviewer. Read-only: do not edit, commit or check out anything.

Repo git root: ~/Developer/vacature_overview (work inside `src_ai_agentic/`); branch `retro-story-2-environment` is checked out.
Diff: `git diff main...HEAD`. Commits: `git log main..HEAD --oneline` (67ad3fc builders, 127d29f MigrationDatabase + backfill test, 825654a review decisions, 4f0746f and c9f3bf1 review fixes).

Settled (don't re-raise): field-name→builder switches repeated across test files; `MigrationDatabase.Scalar` takes raw SQL, the backfill test interpolates constant titles, and Execute/Scalar repeat connection setup; `MigrationDatabase` lives in the API test project; `Requests.Vacancy` always sends `companyId` (omission covered by LinkVacancyToCompanyTests' "created without a company id" test); `PostCreatedAsync` requires 201 and sits in `Requests`; `Valid.UpdateWith` restates the create defaults, and VisitorPageTests.CreateCompany restates Company defaults; one-line `CreateCompany(name)` wrappers in three test classes; `UpdateVacancyTests.ExistingVacancy()` pass-through kept for its name; development.md wording is a paragraph.

Standards sources (under src_ai_agentic/): `CODING_STANDARDS.md`, `CLAUDE.md`, `docs/agents/development.md` (note its rule: "A test passes the fields it is about and every value it asserts on, and leaves the rest to the builder"), `docs/agents/domain.md`, `GLOSSARY.md`, ADRs `docs/adr/0001`–`0004`.

Smell baseline (Fowler ch.3; a documented repo standard overrides it; always judgement calls):
- Mysterious Name → rename. - Duplicated Code → extract. - Feature Envy → move method to its data. - Data Clumps → bundle into a type. - Primitive Obsession → own type. - Repeated Switches → polymorphism/shared map. - Shotgun Surgery → gather. - Divergent Change → split. - Speculative Generality → delete. - Message Chains → hide behind one method. - Middle Man → cut it. - Refused Bequest → composition.

Severity: high = a real defect, or a breach that blocks merge. medium = worth fixing before merge: a documented-standard breach (including the development.md builder rule), or a smell with a concrete maintenance cost. low = cosmetic or debatable.

Brief: Report, per file/hunk where relevant, (a) every place the diff violates a documented standard: cite the standard (file + the rule); and (b) any baseline smell you spot: name it and quote the hunk. Distinguish hard violations from judgement calls. Skip anything tooling enforces (scripts/check.sh). Check every test touched by the diff against the development.md builder rule. Rate every finding high, medium or low. Under 400 words.
```

</details>

<details><summary>Tool · Subagent: Spec review round 3 retro PR</summary>

**Prompt**

```
You are the Spec reviewer. Read-only: do not edit, commit or check out anything.

Repo git root: ~/Developer/vacature_overview (work inside `src_ai_agentic/`); branch `retro-story-2-environment` is checked out.
Diff: `git diff main...HEAD`. Commits: `git log main..HEAD --oneline` (67ad3fc, 127d29f, 825654a, 4f0746f and c9f3bf1 review fixes).

Spec (approved retro items; no spec file):
1. "Add small test helpers, one per test project: one that builds a valid Vacancy request body (API tests); one that creates a valid Vacancy (domain tests). Each takes overrides for the field a test cares about. Add one line to docs/agents/development.md → API tests: 'Build request bodies with the helpers; a test spells out only the field it is about.'" (Companies covered too; hand-written bodies kept where the test is about the body's shape. The rule was sharpened in review to: a test passes the fields it is about and every value it asserts on.)
3. "Add a small helper to the API test project that migrates a file database up to a named migration, seeds rows with raw SQL, applies the rest of the migrations, and lets the test assert on the result. Then add a line to development.md → Migrations: 'A migration that changes data gets a test with the migration helper.'" The Story 2 backfill (linked Vacancy → active, unlinked → inactive) is the first such test.
Plus: record the Story 2 findings deliberately left unfixed in a `## Review decisions` section of `src_ai_agentic/.scratch/show-companies-with-active-vacancies/spec.md`.

Settled (don't re-raise): development.md wording is a paragraph; `Valid.UpdateWith` and `Requests.PostCreatedAsync` (requires 201) were added beyond the literal ask; `Requests.Vacancy` always sends `companyId` (omission still covered); UpdateVacancyTests' max-length tests change one field instead of two.

Severity: high = a real defect, or a breach that blocks merge. medium = worth fixing before merge: a spec requirement missed or wrongly met, or a test whose intent changed or that relies on a builder default for the value it is about or asserts on. low = cosmetic or debatable.

Brief: Report: (a) requirements the spec asked for that are missing or partial; (b) behaviour in the diff that wasn't asked for (scope creep); (c) requirements that look implemented but where the implementation looks wrong (including any test whose intent changed in the refactor). Quote the spec line for each finding. Rate every finding high, medium or low. Under 400 words.
```

</details>

**Claude** · 10:09

The round 2 fixes are pushed as `c9f3bf1`, and `scripts/check.sh` passes. Round 3 of the review is running now. If it finds no medium or high issues, I'll merge [PR #4](https://github.com/AnandSie/vacature_overview/pull/4).

<details><summary><b>Subagent report:</b> Spec review round 3 retro PR</summary>

## Spec review: retro-story-2-environment (main...HEAD)

### (a) Missing or partial
None. Each item is delivered:
- **Item 1:** `Requests` (in `tests/VacancyOverview.Api.Tests/Requests.cs`) and `Valid` (in `tests/VacancyOverview.Domain.Tests/Valid.cs`) are added, each with override parameters. The development.md rule appears under "API tests".
- **Item 3:** `MigrationDatabase` migrates to a named migration, runs raw SQL, migrates to the latest and queries the result. `MarkVacanciesActiveTests` covers the backfill both ways (linked → active, unlinked → inactive). The development.md line appears under "Migrations".
- **Review decisions:** the section is added to the end of `.scratch/show-companies-with-active-vacancies/spec.md`.

### (b) Scope creep
None beyond what you listed as settled.

### (c) Implemented, but wrong in places
Each finding below is measured against the sharpened rule: "a test passes the fields it is about and every value it asserts on."

1. **Medium.** `Api.Tests/Companies/CreateAndRetrieveCompanyTests.cs`: two tests post `Requests.Company()` with no arguments, then assert `"Acme"`, `"Coolsingel"`, `"40"`, `"3011 AD"` and `"Rotterdam"`. Those values come only from the builder defaults. The tests are `Creating_a_valid_company_returns_201_with_the_company_and_its_location` and `A_created_company_can_be_retrieved_at_its_location`.

2. **Medium.** `Api.Tests/Companies/UpdateCompanyTests.cs`, `A_rejected_update_leaves_the_stored_company_unchanged`: `CreateCompany()` calls `Requests.Company()` with no arguments, and the test asserts the original `"Acme"`/`"Coolsingel"`/... values. Commit 4f0746f fixed the domain twin of this test by passing every field explicitly, but not the API one.

3. **Medium.** `Domain.Tests/Vacancies/ActiveVacancyTests.cs`, `Unlinking_an_active_vacancy_while_keeping_it_active_is_rejected_and_changes_nothing`: before the refactor the call passed `companyId: null` explicitly. Now `UpdateWith(title: ..., isActive: true)` leaves the unlink to the builder default `companyId = null`, so the field the test is about is not spelled out.

4. **Medium.** Two tests assert values that come only from the defaults of `Valid.Vacancy()`:
   - `ActiveVacancyTests.An_unlinked_vacancy_can_be_created_inactive` asserts `IsActive == false` and `CompanyId == null`.
   - `Domain.Tests/Vacancies/LinkVacancyToCompanyTests.A_vacancy_created_without_a_company_is_unlinked` asserts `CompanyId == null`.

   Before the refactor, both tests passed `companyId: null, isActive: false` explicitly.

5. **Medium.** `Api.Tests/Vacancies/MarkVacancyActiveTests.An_active_vacancy_without_a_company_is_reported_together_with_the_other_failed_fields` sends `Requests.Vacancy(title: ..., isActive: true)`. The missing Company it is about now comes from the default `companyId = null`, so the test should pass `companyId: null` explicitly. Its sibling test, `Creating_an_active_vacancy_without_a_company_...`, already does.

6. **Low.** Some tests start from a default unlinked Vacancy as a precondition, for example `Updating_an_unlinked_vacancy_with_a_company_links_it` and `UpdateVacancyTests.ExistingVacancy()`. They assert only values they pass themselves, so this is debatable.

All other refactored tests keep their intent and pass the values they assert on.

</details>

<details><summary>Tool · Sweep tests asserting builder default values they don't pass</summary>

**Command**

```bash
cd ~/Developer/vacature_overview/src_ai_agentic/tests && python3 - <<'EOF'
import re,glob
# For each test method, list default literals asserted while not passed in the method
defaults=['"Acme"','"Coolsingel"','"40"','"3011 AD"','"Rotterdam"','"Backend developer"','"Builds the vacancy API."','"Builds the API."']
for p in glob.glob('**/*Tests.cs',recursive=True):
    if '/obj/' in p: continue
    s=open(p).read()
    for m in re.finditer(r'public (?:async Task|void) (\w+)\(.*?\n    \}\n', s, re.S):
        body=m.group(0)
        asserts=' '.join(l for l in body.splitlines() if 'Assert' in l)
        arr=' '.join(l for l in body.splitlines() if 'Assert' not in l)
        hit=[d for d in defaults if d in asserts and d not in arr]
        if hit: print(p, m.group(1), hit)
EOF
```

**Output**

```
VacancyOverview.Domain.Tests/Companies/CompanyTests.cs Creating_a_company_trims_every_field ['"Acme"', '"Coolsingel"', '"40"', '"3011 AD"', '"Rotterdam"']
VacancyOverview.Domain.Tests/Vacancies/VacancyTests.cs Creating_a_vacancy_trims_every_field ['"Backend developer"', '"Builds the API."']
VacancyOverview.Api.Tests/Companies/CreateAndRetrieveCompanyTests.cs Dispose ['"Acme"', '"Coolsingel"', '"40"', '"3011 AD"', '"Rotterdam"']
VacancyOverview.Api.Tests/Companies/CreateAndRetrieveCompanyTests.cs A_created_company_can_be_retrieved_at_its_location ['"Acme"', '"Coolsingel"', '"40"', '"3011 AD"', '"Rotterdam"']
VacancyOverview.Api.Tests/Companies/CreateAndRetrieveCompanyTests.cs Creating_a_company_trims_every_field ['"Acme"', '"Coolsingel"', '"40"', '"3011 AD"', '"Rotterdam"']
VacancyOverview.Api.Tests/Companies/UpdateCompanyTests.cs A_rejected_update_leaves_the_stored_company_unchanged ['"Acme"', '"Coolsingel"', '"40"', '"3011 AD"', '"Rotterdam"']
VacancyOverview.Api.Tests/Vacancies/CreateAndRetrieveVacancyTests.cs A_created_vacancy_can_be_retrieved_at_its_location ['"Backend developer"']
VacancyOverview.Api.Tests/Vacancies/CreateAndRetrieveVacancyTests.cs Creating_a_vacancy_trims_every_field ['"Backend developer"']
```

</details>

<details><summary>Tool · Sweep Vacancy builder calls missing the companyId/isActive a test is about</summary>

**Command**

```bash
python3 - <<'EOF'
import re,glob
for p in glob.glob('**/*Tests.cs',recursive=True):
    if '/obj/' in p: continue
    s=open(p).read()
    for m in re.finditer(r'public (?:async Task|void) (\w+)\([^)]*\)\n    \{.*?\n    \}\n', s, re.S):
        body=m.group(0); name=m.group(1)
        calls=re.findall(r'(?:Valid\.Vacancy|Requests\.Vacancy|UpdateWith)\(([^;]*?)\)\)?;?', body)
        about=[k for k in ['companyId','isActive'] if k.lower() in name.lower().replace('_','') or (k=='companyId' and re.search('unlink|without_a_company|linked',name,re.I)) or (k=='isActive' and re.search('active',name,re.I))]
        for k in about:
            for c in re.findall(r'(?:Valid\.Vacancy|Requests\.Vacancy|\.UpdateWith)\(([^\n]*)', body):
                if k not in c: print(f'{p}:{name}: call without {k}: {c[:90]}')
EOF
```

**Output**

```
VacancyOverview.Domain.Tests/Vacancies/LinkVacancyToCompanyTests.cs:A_vacancy_created_without_a_company_is_unlinked: call without companyId: );
VacancyOverview.Domain.Tests/Vacancies/LinkVacancyToCompanyTests.cs:Updating_an_unlinked_vacancy_with_a_company_links_it: call without companyId: );
VacancyOverview.Domain.Tests/Vacancies/ActiveVacancyTests.cs:An_unlinked_vacancy_can_be_created_inactive: call without companyId: );
VacancyOverview.Domain.Tests/Vacancies/ActiveVacancyTests.cs:An_unlinked_vacancy_can_be_created_inactive: call without isActive: );
VacancyOverview.Domain.Tests/Vacancies/ActiveVacancyTests.cs:Unlinking_an_active_vacancy_while_keeping_it_active_is_rejected_and_changes_nothing: call without companyId: title: "Frontend developer", isActive: true));
VacancyOverview.Api.Tests/Vacancies/MarkVacancyActiveTests.cs:An_active_vacancy_without_a_company_is_reported_together_with_the_other_failed_fields: call without companyId: title: new string('x', 201), isActive: true));
```

</details>

<details><summary>Tool · Make companyId, isActive and asserted Company values explicit</summary>

**Command**

```bash
python3 - <<'EOF'
import re
def rep_in_method(p, method, a, b):
    s=open(p).read()
    m=re.search(r'public (?:async Task|void) '+method+r'\([^)]*\)\n    \{.*?\n    \}\n', s, re.S)
    body=m.group(0); assert body.count(a)==1,(method,a)
    s=s[:m.start()]+body.replace(a,b)+s[m.end():]; open(p,'w').write(s)
D='VacancyOverview.Domain.Tests/Vacancies/'
rep_in_method(D+'LinkVacancyToCompanyTests.cs','A_vacancy_created_without_a_company_is_unlinked','Valid.Vacancy()','Valid.Vacancy(companyId: null)')
rep_in_method(D+'LinkVacancyToCompanyTests.cs','Updating_an_unlinked_vacancy_with_a_company_links_it','Valid.Vacancy()','Valid.Vacancy(companyId: null)')
rep_in_method(D+'ActiveVacancyTests.cs','An_unlinked_vacancy_can_be_created_inactive','Valid.Vacancy()','Valid.Vacancy(companyId: null, isActive: false)')
rep_in_method(D+'ActiveVacancyTests.cs','Unlinking_an_active_vacancy_while_keeping_it_active_is_rejected_and_changes_nothing','UpdateWith(title: "Frontend developer", isActive: true)','UpdateWith(title: "Frontend developer", companyId: null, isActive: true)')
rep_in_method('VacancyOverview.Api.Tests/Vacancies/MarkVacancyActiveTests.cs','An_active_vacancy_without_a_company_is_reported_together_with_the_other_failed_fields','Requests.Vacancy(title: new string(\'x\', 201), isActive: true)','Requests.Vacancy(title: new string(\'x\', 201), companyId: null, isActive: true)')
# Companies: name the asserted values
EX='Requests.Company(name: "Acme", street: "Coolsingel", houseNumber: "40", postalCode: "3011 AD", city: "Rotterdam")'
p='VacancyOverview.Api.Tests/Companies/CreateAndRetrieveCompanyTests.cs'; s=open(p).read()
for meth in ['Creating_a_valid_company_returns_201_with_the_company_and_its_location','A_created_company_can_be_retrieved_at_its_location']:
    m=re.search(r'public async Task '+meth+r'\(\)\n    \{.*?\n    \}\n', s, re.S); body=m.group(0)
    assert body.count('Requests.Company()')==1, meth
    s=s[:m.start()]+body.replace('Requests.Company()',EX)+s[m.end():]
open(p,'w').write(s)
p='VacancyOverview.Api.Tests/Companies/UpdateCompanyTests.cs'; s=open(p).read()
m=re.search(r'public async Task A_rejected_update_leaves_the_stored_company_unchanged\(\)\n    \{.*?\n    \}\n', s, re.S); print(m.group(0)[:400]); print(re.search(r'private Task<Guid> CreateCompany\(\)[^;]*;',s).group(0))
EOF
```

**Output**

```
public async Task A_rejected_update_leaves_the_stored_company_unchanged()
    {
        var id = await CreateCompany();

        await _client.PutAsJsonAsync($"/companies/{id}", Requests.Company(name: "Acme Holding", street: "Damrak", houseNumber: "1", postalCode: "1012 LG", city: ""));

        var body = await _client.GetFromJsonAsync<JsonElement>($"/companies/{id}");
        Assert.Equal("Acme"
private Task<Guid> CreateCompany() =>
        _client.PostCreatedAsync("/companies", Requests.Company());
```

</details>

<details><summary>Tool · Name the original Company values in the API rejected-update test, run checks</summary>

**Command**

```bash
python3 - <<'EOF'
p='VacancyOverview.Api.Tests/Companies/UpdateCompanyTests.cs'; s=open(p).read()
a='''    public async Task A_rejected_update_leaves_the_stored_company_unchanged()
    {
        var id = await CreateCompany();'''
assert s.count(a)==1
s=s.replace(a,'''    public async Task A_rejected_update_leaves_the_stored_company_unchanged()
    {
        var id = await _client.PostCreatedAsync(
            "/companies",
            Requests.Company(name: "Acme", street: "Coolsingel", houseNumber: "40", postalCode: "3011 AD", city: "Rotterdam"));''')
open(p,'w').write(s)
EOF
cd .. && ./scripts/check.sh 2>&1 | tail -3
```

**Output**

```
Passed!  - Failed:     0, Passed:   112, Skipped:     0, Total:   112, Duration: 5 s - VacancyOverview.Api.Tests.dll (net10.0)
No changes have been made to the model since the last migration.
All checks passed.
```

</details>

<details><summary><b>Subagent report:</b> Standards review round 3 retro PR</summary>

**Standards review of `retro-story-2-environment` (main...HEAD)**

**Hard violations of the development.md builder rule** ("passes the fields it is about and every value it asserts on")

Commit c9f3bf1 set out to fix this, but these tests still assert on builder defaults:
1. **medium**: `Api.Tests/Companies/CreateAndRetrieveCompanyTests.cs`. Both tests call `Requests.Company()` with no arguments, then assert on default values: L22 against L28–33 (`"Acme"`, `"Coolsingel"`, `"40"`, …), and L41 against L49–54.
2. **medium**: `Api.Tests/Companies/UpdateCompanyTests.cs`, `A_rejected_update_leaves_the_stored_company_unchanged`. Setup goes through `CreateCompany()` (L98–99, all defaults), then L72–77 assert those defaults as the "unchanged" values. The domain twin (`CompanyTests` L160) passes them explicitly, so the two are inconsistent.
3. **medium**: `Domain.Tests/Vacancies/ActiveVacancyTests.cs` L84–87. `An_unlinked_vacancy_can_be_created_inactive` calls `Valid.Vacancy()` and asserts `IsActive == false` and `CompanyId == null`. Both values are its subject and both come from defaults. `LinkVacancyToCompanyTests.cs` (domain) L13–15 has the same problem with `CompanyId`.
4. **medium**: `ActiveVacancyTests.cs` L96 calls `vacancy.UpdateWith(title: "Frontend developer", isActive: true)`. The test is about unlinking, but `companyId: null` is left to the default. The API counterpart (`MarkVacancyActiveTests` L137) passes it explicitly.
5. **medium**: `Domain.Tests/Companies/CompanyTests.cs` L20, L137, L150 and L173 still call raw `Company.Create(...)` and `company.Update(...)` with all five arguments. development.md says "Build … Companies … with `Valid`", and a new required field would have to be added at each of these calls. `VacancyTests` L20 uses `Valid` for the same kind of test.

**Judgement calls (same rule, "fields it is about")**

6. **medium**: Private helpers whose parameters are all mandatory make tests pass fields they never assert:
   - `ListCompaniesTests.CreateCompany(name, street, houseNumber, postalCode, city)`: the ordering tests (L33–35, L49–51) pass full addresses.
   - `ListUpdateAndDeleteVacancyTests.CreateVacancy(title, description)`: the delete and case-ordering tests.
   - `VisitorPageTests.CreateVacancy(title, description, …)`: descriptions that are never asserted (L44–45, L57–59, L87, L99–101).
   - The `CreateVacancy` helpers in `LinkVacancyToCompanyTests` (API, L241–242) and `MarkVacancyActiveTests` (L188–189) also make up `description: $"Works as {title}."` instead of leaving it to the builder.

   The smell is Middle Man: each wrapper narrows the builder's optional parameters into required ones. Fix it by giving the helpers optional parameters. This is not the settled one-line `CreateCompany(name)` wrappers.

**Other smells**

7. **low** (Duplicated Code): the cleanup in `MigrationDatabase.Dispose` (delete `_path` plus the `-shm` and `-wal` files) duplicates the cleanup in `PersistenceTests` (L15–17).
8. **low** (inconsistent builders): `Requests.Vacancy` takes `bool isActive`, but `Valid.Vacancy` takes `bool? isActive`. An omitted `isActive` can be expressed in domain tests but not in API tests, which is why bodies get spelled out by hand. That hand-spelling is allowed for shape tests.

**Checked and compliant**
- The hand-spelled bodies with an omitted field are all shape tests, so the rule allows them: `LinkVacancyToCompanyTests` (API) L22 and L137, `MarkVacancyActiveTests` L66 and L84, and `UpdateCompanyTests` L56.
- `MarkVacanciesActiveTests` follows the documented migration-test recipe.
- Error keys use API field names.
- I found no breaches of CODING_STANDARDS.md, the glossary or the ADRs.

Nothing rates high: no real defect, and nothing blocks merge.

</details>

<details><summary>Tool · List create-helper call sites and signatures</summary>

**Command**

```bash
cd ~/Developer/vacature_overview/src_ai_agentic/tests/VacancyOverview.Api.Tests && grep -n "CreateVacancy(\|CreateCompany(" Companies/ListCompaniesTests.cs Vacancies/ListUpdateAndDeleteVacancyTests.cs VisitorPage/VisitorPageTests.cs Vacancies/LinkVacancyToCompanyTests.cs Vacancies/MarkVacancyActiveTests.cs | grep -v "private"; grep -n -A10 "private Task<Guid> Create" VisitorPage/VisitorPageTests.cs Companies/ListCompaniesTests.cs
```

**Output**

```
Companies/ListCompaniesTests.cs:33:        await CreateCompany("Zeta", "Coolsingel", "40", "3011 AD", "Rotterdam");
Companies/ListCompaniesTests.cs:34:        await CreateCompany("Acme", "Damrak", "1", "1012 LG", "Amsterdam");
Companies/ListCompaniesTests.cs:35:        await CreateCompany("Mango", "Neude", "11", "3512 AE", "Utrecht");
Companies/ListCompaniesTests.cs:49:        await CreateCompany("Zeta", "Coolsingel", "40", "3011 AD", "Rotterdam");
Companies/ListCompaniesTests.cs:50:        await CreateCompany("acme", "Damrak", "1", "1012 LG", "Amsterdam");
Companies/ListCompaniesTests.cs:51:        await CreateCompany("Mango", "Neude", "11", "3512 AE", "Utrecht");
Companies/ListCompaniesTests.cs:63:        var id = await CreateCompany("Acme", "Damrak", "1", "1012 LG", "Amsterdam");
VisitorPage/VisitorPageTests.cs:24:        var acme = await CreateCompany("Acme", "Coolsingel", "40", "3011 AD", "Rotterdam");
VisitorPage/VisitorPageTests.cs:25:        await CreateVacancy("Backend developer", "Builds the vacancy API.", acme, isActive: true);
VisitorPage/VisitorPageTests.cs:43:        var acme = await CreateCompany("Acme");
VisitorPage/VisitorPageTests.cs:44:        await CreateVacancy("Backend developer", "Builds the vacancy API.", acme, isActive: true);
VisitorPage/VisitorPageTests.cs:45:        await CreateVacancy("Designer", "Designs the backoffice.", acme, isActive: false);
VisitorPage/VisitorPageTests.cs:56:        var acme = await CreateCompany("Acme");
VisitorPage/VisitorPageTests.cs:57:        await CreateVacancy("Backend developer", "Builds the vacancy API.", acme, isActive: true);
VisitorPage/VisitorPageTests.cs:58:        var initech = await CreateCompany("Initech");
VisitorPage/VisitorPageTests.cs:59:        await CreateVacancy("Designer", "Designs the backoffice.", initech, isActive: false);
VisitorPage/VisitorPageTests.cs:60:        await CreateCompany("Globex");
VisitorPage/VisitorPageTests.cs:70:        var acme = await CreateCompany("Acme");
VisitorPage/VisitorPageTests.cs:71:        await CreateVacancy("Backend developer", "Builds the vacancy API.", acme, isActive: true);
VisitorPage/VisitorPageTests.cs:72:        await CreateVacancy("Tester", "Tests the backoffice.", companyId: null, isActive: false);
VisitorPage/VisitorPageTests.cs:86:            var company = await CreateCompany(name);
VisitorPage/VisitorPageTests.cs:87:            await CreateVacancy("Backend developer", "Builds the vacancy API.", company, isActive: true);
VisitorPage/VisitorPageTests.cs:98:        var acme = await CreateCompany("Acme");
VisitorPage/VisitorPageTests.cs:99:        await CreateVacancy("Tester", "Tests the vacancy API.", acme, isActive: true);
VisitorPage/VisitorPageTests.cs:100:        await CreateVacancy("analyst", "Analyses vacancy requirements.", acme, isActive: true);
VisitorPage/VisitorPageTests.cs:101:        await CreateVacancy("Developer", "Builds the vacancy API.", acme, isActive: true);
VisitorPage/VisitorPageTests.cs:112:        var ac
… (8749 more characters)
```

</details>

**Claude** · 10:11

I'm in round 3 of the review loop. Two items are left: some test helpers force tests to pass fields they never check, and four raw `Company` calls. Fixing them now.

<details><summary>Tool · Check which tests assert addresses or descriptions</summary>

**Command**

```bash
sed -n 20,38p VisitorPage/VisitorPageTests.cs; sed -n 60,75p Companies/ListCompaniesTests.cs; grep -n "description\|Description" Vacancies/ListUpdateAndDeleteVacancyTests.cs Vacancies/LinkVacancyToCompanyTests.cs Vacancies/MarkVacancyActiveTests.cs | grep -i assert
```

**Output**

```
    [Fact]
    public async Task A_company_with_an_active_vacancy_is_shown_with_its_address_and_that_vacancy()
    {
        var acme = await CreateCompany("Acme", "Coolsingel", "40", "3011 AD", "Rotterdam");
        await CreateVacancy("Backend developer", "Builds the vacancy API.", acme, isActive: true);

        var page = await GetPage();

        var company = Assert.Single(page.QuerySelectorAll(".company"));
        Assert.Equal("Acme", TextOf(company, ".company-name"));
        Assert.Equal("Coolsingel", TextOf(company, ".street"));
        Assert.Equal("40", TextOf(company, ".house-number"));
        Assert.Equal("3011 AD", TextOf(company, ".postal-code"));
        Assert.Equal("Rotterdam", TextOf(company, ".city"));
        var vacancy = Assert.Single(company.QuerySelectorAll(".vacancy"));
        Assert.Equal("Backend developer", TextOf(vacancy, ".vacancy-title"));
        Assert.Equal("Builds the vacancy API.", TextOf(vacancy, ".vacancy-description"));
    }
    [Fact]
    public async Task Each_listed_company_has_its_id_and_address()
    {
        var id = await CreateCompany("Acme", "Damrak", "1", "1012 LG", "Amsterdam");

        var body = await _client.GetFromJsonAsync<JsonElement>("/companies");

        var company = Assert.Single(body.EnumerateArray());
        Assert.Equal(id, company.GetProperty("id").GetGuid());
        Assert.Equal("Acme", company.GetProperty("name").GetString());
        var address = company.GetProperty("address");
        Assert.Equal("Damrak", address.GetProperty("street").GetString());
        Assert.Equal("1", address.GetProperty("houseNumber").GetString());
        Assert.Equal("1012 LG", address.GetProperty("postalCode").GetString());
        Assert.Equal("Amsterdam", address.GetProperty("city").GetString());
    }
Vacancies/ListUpdateAndDeleteVacancyTests.cs:76:        Assert.Equal("Builds the backoffice screens.", vacancy.GetProperty("description").GetString());
Vacancies/ListUpdateAndDeleteVacancyTests.cs:88:        Assert.Equal(["description", "title"], await ErrorKeysOf(response));
Vacancies/ListUpdateAndDeleteVacancyTests.cs:91:        Assert.Equal("Builds the vacancy API.", vacancy.GetProperty("description").GetString());
Vacancies/ListUpdateAndDeleteVacancyTests.cs:102:        Assert.Equal(["description", "isActive", "title"], await ErrorKeysOf(response));
```

</details>

<details><summary>Tool · Read the multi-line Visitor page create calls</summary>

**Command**

```bash
sed -n 108,150p VisitorPage/VisitorPageTests.cs
```

**Output**

```
    [Fact]
    public async Task Markup_in_company_and_vacancy_content_is_shown_as_text()
    {
        var acme = await CreateCompany(
            "<b>Acme</b>",
            "<i>Coolsingel</i>",
            "<u>40</u>",
            "<q>301</q>",
            "<em>Rotterdam</em>");
        await CreateVacancy(
            "<h1>Developer</h1>",
            "<script>alert('x')</script> & more",
            acme,
            isActive: true);

        var page = await GetPage();

        Assert.Empty(page.QuerySelectorAll("script, b, i, u, q, em, .vacancy h1"));
        var company = Assert.Single(page.QuerySelectorAll(".company"));
        Assert.Equal("<b>Acme</b>", TextOf(company, ".company-name"));
        Assert.Equal("<i>Coolsingel</i>", TextOf(company, ".street"));
        Assert.Equal("<u>40</u>", TextOf(company, ".house-number"));
        Assert.Equal("<q>301</q>", TextOf(company, ".postal-code"));
        Assert.Equal("<em>Rotterdam</em>", TextOf(company, ".city"));
        Assert.Equal("<h1>Developer</h1>", TextOf(company, ".vacancy-title"));
        Assert.Equal("<script>alert('x')</script> & more", TextOf(company, ".vacancy-description"));
    }

    [Fact]
    public async Task Line_breaks_in_a_vacancy_description_are_kept()
    {
        var acme = await CreateCompany("Acme");
        await CreateVacancy(
            "Developer",
            "First line\nSecond <b>line</b>\r\nThird line",
            acme,
            isActive: true);

        var page = await GetPage();

        var description = Assert.Single(page.QuerySelectorAll(".vacancy-description"));
        Assert.Equal(2, description.QuerySelectorAll("br").Length);
```

</details>

<details><summary>Tool · Let create helpers take only the fields each test is about</summary>

**Command**

```bash
python3 - <<'EOF'
import re
def edit(p,f):
    s=open(p).read(); n=f(s); assert n!=s,p; open(p,'w').write(n)
# VisitorPage: overload without description; drop unasserted descriptions
def vp(s):
    s=s.replace('''    private Task<Guid> CreateVacancy(string title, string description, Guid? companyId, bool isActive) =>''','''    private Task<Guid> CreateVacancy(string title, Guid? companyId, bool isActive) =>
        _client.PostCreatedAsync("/vacancies", Requests.Vacancy(title: title, companyId: companyId, isActive: isActive));

    private Task<Guid> CreateVacancy(string title, string description, Guid? companyId, bool isActive) =>''')
    lines=s.split('\n'); keep={25}
    for i,l in enumerate(lines,1):
        if i in keep: continue
        lines[i-1]=re.sub(r'CreateVacancy\(("[^"]*"), "(?:[^"\\]|\\.)*", ',r'CreateVacancy(\1, ',l) if 'First line' not in l else l
    return '\n'.join(lines)
edit('VisitorPage/VisitorPageTests.cs',vp)
# ListCompanies: ordering tests pass names only
def lc(s):
    s=re.sub(r'CreateCompany\(("(?:Zeta|Acme|acme|Mango)"), "[^"]*", "[^"]*", "[^"]*", "[^"]*"\);\n(?!\n        var body = await _client.GetFromJsonAsync<JsonElement>\("/companies"\);\n\n        var company = Assert.Single)',r'CreateCompany(\1);\n',s)
    s=s.replace('''    private Task<Guid> CreateCompany(string name, string street''','''    private Task<Guid> CreateCompany(string name) =>
        _client.PostCreatedAsync("/companies", Requests.Company(name: name));

    private Task<Guid> CreateCompany(string name, string street''')
    return s
edit('Companies/ListCompaniesTests.cs',lc)
# ListUpdateAndDelete: drop descriptions except the rejected-update test (line 82)
def lu(s):
    s=s.replace('''    private Task<Guid> CreateVacancy(string title, string description) =>''','''    private Task<Guid> CreateVacancy(string title) =>
        _client.PostCreatedAsync("/vacancies", Requests.Vacancy(title: title));

    private Task<Guid> CreateVacancy(string title, string description) =>''')
    lines=s.split('\n')
    for i,l in enumerate(lines,1):
        if i==82: continue
        lines[i-1]=re.sub(r'CreateVacancy\(("[^"]*"), "[^"]*"\)',r'CreateVacancy(\1)',l)
    return '\n'.join(lines)
edit('Vacancies/ListUpdateAndDeleteVacancyTests.cs',lu)
for p in ['Vacancies/LinkVacancyToCompanyTests.cs','Vacancies/MarkVacancyActiveTests.cs']:
    edit(p,lambda s: s.replace(', description: $"Works as {title}."',''))
EOF
grep -n "CreateVacancy(\"[^\"]*\", \"" VisitorPage/VisitorPageTests.cs Vacancies/ListUpdateAndDeleteVacancyTests.cs; grep -n "CreateCompany(" Companies/ListCompaniesTests.cs
```

**Output**

```
VisitorPage/VisitorPageTests.cs:25:        await CreateVacancy("Backend developer", "Builds the vacancy API.", acme, isActive: true);
VisitorPage/VisitorPageTests.cs:164:        await CreateVacancy("Developer", "First line\rSecond line\rThird line", acme, isActive: true);
Vacancies/ListUpdateAndDeleteVacancyTests.cs:82:        var id = await CreateVacancy("Backend developer", "Builds the vacancy API.");
33:        await CreateCompany("Zeta");
34:        await CreateCompany("Acme");
35:        await CreateCompany("Mango");
49:        await CreateCompany("Zeta");
50:        await CreateCompany("acme");
51:        await CreateCompany("Mango");
63:        var id = await CreateCompany("Acme", "Damrak", "1", "1012 LG", "Amsterdam");
77:    private Task<Guid> CreateCompany(string name) =>
80:    private Task<Guid> CreateCompany(string name, string street, string houseNumber, string postalCode, string city) =>
```

</details>

<details><summary>Tool · Route the remaining raw Company calls through Valid, run checks</summary>

**Command**

```bash
cd ~/Developer/vacature_overview/src_ai_agentic/tests && python3 - <<'EOF'
import re
p='VacancyOverview.Domain.Tests/Companies/CompanyTests.cs'; s=open(p).read()
def split_top(a):
    out=[];d=0;cur='';q=False;i=0
    while i<len(a):
        c=a[i]
        if c=='"' and a[i-1]!='\\': q=not q
        if not q:
            if c in '(': d+=1
            if c in ')': d-=1
            if c==',' and d==0: out.append(cur.strip()); cur=''; i+=1; continue
        cur+=c; i+=1
    out.append(cur.strip()); return out
names=['name','street','houseNumber','postalCode','city']
def conv(m):
    head=m.group(1); args=split_top(m.group(2))
    assert len(args)==5
    named=', '.join(f'{n}: {v}' for n,v in zip(names,args))
    return ('Valid.Company(' if head=='Company.Create' else 'company.UpdateWith(')+named+')'
s2=re.sub(r'(Company\.Create|company\.Update)\(((?:[^()]|\([^()]*\))*)\)', conv, s)
open(p,'w').write(s2)
EOF
grep -n "Valid.Company(name: \|UpdateWith(name" VacancyOverview.Domain.Tests/Companies/CompanyTests.cs | head; grep -c "Company.Create(\|company.Update(" VacancyOverview.Domain.Tests/Companies/CompanyTests.cs; cd .. && ./scripts/check.sh 2>&1 | tail -3
```

**Output**

```
20:        var company = Valid.Company(name: "  Acme ", street: " Coolsingel ", houseNumber: " 40 ", postalCode: " 3011 AD ", city: " Rotterdam\t");
36:            () => Valid.Company(name: blank));
83:        "name" => Valid.Company(name: value),
137:        company.UpdateWith(name: " Acme Holding ", street: " Damrak ", houseNumber: " 1 ", postalCode: " 1012 LG ", city: " Amsterdam ");
150:            () => company.UpdateWith(name: " ", street: null, houseNumber: new string('x', 11), postalCode: "", city: new string('x', 101)));
160:        var company = Valid.Company(name: "Acme", street: "Coolsingel", houseNumber: "40", postalCode: "3011 AD", city: "Rotterdam");
163:            () => company.UpdateWith(name: "Acme Holding", street: "Damrak", houseNumber: "1", postalCode: "1012 LG", city: " "));
173:            () => Valid.Company(name: " ", street: null, houseNumber: new string('x', 11), postalCode: "", city: new string('x', 101)));
0
--- End of stack trace from previous location ---

Failed!  - Failed:     1, Passed:   111, Skipped:     0, Total:   112, Duration: 5 s - VacancyOverview.Api.Tests.dll (net10.0)
```

</details>

<details><summary>Tool · Show the failing API test</summary>

**Command**

```bash
dotnet test tests/VacancyOverview.Api.Tests --nologo --no-build 2>&1 | grep -E "\[FAIL\]|Assert|Expected|Actual|at VacancyOverview" | head -10
```

**Output**

```
[xUnit.net 00:00:04.19]     VacancyOverview.Api.Tests.Vacancies.ListUpdateAndDeleteVacancyTests.Listing_vacancies_returns_every_vacancy_ordered_by_title [FAIL]
   Assert.Equal() Failure: Collections differ
Expected: <generated>                                                              [Tuple (a8a4034f-b981-480e-85c4-41d4f2e17c71, "Analyst", "Analyses vacancy requirements."), Tuple (32abe7d4-fe78-4fcd-8ed4-9e1fa921e46e, "Developer", "Builds the vacancy API."), Tuple (569a910c-04ac-4cf1-a9b2-4a8063f695ef, "Tester", "Tests the vacancy API.")]
Actual:   IEnumerableSelectIterator<JsonElement, ValueTuple<Guid, string, string>> [Tuple (a8a4034f-b981-480e-85c4-41d4f2e17c71, "Analyst", "Builds the vacancy API."), Tuple (32abe7d4-fe78-4fcd-8ed4-9e1fa921e46e, "Developer", "Builds the vacancy API."), Tuple (569a910c-04ac-4cf1-a9b2-4a8063f695ef, "Tester", "Builds the vacancy API.")]
     at VacancyOverview.Api.Tests.Vacancies.ListUpdateAndDeleteVacancyTests.Listing_vacancies_returns_every_vacancy_ordered_by_title() in ~/Developer/vacature_overview/src_ai_agentic/tests/VacancyOverview.Api.Tests/Vacancies/ListUpdateAndDeleteVacancyTests.cs:line 41
```

</details>

**Claude** · 10:12

The ordering test checks descriptions too, so I'm putting them back there.

<details><summary>Tool · Restore asserted descriptions and rerun checks</summary>

**Command**

```bash
python3 - <<'EOF'
p='tests/VacancyOverview.Api.Tests/Vacancies/ListUpdateAndDeleteVacancyTests.cs'; s=open(p).read()
a='''        var tester = await CreateVacancy("Tester");
        var analyst = await CreateVacancy("Analyst");
        var developer = await CreateVacancy("Developer");'''
assert a in s
s=s.replace(a,'''        var tester = await CreateVacancy("Tester", "Tests the vacancy API.");
        var analyst = await CreateVacancy("Analyst", "Analyses vacancy requirements.");
        var developer = await CreateVacancy("Developer", "Builds the vacancy API.");''')
open(p,'w').write(s)
EOF
./scripts/check.sh 2>&1 | tail -3
```

**Output**

```
Passed!  - Failed:     0, Passed:   112, Skipped:     0, Total:   112, Duration: 5 s - VacancyOverview.Api.Tests.dll (net10.0)
No changes have been made to the model since the last migration.
All checks passed.
```

</details>

<details><summary>Tool · Re-sweep for asserted values hidden in builder defaults</summary>

**Command**

```bash
cd ~/Developer/vacature_overview/src_ai_agentic/tests && python3 - <<'EOF'
import re,glob
defaults=['"Acme"','"Coolsingel"','"40"','"3011 AD"','"Rotterdam"','"Backend developer"','"Builds the vacancy API."','"Builds the API."']
for p in glob.glob('**/*Tests.cs',recursive=True):
    if '/obj/' in p: continue
    s=open(p).read()
    for m in re.finditer(r'public (?:async Task|void) (\w+)\([^)]*\)\n    \{.*?\n    \}\n', s, re.S):
        body=m.group(0)
        asserts=' '.join(l for l in body.splitlines() if 'Assert' in l)
        arr=' '.join(l for l in body.splitlines() if 'Assert' not in l)
        hit=[d for d in defaults if d in asserts and d not in arr and d.strip('"') not in arr]
        if hit: print(p, m.group(1), hit)
EOF
```

**Output**

```
VacancyOverview.Api.Tests/Vacancies/CreateAndRetrieveVacancyTests.cs Creating_a_valid_vacancy_returns_201_with_the_vacancy_and_its_location ['"Backend developer"']
VacancyOverview.Api.Tests/Vacancies/CreateAndRetrieveVacancyTests.cs A_created_vacancy_can_be_retrieved_at_its_location ['"Backend developer"']
```

</details>

**Claude** · 10:12

The two remaining hits are false positives: both tests use a class helper that names the title explicitly. Committing and starting round 4.

<details><summary>Tool · Commit and push round 3 fixes</summary>

**Command**

```bash
cd ~/Developer/vacature_overview && git add -A src_ai_agentic && git commit -q -F - <<'EOF'
Pass each test's subject and asserted values, and only those

Review round 3: name the companyId/isActive a test is about and the
Company values it asserts on, give create helpers overloads so tests skip
fields they never check, and route the last raw Company calls through Valid.

Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
EOF
git push -q && git log --oneline -1
```

**Output**

```
7474b25 Pass each test's subject and asserted values, and only those
Shell cwd was reset to ~/Developer/vacature_overview/src_ai_agentic
```

</details>

<details><summary>Tool · Subagent: Standards review round 4 retro PR</summary>

**Prompt**

```
You are the Standards reviewer. Read-only: do not edit, commit or check out anything.

Repo git root: ~/Developer/vacature_overview (work inside `src_ai_agentic/`); branch `retro-story-2-environment` is checked out.
Diff: `git diff main...HEAD`. Commits: `git log main..HEAD --oneline` (67ad3fc builders, 127d29f MigrationDatabase + backfill test, 825654a review decisions, then review fixes 4f0746f, c9f3bf1, 7474b25).

Settled (don't re-raise): field-name→builder switches repeated across test files; `MigrationDatabase.Scalar` takes raw SQL, the backfill test interpolates constant titles, Execute/Scalar repeat connection setup, and its file cleanup mirrors PersistenceTests; `MigrationDatabase` lives in the API test project; `Requests.Vacancy` always sends `companyId` (omission covered by LinkVacancyToCompanyTests' "created without a company id" test) and takes `bool isActive` while `Valid.Vacancy` takes `bool?` (omitted isActive is tested with hand-written shape bodies); `PostCreatedAsync` requires 201 and sits in `Requests`; `Valid.UpdateWith` restates the create defaults, and VisitorPageTests.CreateCompany restates Company defaults; one-line create wrappers (including overloads with and without description/address) in several test classes; `UpdateVacancyTests.ExistingVacancy()` pass-through kept for its name; a test may pass a title or name it uses only to identify the row; development.md wording is a paragraph.

Standards sources (under src_ai_agentic/): `CODING_STANDARDS.md`, `CLAUDE.md`, `docs/agents/development.md` (note its rule: "A test passes the fields it is about and every value it asserts on, and leaves the rest to the builder"; a class-level helper like `ValidVacancy()` that names values counts as passing them), `docs/agents/domain.md`, `GLOSSARY.md`, ADRs `docs/adr/0001`–`0004`.

Smell baseline (Fowler ch.3; a documented repo standard overrides it; always judgement calls):
- Mysterious Name → rename. - Duplicated Code → extract. - Feature Envy → move method to its data. - Data Clumps → bundle into a type. - Primitive Obsession → own type. - Repeated Switches → polymorphism/shared map. - Shotgun Surgery → gather. - Divergent Change → split. - Speculative Generality → delete. - Message Chains → hide behind one method. - Middle Man → cut it. - Refused Bequest → composition.

Severity: high = a real defect, or a breach that blocks merge. medium = worth fixing before merge: a documented-standard breach (including the development.md builder rule: a test relying on a builder default for the value it is about or asserts on), or a smell with a concrete maintenance cost. low = cosmetic or debatable.

Brief: Report, per file/hunk where relevant, (a) every place the diff violates a documented standard: cite the standard (file + the rule); and (b) any baseline smell you spot: name it and quote the hunk. Distinguish hard violations from judgement calls. Skip anything tooling enforces (scripts/check.sh). Rate every finding high, medium or low. Under 
… (10 more characters)
```

</details>

<details><summary>Tool · Subagent: Spec review round 4 retro PR</summary>

**Prompt**

```
You are the Spec reviewer. Read-only: do not edit, commit or check out anything.

Repo git root: ~/Developer/vacature_overview (work inside `src_ai_agentic/`); branch `retro-story-2-environment` is checked out.
Diff: `git diff main...HEAD`. Commits: `git log main..HEAD --oneline` (67ad3fc, 127d29f, 825654a, then review fixes 4f0746f, c9f3bf1, 7474b25).

Spec (approved retro items; no spec file):
1. "Add small test helpers, one per test project: one that builds a valid Vacancy request body (API tests); one that creates a valid Vacancy (domain tests). Each takes overrides for the field a test cares about. Add one line to docs/agents/development.md → API tests." (Companies covered too; hand-written bodies kept where the test is about the body's shape. The rule, sharpened in review: a test passes the fields it is about and every value it asserts on, and leaves the rest to the builder; a class-level helper that names values counts as passing them.)
3. "Add a small helper to the API test project that migrates a file database up to a named migration, seeds rows with raw SQL, applies the rest of the migrations, and lets the test assert on the result. Then add a line to development.md → Migrations." The Story 2 backfill (linked Vacancy → active, unlinked → inactive) is the first such test.
Plus: record the Story 2 findings deliberately left unfixed in a `## Review decisions` section of `src_ai_agentic/.scratch/show-companies-with-active-vacancies/spec.md`.

Settled (don't re-raise): development.md wording is a paragraph; `Valid.UpdateWith` and `Requests.PostCreatedAsync` (requires 201) were added beyond the literal ask; `Requests.Vacancy` always sends `companyId` (omission still covered); UpdateVacancyTests' max-length tests change one field instead of two; tests may start from a default unlinked Vacancy as a precondition when they assert only values they pass; a test may pass a title or name used only to identify a row.

Severity: high = a real defect, or a breach that blocks merge. medium = worth fixing before merge: a spec requirement missed or wrongly met, a test whose intent changed, or a test relying on a builder default for the value it is about or asserts on. low = cosmetic or debatable.

Brief: Report: (a) requirements the spec asked for that are missing or partial; (b) behaviour in the diff that wasn't asked for (scope creep); (c) requirements that look implemented but where the implementation looks wrong (including any test whose intent changed in the refactor). Quote the spec line for each finding. Rate every finding high, medium or low. Under 400 words.
```

</details>

**Claude** · 10:12

Round 3 had seven medium findings across both reviewers. All are fixed and pushed as `7474b25`, and `scripts/check.sh` passes. The fixes:
- Several tests now name the `companyId`, `isActive` or Company values they actually check.
- The create helpers have overloads, so a test can leave out fields it never checks.
- The last four raw Company calls in the domain tests now go through `Valid`.

The test suite caught one of my own slips: one ordering test does check descriptions, so I kept them in that test.

Round 4 of the review is running now.

<details><summary><b>Subagent report:</b> Spec review round 4 retro PR</summary>

**Spec review: `main...HEAD` (retro Story 2 environment)**

I found nothing missing, no scope creep beyond what was settled, and no test whose intent changed. Only two low findings.

**(a) Missing or partial requirements: none**
- Item 1, *"one that builds a valid Vacancy request body (API tests); one that creates a valid Vacancy (domain tests). Each takes overrides…"*: met. `tests/VacancyOverview.Api.Tests/Requests.cs` and `tests/VacancyOverview.Domain.Tests/Valid.cs` cover Vacancy and Company. Bodies are still hand-written only where the body's shape is the point: the omitted `companyId` and `isActive` in `LinkVacancyToCompanyTests` and `MarkVacancyActiveTests`, and the empty `{}` body. The `development.md → API tests` paragraph is present.
- Item 3, *"migrates a file database up to a named migration, seeds rows with raw SQL, applies the rest… assert on the result"*: met. `MigrationDatabase.cs` has `MigrateTo`, `Execute`, `MigrateToLatest` and `Scalar`. `Migrations/MarkVacanciesActiveTests.cs` migrates to `LinkVacanciesToCompanies`, which is the migration just before `MarkVacanciesActive`, then checks linked → 1 and unlinked → 0. The `development.md → Migrations` line is present.
- *"record the Story 2 findings deliberately left unfixed in a `## Review decisions` section"*: met. The section has 7 bullets in `.scratch/show-companies-with-active-vacancies/spec.md`.

**(b) Scope creep: none outside the settled items**
- **Low:** Two class-level helpers keep their own copy of the builder's default values: `CreateCompany` in `VisitorPageTests` (defaults "Coolsingel", "40", "3011 AD", "Rotterdam") and the extra `CreateCompany`/`CreateVacancy` overloads in `ListCompaniesTests`, `ListUpdateAndDeleteVacancyTests` and `VisitorPageTests`. The settled rule allows this ("a class-level helper that names values counts as passing them"). Still, the address defaults are now written in two places.

**(c) Implemented, but looks wrong: nothing of medium or high severity**
I checked every test that asserts on a value against what it passes:
- The VisitorPage address and description test passes all of its values.
- The ListUpdateAndDelete listing and rejected-update tests use the `(title, description)` overload.
- CreateAndRetrieveVacancy's `ValidVacancy()` names the description it asserts.
- The rejected-update tests (Company in the API and domain, Vacancy in the domain, `ActiveVacancyTests`) pass the values they later assert as unchanged.
- The Invalid-input tests that now leave `city` or `houseNumber` to the builder only assert on error keys, so their intent is the same.
- **Low:** The doc comments on `Requests` and `Valid` say *"A test passes only the fields it is about"*. That is the old wording, without the sharpened *"and every value it asserts on"* that `development.md` now has. The comments and the doc disagree slightly.

Files reviewed (under `~/Developer/vacature_overview/src_ai_agentic/`):
- `tests/VacancyOverview.Api.Tests/Requests.cs`
- `tests/VacancyOverview.Api.Tests/MigrationDatabase.cs`
- `tests/VacancyOverview.Api.Tests/Migrations/MarkVacanciesActiveTests.cs`
- `tests/VacancyOverview.Domain.Tests/Valid.cs`
- `docs/agents/development.md`
- `.scratch/show-companies-with-active-vacancies/spec.md`
- all refactored test classes

</details>

**Claude** · 10:13

The spec review for round 4 is clean: no medium or high findings, just two low ones. I'm waiting for the standards review before deciding whether to merge.

<details><summary><b>Subagent report:</b> Standards review round 4 retro PR</summary>

**Standards review of `main...HEAD` (src_ai_agentic)**

**Hard violations: none found.**

I checked every assertion in the diff against builder defaults ("Acme", "Coolsingel", "40", "3011 AD", "Rotterdam", "Backend developer", "Builds the (vacancy) API.") to test the development.md rule: "A test passes the fields it is about and every value it asserts on". Each one has its value passed, either inline or through a class-level helper. Examples:
- `UpdateCompanyTests` rejected-update test: all five fields are passed.
- `ListUpdateAndDeleteVacancyTests` invalid-update test: uses the `CreateVacancy(title, description)` overload.
- `VisitorPageTests` first test: uses the 4-arg overloads.
- Domain `CompanyTests.A_rejected_update_leaves_the_company_unchanged` and `UpdateVacancyTests.A_rejected_update_leaves_the_vacancy_unchanged`: pass everything they assert.
- `MarkVacancyActiveTests:94` and Api `LinkVacancyToCompanyTests:159/215`: pass their title or name.

The other documented rules also hold:
- **CODING_STANDARDS:** the mixed-case ordering tests and the per-field HTTP tests are intact.
- **development.md:** the migration-test paragraph matches `MarkVacanciesActiveTests`.
- **GLOSSARY:** terms are used correctly ("Companies and Vacancies", "Active Vacancy").

**Judgement calls**

1. **low (cosmetic ordering).** In `tests/VacancyOverview.Domain.Tests/Vacancies/UpdateVacancyTests.cs`, the private helper `UpdateField(Vacancy, string, string)` is placed between the `[Theory]` methods and `Every_failed_field_is_reported_together`. Every other test class in the diff puts its helpers at the bottom.

2. **low (latent trap, Fowler "Mysterious Name"/hidden side effect).** In `Valid.cs`, `UpdateWith(this Vacancy …, Guid? companyId = null, bool? isActive = false)` means an update that doesn't mention `companyId` silently unlinks the Vacancy. No current test is affected, because every test that needs the link passes it, e.g. `vacancy.UpdateWith(title: "Frontend developer", companyId: Acme, isActive: null)`. A future rejected-update test could still pick up a spurious `companyId` error. This is separate from the settled point about restating defaults; it's about the name not signalling the unlink. A one-line doc remark would be enough.

3. **low (cosmetic inconsistency).** The default descriptions differ between the two builders:
   - `Requests.Vacancy`: `"Builds the vacancy API."`
   - `Valid.Vacancy`: `"Builds the API."`

   Nothing relies on them (as the rule intends), but aligning them would avoid confusion when copying between test projects.

4. **low (cosmetic).** Some `(string?)null` casts are now redundant because the builder parameters are already `string?`:
   - `CreateAndRetrieveCompanyTests`: `Requests.Company(name: "   ", street: "", houseNumber: new string('9', 11), postalCode: (string?)null)`
   - `UpdateCompanyTests`: `Requests.Company(name: new string('x', 201), street: " ", postalCode: (string?)null, city: …)`

No other smells beyond the settled items: no Feature Envy, Data Clumps (the builders resolve the old ones), Middle Man or Speculative Generality in `Requests`, `Valid` or `MigrationDatabase`.

</details>

<details><summary>Tool · Check CI runs and mergeability for PR 4</summary>

**Command**

```bash
cd ~/Developer/vacature_overview && gh run list --branch retro-story-2-environment --limit 4 --json headSha,event,status,conclusion -q '.[] | "\(.headSha[0:7]) \(.event) \(.status) \(.conclusion)"'; git rev-parse --short HEAD; gh pr view 4 --json mergeable,mergeStateStatus; git log --oneline -1 origin/main
```

**Output**

```
7474b25 pull_request completed success
7474b25 push in_progress 
c9f3bf1 pull_request completed success
c9f3bf1 push completed success
7474b25
{"mergeStateStatus":"CLEAN","mergeable":"MERGEABLE"}
8b38d92 Merge pull request #1 from AnandSie/claude/bold-cray-vmo5rw
Shell cwd was reset to ~/Developer/vacature_overview/src_ai_agentic
```

</details>
