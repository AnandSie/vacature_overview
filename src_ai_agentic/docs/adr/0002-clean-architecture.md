# Clean Architecture despite a CRUD-sized first story

Story 1 is plain CRUD, which a single Web API project could handle with less code. We chose a layered Clean Architecture (Domain, Application, Infrastructure, API as separate projects, with dependencies pointing inward) on purpose, so the solution can grow with later stories without restructuring. The extra pass-through code in Story 1 is an accepted cost; don't collapse the layers to "simplify" it.
