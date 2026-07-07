# Upgrade Plan: ContosoUniversity to .NET 10

## Selected Strategy
**All-At-Once** with **Side-by-Side Web Migration**
**Rationale**: Single-project solution (1 project: `ContosoUniversity.csproj`, ASP.NET MVC 5 / .NET Framework 4.8). All-at-once is the correct strategy for single-project solutions. Side-by-side is the selected Project Approach because of the high-risk nature of the ASP.NET Framework → ASP.NET Core migration: 63 binary-incompatible APIs, 29 source-incompatible APIs, MSMQ dependencies, System.Web removal, Global.asax replacement, and bundling/routing overhaul.

**Projects in scope**: `ContosoUniversity` (old-style WAP csproj, not converted — web projects are excluded from SDK-style conversion when using side-by-side approach)

---

### 01-prerequisites: Verify SDK and upgrade environment

Confirm that the .NET 10 SDK is installed and accessible on the development machine (`dotnet --version` should report `10.x`). Verify that the existing `ContosoUniversity` solution loads and that the baseline build state on .NET Framework 4.8 is documented before any changes are made. Identify all tooling dependencies: Visual Studio 2022 or later (for SDK-style project support), .NET 10 workloads, and Entity Framework Core CLI tools.

The project has 6 **mandatory** binding redirect conflicts in `Web.config` (Newtonsoft.Json, System.Threading.Tasks.Extensions, System.ComponentModel.Annotations, System.Runtime.CompilerServices.Unsafe, System.Memory, Microsoft.Data.SqlClient) that currently cause MSB3836 build warnings and will be removed entirely as part of the migration (SDK-style projects do not use binding redirects). Review `packages.config` (45 packages) and `Web.config` for environment-specific configuration that must be preserved in `appsettings.json`. Capture the current connection string format (LocalDB) and any application settings used by `System.Configuration.ConfigurationManager`.

**Done when**: .NET 10 SDK confirmed installed (`dotnet --version` → `10.x`); baseline build state documented; binding redirect inventory confirmed (6 mandatory, 6 potential); connection strings and app settings catalogued for migration to `appsettings.json`.

---

### 02-scaffold-contosouniversity-web: Scaffold new ASP.NET Core 10 project

Create a new SDK-style ASP.NET Core 10 web project named `ContosoUniversity.Web` (targeting `net10.0`) alongside the existing `ContosoUniversity` project in the same solution folder. Add the new project to `ContosoUniversity.sln`. The old project remains live and unmodified throughout the entire migrate phase — side-by-side means the legacy MVC 5 app continues to exist as the fallback.

Configure the essential project structure: `Program.cs` with middleware pipeline, `appsettings.json` with connection strings (migrated from `Web.config`), and `appsettings.Development.json`. Add the following packages to the new project: `Microsoft.AspNetCore.SystemWebAdapters` (confirmed option: Use System.Web Adapters — enables incremental migration of code dependent on `System.Web.HttpContext` and related types), `Microsoft.Windows.Compatibility` (confirmed option: Windows Compatibility Pack — required for `System.Messaging.MessageQueue` and related MSMQ APIs used in `NotificationService`), and `Microsoft.EntityFrameworkCore.SqlServer` 10.0.x (upgrading from 3.1.32). Set `<Nullable>disable</Nullable>` in the new project file (confirmed option: Leave Disabled). Set up a YARP reverse proxy stub (`Microsoft.ReverseProxy`) or configure the new project to handle all routes and proxy unimplemented routes to the legacy app during incremental migration.

**Done when**: `ContosoUniversity.Web` project created, added to solution, builds successfully targeting `net10.0`; `Program.cs` has basic ASP.NET Core MVC middleware registered; `Microsoft.AspNetCore.SystemWebAdapters`, `Microsoft.Windows.Compatibility`, and EF Core 10 packages referenced; nullable disabled; connection string in `appsettings.json`; project runs and returns a stub 200 response.

---

### 03-migrate-contosouniversity-web: Migrate all web assets to ASP.NET Core

Migrate all code assets from the old `ContosoUniversity` project into `ContosoUniversity.Web`. This is the core migration task and will be broken into subtasks at execution time. The following areas are in scope (all within the single `ContosoUniversity` project):

**Data layer & EF Core upgrade**: Migrate `Data/SchoolContext.cs`, `Data/DbInitializer.cs`, `Data/SchoolContextFactory.cs`, and `PaginatedList.cs` to the new project. Upgrade EF Core from 3.1.32 to 10.0.x — the project already uses EF Core (not EF6), so this is a version upgrade rather than a framework rewrite. However, EF Core 3.1 → 10.0 spans 7 major versions with breaking changes in DbContext configuration, lazy loading, and migration tooling. Also upgrade all `Microsoft.Extensions.*` packages from 3.1.32 to 10.0.x. Register `SchoolContext` in the new DI container in `Program.cs`.

**Models & view models**: Migrate `Models/` (Student, Instructor, Course, Department, Enrollment, CourseAssignment, OfficeAssignment, Person, Notification) and `Models/SchoolViewModels/` to the new project. No major API incompatibilities expected in POCO models, but verify `System.ComponentModel.Annotations` attributes (now inbox in .NET 10, remove the standalone package reference).

