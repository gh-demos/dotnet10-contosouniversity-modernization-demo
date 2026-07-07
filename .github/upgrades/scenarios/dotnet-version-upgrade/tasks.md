# Tasks

## ContosoUniversity Upgrade to .NET 10

| ID | Task | Status |
|----|------|--------|
| 01-prerequisites | Verify SDK and upgrade environment | ✅ |
| 02-scaffold-contosouniversity-web | Scaffold new ASP.NET Core 10 project | ✅ |
| 03-migrate-contosouniversity-web | Migrate all web assets to ASP.NET Core | 🔄 |
| 03.01-data-models | Migrate data layer, models, and EF Core upgrade to 10.x | 🔲 |
| 03.02-services | Migrate Services: LoggingService and NotificationService (MSMQ) | 🔲 |
| 03.03-controllers | Migrate all 7 controllers from System.Web.Mvc to ASP.NET Core MVC | 🔲 |
| 03.04-views-static | Migrate Razor views, layouts, and static assets to wwwroot | 🔲 |
| 03.05-startup-config | Replace Global.asax, routing, configuration, and cleanup | 🔲 |
| 04-final-validation | Full solution build validation and post-upgrade documentation | 🔲 |
