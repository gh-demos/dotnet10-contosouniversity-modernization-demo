# ContosoUniversity — .NET Upgrade Change Report

**Branch**: `upgrade/dotnet10`  
**Upgrade**: .NET Framework 4.8 / ASP.NET MVC 5 → **.NET 10 LTS / ASP.NET Core MVC**  
**Date**: 2026-07-07  
**Build result**: ✅ 0 errors · 0 warnings

---

## Summary

| Metric | Value |
|--------|-------|
| Commits | 6 |
| Files changed | 101 |
| Lines added | ~24,955 |
| Target framework | `net10.0` (LTS, EOL Nov 2028) |
| New project | `ContosoUniversity.Web` |
| Legacy project | Removed from solution |

---

## Commits

| SHA | Description |
|-----|-------------|
| `f920d90` | scaffold: add ContosoUniversity.Web project targeting net10.0 |
| `2ab435e` | migrate: port all ContosoUniversity assets to ASP.NET Core 10 |
| `1b72702` | validate: final build passes 0 errors 0 warnings on net10.0 |
| `b4b24c7` | chore: remove legacy ContosoUniversity .NET FX 4.8 project from solution |
| `74d4149` | feat: replace MSMQ with Azure Service Bus in NotificationService |
| `8611b35` | feat: add EF Core migrations and switch from EnsureCreated to Migrate() |

---

## What Changed

### Project Structure

| Before | After |
|--------|-------|
| `ContosoUniversity.csproj` (.NET FX 4.8, old-style) | `ContosoUniversity.Web/ContosoUniversity.Web.csproj` (SDK-style, net10.0) |
| `packages.config` (45 packages) | `PackageReference` in SDK-style csproj |
| `Web.config` | `appsettings.json` + `appsettings.Development.json` |
| `Global.asax` / `Application_Start` | `Program.cs` |
| `App_Start/RouteConfig.cs` | `app.MapControllerRoute(...)` in Program.cs |
| `App_Start/FilterConfig.cs` | `app.UseExceptionHandler(...)` middleware |
| `App_Start/BundleConfig.cs` | **Removed** — static files in `wwwroot/` |

### Framework & Runtime

| Component | Before | After |
|-----------|--------|-------|
| .NET Runtime | .NET Framework 4.8 | .NET 10 (LTS) |
| Web framework | ASP.NET MVC 5.2.9 | ASP.NET Core MVC (inbox) |
| Host | IIS / IIS Express | Kestrel / any host |
| DI container | None (manual `new`) | `Microsoft.Extensions.DependencyInjection` (inbox) |
| Configuration | `System.Configuration.ConfigurationManager` | `IConfiguration` / `appsettings.json` |
| Logging | `System.Diagnostics.Trace` / `Debug.WriteLine` | `ILogger<T>` (Microsoft.Extensions.Logging) |

### Data Access

| Component | Before | After |
|-----------|--------|-------|
| ORM | EF Core 3.1.32 (EOL) | EF Core 10.0.5 |
| Schema management | `EnsureCreated()` + `DbInitializer` | `Database.Migrate()` + tracked EF migrations |
| Connection string | `Web.config <connectionStrings>` | `appsettings.json ConnectionStrings.SchoolContext` |
| DbContext registration | Manual factory (`SchoolContextFactory`) | Constructor DI via `builder.Services.AddDbContext<>()` |
| Entities | 9 (Person, Student, Instructor, Course, Department, Enrollment, CourseAssignment, OfficeAssignment, Notification) | Same 9 entities — namespaces updated |

### Messaging

| Before | After |
|--------|-------|
| `System.Messaging.MessageQueue` (MSMQ, Windows-only) | `Azure.Messaging.ServiceBus` 7.20.1 |
| Hard-wired to local Windows MSMQ service | Cloud-native, no Windows dependency |
| Connection: `.\Private$\ContosoUniversityNotifications` | Connection string: `AppSettings:ServiceBusConnectionString` in appsettings.json |
| Fails silently on non-Windows | Graceful fallback to `ILogger` when no connection string configured |

> **Local dev**: Leave `ServiceBusConnectionString` empty — notifications are logged to console.  
> **Production**: Set the connection string to your Azure Service Bus namespace.

### Controllers (7 migrated)