**Services**: Migrate `Services/LoggingService.cs` and `Services/NotificationService.cs`. The `NotificationService` is the highest-risk file — it uses `System.Messaging.MessageQueue`, `System.Messaging.MessageQueueAccessRights`, `System.Messaging.Message`, `System.Messaging.XmlMessageFormatter`, and related types (59 binary-incompatible API issues, 64.1% of all project API issues). With `Microsoft.Windows.Compatibility` added in the scaffold task, these MSMQ types become available. Verify that `MessageQueue.Create`, `MessageQueue.Exists`, `MessageQueue.Send`, `MessageQueue.Receive`, `SetPermissions`, and `XmlMessageFormatter` behave correctly under `Microsoft.Windows.Compatibility`. Register services in the new project's DI container.

**Controllers**: Migrate all 7 controllers (`HomeController`, `StudentsController`, `CoursesController`, `DepartmentsController`, `InstructorsController`, `NotificationsController`, `BaseController`) from `System.Web.Mvc.Controller` base class to `Microsoft.AspNetCore.Mvc.Controller`. Replace `System.Web.HttpPostedFileBase` with `IFormFile` for file upload in the teaching materials upload functionality (4 source-incompatible API usages: `ContentLength`, `SaveAs`, `FileName`). Update action result types as needed (`ActionResult` → `IActionResult`). Replace any `System.Web.Routing.RouteCollection` usage (binary incompatible) with ASP.NET Core attribute routing.

**Views**: Migrate all Razor views in `Views/` (Students, Courses, Departments, Instructors, Notifications, Home, Shared). Update from MVC 5 HTML helpers to ASP.NET Core Tag Helpers or equivalent. Migrate `_Layout.cshtml` to ASP.NET Core layout conventions (update `@Scripts.Render`, `@Styles.Render` calls — bundling is removed). Move `Content/Site.css`, `Content/notifications.css`, and `Scripts/` static files to `wwwroot/`. Migrate `Uploads/TeachingMaterials/` upload path configuration.

**Startup & infrastructure**: Replace `Global.asax` / `Application_Start` with `Program.cs` middleware pipeline (source-incompatible: `System.Web.HttpApplication` constructor, `T:System.Web.HttpApplication`). Convert `App_Start/RouteConfig.cs` (binary-incompatible `System.Web.Routing.RouteCollection`, `System.Web.Routing.RouteTable`) to ASP.NET Core conventional routing or attribute routing. Convert `App_Start/FilterConfig.cs` to ASP.NET Core filters/middleware. Remove `App_Start/BundleConfig.cs` — bundling/minification (`Microsoft.AspNet.Web.Optimization` is incompatible) is replaced with static file serving, LibMan, or CDN references for Bootstrap and jQuery.

**Configuration**: Replace all `System.Configuration.ConfigurationManager.AppSettings` and `ConfigurationManager.ConnectionStrings` usage (4 source-incompatible, 16 total legacy configuration issues) with `IConfiguration` injection from `appsettings.json`. Remove `System.Configuration.ConfigurationManager` NuGet package dependency.

**Package cleanup**: Remove packages whose functionality is built into .NET 10 (`Microsoft.AspNet.Mvc`, `Microsoft.AspNet.Razor`, `Microsoft.AspNet.WebPages`, `Microsoft.Web.Infrastructure`, `Microsoft.CodeDom.Providers.DotNetCompilerPlatform`, `NETStandard.Library`, `System.Buffers`, `System.Memory`, `System.Numerics.Vectors`, `System.Threading.Tasks.Extensions`, `System.ComponentModel.Annotations`). Replace `Antlr` 3.4.1.9004 with `Antlr4` 4.6.6. Upgrade `Microsoft.Data.SqlClient` to 7.0.2 (security vulnerability: NuGet.0004). Remove or replace deprecated `Microsoft.Identity.Client` 4.21.1 (NuGet.0005). Upgrade `Newtonsoft.Json` to 13.0.4. Remove `Microsoft.AspNet.Web.Optimization` (incompatible, NuGet.0001) — functionality replaced by static file serving.

**Done when**: All code assets migrated to `ContosoUniversity.Web`; new project builds with 0 errors; all 7 controllers resolve; EF Core 10 `SchoolContext` registered and migrations apply; MSMQ service compiles (binary-incompatible APIs resolved via `Microsoft.Windows.Compatibility`); file upload compiles with `IFormFile`; all `System.Configuration` usages replaced; no references to `System.Web` (except through `Microsoft.AspNetCore.SystemWebAdapters` shim if used); static assets in `wwwroot/`.

---

### 04-final-validation: Full solution build validation and post-upgrade documentation

Build the full solution (`dotnet build ContosoUniversity.sln`) and resolve any remaining compilation errors not caught during migration. Run `dotnet run` on `ContosoUniversity.Web` and verify that the application starts and key routes return expected responses: student index, course index, instructor index, department list, home page, and notifications page. Verify EF Core migrations apply cleanly against a LocalDB instance. If any test projects exist, run them against the migrated solution.

Document deferred and post-upgrade items for the team: (1) MSMQ runtime behavior requires a Windows MSMQ service installation for full integration testing — document whether to keep MSMQ or migrate to Azure Service Bus/RabbitMQ as a follow-up; (2) Any `System.Web.Adapters` compatibility shims that should be replaced with native ASP.NET Core equivalents in a follow-up iteration; (3) **The old `ContosoUniversity` project is intentionally NOT deleted** — this is a post-upgrade step for the team to perform after confirming production readiness of `ContosoUniversity.Web`. The agent will update any references that pointed to the old project but will not delete the project file.

**Done when**: `dotnet build` completes with 0 errors; `ContosoUniversity.Web` starts and key navigation routes respond correctly; EF Core migrations apply; deferred items and post-upgrade steps are documented; migration is considered complete.
