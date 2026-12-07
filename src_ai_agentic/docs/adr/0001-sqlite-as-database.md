# SQLite as the database

The story leaves the database open ("een database naar keuze"). We use SQLite through EF Core: it needs no server or Docker, the file is created when the app first runs, and integration tests get a fast, isolated real database. We gave up the closer-to-production behaviour of PostgreSQL or SQL Server. Because all access goes through EF Core, switching providers later is mostly a configuration and migrations change.
