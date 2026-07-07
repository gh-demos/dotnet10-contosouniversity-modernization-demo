# 04-final-validation: Full solution build validation and post-upgrade documentation

### 04-final-validation: Full solution build validation and post-upgrade documentation

Build the full solution (`dotnet build ContosoUniversity.sln`) and resolve any remaining compilation errors not caught during migration. Run `dotnet run` on `ContosoUniversity.Web` and verify that the application starts and key routes return expected responses: student index, course index, instructor index, department list, home page, and notifications page. Verify EF Core migrations apply cleanly against a LocalDB instance. If any test projects exist, run them against the migrated solution.

Document deferred and post-upgrade items for the team: (1) MSMQ runtime behavior requires a Windows MSMQ service installation for full integration testing — document whether to keep MSMQ or migrate to Azure Service Bus/RabbitMQ as a follow-up; (2) Any `System.Web.Adapters` compatibility shims that should be replaced with native ASP.NET Core equivalents in a follow-up iteration; (3) **The old `ContosoUniversity` project is intentionally NOT deleted** — this is a post-upgrade step for the team to perform after confirming production readiness of `ContosoUniversity.Web`. The agent will update any references that pointed to the old project but will not delete the project file.

**Done when**: `dotnet build` completes with 0 errors; `ContosoUniversity.Web` starts and key navigation routes respond correctly; EF Core migrations apply; deferred items and post-upgrade steps are documented; migration is considered complete.