| Controller | Key Changes |
|------------|-------------|
| `BaseController` | `System.Web.Mvc.Controller` → `Microsoft.AspNetCore.Mvc.Controller`; constructor injection |
| `StudentsController` | Namespace + using updates; LINQ pagination unchanged |
| `CoursesController` | `HttpPostedFileBase` → `IFormFile`; `Server.MapPath` → `IWebHostEnvironment`; async file save |
| `DepartmentsController` | `DbUpdateConcurrencyException` from `Microsoft.EntityFrameworkCore` |
| `InstructorsController` | `TryUpdateModel` → `await TryUpdateModelAsync`; async edit action |
| `NotificationsController` | `JsonRequestBehavior.AllowGet` removed (not needed in ASP.NET Core) |
| `HomeController` | Minimal changes |

### Views (27 migrated)

- `_Layout.cshtml`: `@Scripts.Render` / `@Styles.Render` → direct `<script>` / `<link>` tags; nav links → Tag Helpers
- `_ViewImports.cshtml`: Added with `@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers`
- `_ViewStart.cshtml`: Layout path updated to ASP.NET Core convention
- All CRUD views (Students, Courses, Departments, Instructors, Notifications, Home, Shared): namespace updates; Bootstrap 3 `panel`/`glyphicon` → Bootstrap 5 `card`/`badge`

### Static Assets (wwwroot/)

```
wwwroot/
  css/          site.css, notifications.css
  js/           notifications.js
  lib/
    jquery/           jquery-3.4.1.js, jquery-3.4.1.min.js
    bootstrap/        bootstrap.js, bootstrap.min.js
    jquery-validation/          jquery.validate.js, .min.js
    jquery-validation-unobtrusive/  jquery.validate.unobtrusive.js, .min.js
```

### Key Package Changes

| Package | Before | After | Note |
|---------|--------|-------|------|
| ASP.NET MVC | 5.2.9 | inbox (ASP.NET Core) | Complete pipeline rewrite |
| Entity Framework | EF Core 3.1.32 | EF Core 10.0.5 | 7 major version jump |
| MSMQ | System.Messaging (Windows) | Azure.Messaging.ServiceBus 7.20.1 | Cross-platform |
| Microsoft.Windows.Compatibility | — | 10.0.0 | Added at scaffold (retained) |
| Newtonsoft.Json | 12.0.3 | *Not referenced in new project* | Replaced by System.Text.Json (inbox) |
| System.Configuration.ConfigurationManager | 4.7.0 | *Removed* | Replaced by IConfiguration |
| WebGrease, Antlr, Microsoft.AspNet.Web.Optimization | Various | *Removed* | Bundling removed |

---

## Decisions Made

| Decision | Rationale |
|----------|-----------|
| **Side-by-side migration** (new project alongside old) | Reduced risk for high-complexity migration with 92 binary-incompatible APIs |
| **All-at-Once strategy** | Single project — no dependency ordering needed |
| **Nullable reference types: disabled** | Avoids annotation noise during a high-risk migration; enable in a follow-up |
| **MSMQ → Azure Service Bus** | `System.Messaging` unavailable on .NET 10; Service Bus is cross-platform and cloud-native |
| **EF Migrations over EnsureCreated** | Production-grade schema management; supports incremental schema evolution |
| **Old project NOT deleted from disk** | Retained as-is for reference; removed from solution only |

---

## Rollback

The `main` branch is unchanged. To roll back entirely:

```bash
git checkout main
```

To roll back a specific change, use `git revert <sha>` on the appropriate commit above.

---

## Remaining Action Items

1. **Azure Service Bus connection string** — Set `AppSettings:ServiceBusConnectionString` in production config (Key Vault / App Service config / environment variable)
2. **Nullable reference types** — Run `dotnet build --no-restore /p:Nullable=enable` to see annotation gaps; address incrementally
3. **File uploads to cloud storage** — Teaching materials are saved to `{ContentRootPath}/Uploads/TeachingMaterials/`; migrate to Azure Blob Storage for cloud deployments
4. **Authentication** — `Microsoft.Identity.Client` 4.21.1 was deprecated in the old project; implement proper auth with ASP.NET Core Identity or Microsoft.Identity.Web
5. **Production TLS / HTTPS** — Configure TLS certificate for Kestrel in non-development environments
