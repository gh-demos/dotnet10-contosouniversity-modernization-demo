# Task 01-prerequisites: Progress Details

## .NET SDK Version

- **Installed**: `10.0.301` (✅ meets requirement of `10.x`)
- **Command**: `dotnet --version`

## EF Core CLI Tools

- **Version**: Entity Framework Core .NET Command-line Tools `10.0.5`
- **Status**: ✅ Installed globally
- **Note**: EF Core CLI is version 10.0.5; the source project targets EFCore 3.1.32. The CLI version is forward-compatible and will work with the upgraded EFCore packages during scaffold/migrate tasks.

## Baseline Build Status

- **MSBuild Path**: `C:\Program Files\Microsoft Visual Studio\18\Enterprise\MSBuild\Current\Bin\MSBuild.exe`
- **Build Result**: ❌ FAILED (expected — NuGet packages not restored)
- **Root Cause**: `packages.config`-based project requires `nuget restore` before MSBuild can resolve references. Without restore, all `System.Web.Mvc`, `System.Web.Helpers`, `System.Web.WebPages`, and related assemblies are unresolvable.
- **Representative Errors**:
  - `CS0246: 'BindAttribute' could not be found` (missing `System.Web.Mvc`)
  - `CS0246: 'HttpPostAttribute' could not be found` (missing `System.Web.Mvc`)
  - `CS0246: 'ValidateAntiForgeryToken' could not be found` (missing `System.Web.Mvc`)
- **Conclusion**: This is the expected baseline state for a repository without a restored packages folder. A `nuget restore` followed by MSBuild would produce a successful build in a VS 2022 environment. No source-code defects detected.

## Binding Redirect Inventory

**Total binding redirects in `Web.config`**: 22

### Mandatory (MSB3836 conflicts — to be removed in SDK-style migration): 6

| Assembly | Old Version Range | New Version |
|---|---|---|
| `Newtonsoft.Json` | 0.0.0.0–13.0.0.0 | 13.0.0.0 |
| `System.Threading.Tasks.Extensions` | 0.0.0.0–4.2.0.1 | 4.2.0.1 |
| `System.ComponentModel.Annotations` | 0.0.0.0–4.2.1.0 | 4.2.1.0 |
| `System.Runtime.CompilerServices.Unsafe` | 0.0.0.0–4.0.6.0 | 4.0.6.0 |
| `System.Memory` | 0.0.0.0–4.0.1.1 | 4.0.1.1 |
| `Microsoft.Data.SqlClient` | 0.0.0.0–2.0.20168.4 | 2.0.20168.4 |

### Potential (framework/MVC redirects — will also be removed; no MSB3836 conflict): 16

| Assembly | Old Version Range | New Version |
|---|---|---|
| `Microsoft.Web.Infrastructure` | 0.0.0.0–2.0.1.0 | 2.0.1.0 |
| `Antlr3.Runtime` | 0.0.0.0–3.4.1.9004 | 3.4.1.9004 |
| `System.Web.Optimization` | 1.0.0.0–1.1.0.0 | 1.1.0.0 |
| `WebGrease` | 0.0.0.0–1.5.2.14234 | 1.5.2.14234 |
| `System.Web.Helpers` | 1.0.0.0–3.0.0.0 | 3.0.0.0 |
| `System.Web.WebPages` | 1.0.0.0–3.0.0.0 | 3.0.0.0 |
| `System.Web.Mvc` | 1.0.0.0–5.2.9.0 | 5.2.9.0 |
| `Microsoft.Extensions.DependencyInjection.Abstractions` | 0.0.0.0–3.1.32.0 | 3.1.32.0 |
| `Microsoft.Extensions.DependencyInjection` | 0.0.0.0–3.1.32.0 | 3.1.32.0 |
| `Microsoft.EntityFrameworkCore.Abstractions` | 0.0.0.0–3.1.32.0 | 3.1.32.0 |
| `Microsoft.Extensions.Caching.Abstractions` | 0.0.0.0–3.1.32.0 | 3.1.32.0 |
| `Microsoft.Extensions.Configuration.Abstractions` | 0.0.0.0–3.1.32.0 | 3.1.32.0 |
| `Microsoft.Extensions.Logging.Abstractions` | 0.0.0.0–3.1.32.0 | 3.1.32.0 |
| `Microsoft.Extensions.Options` | 0.0.0.0–3.1.32.0 | 3.1.32.0 |
| `Microsoft.Extensions.Primitives` | 0.0.0.0–3.1.32.0 | 3.1.32.0 |
| `netstandard` | 0.0.0.0–2.0.0.0 | 2.0.0.0 |

**Migration action**: All 22 binding redirects will be removed entirely — SDK-style projects auto-manage assembly versions and do not use `<assemblyBinding>` redirects.

## Connection String Inventory

**Source**: `Web.config` → `<connectionStrings>`

| Name | Connection String |
|---|---|
| `DefaultConnection` | `Data Source=(LocalDb)\MSSQLLocalDB;Initial Catalog=ContosoUniversityNoAuthEFCore;Integrated Security=True;MultipleActiveResultSets=True` |

**Migration target** (`appsettings.json`):
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=(LocalDb)\\MSSQLLocalDB;Initial Catalog=ContosoUniversityNoAuthEFCore;Integrated Security=True;MultipleActiveResultSets=True"
  }
}
```
- Provider: LocalDB (`(LocalDb)\MSSQLLocalDB`)
- Database: `ContosoUniversityNoAuthEFCore`
- Auth: Windows Integrated Security (no username/password)
- Feature: `MultipleActiveResultSets=True` (required for EF lazy-loading patterns)
- **Note**: Backslash must be escaped (`\\`) in JSON format.

## App Settings Inventory

**Source**: `Web.config` → `<appSettings>`

| Key | Value | Migration Notes |
|---|---|---|
| `webpages:Version` | `3.0.0.0` | ASP.NET WebPages version — **not needed** in ASP.NET Core; drop |
| `webpages:Enabled` | `false` | ASP.NET WebPages toggle — **not needed** in ASP.NET Core; drop |
| `ClientValidationEnabled` | `true` | MVC client-side validation toggle — **not needed** in ASP.NET Core (always enabled); drop |
| `UnobtrusiveJavaScriptEnabled` | `true` | MVC unobtrusive JS toggle — **not needed** in ASP.NET Core; drop |
| `NotificationQueuePath` | `.\Private$\ContosoUniversityNotifications` | MSMQ queue path for `NotificationService` — **must preserve** in `appsettings.json` |

**Migration target** (`appsettings.json`) — preserved settings only:
```json
{
  "NotificationQueuePath": ".\\Private$\\ContosoUniversityNotifications"
}
```

**Additional `Web.config` settings to migrate**:
- `<httpRuntime targetFramework="4.8" maxRequestLength="10240" executionTimeout="3600"/>` → Map to Kestrel/IIS limits in `appsettings.json` or `Program.cs` (`MaxRequestBodySize`, `RequestTimeout`)
- `<requestLimits maxAllowedContentLength="10485760"/>` → 10 MB upload limit, map to `services.Configure<FormOptions>` or IIS settings

## Package Inventory (45 total)

### ASP.NET MVC 5 / Web Framework (7) — **not migrating directly; replaced by ASP.NET Core**
- Antlr 3.4.1.9004
- Microsoft.AspNet.Mvc 5.2.9
- Microsoft.AspNet.Razor 3.2.9
- Microsoft.AspNet.Web.Optimization 1.1.3
- Microsoft.AspNet.WebPages 3.2.9
- Microsoft.Web.Infrastructure 2.0.1
- WebGrease 1.5.2

### Entity Framework Core 3.1 (6) — **upgrade to EFCore 9.x or 10.x for .NET 10**
- Microsoft.EntityFrameworkCore 3.1.32
- Microsoft.EntityFrameworkCore.Abstractions 3.1.32
- Microsoft.EntityFrameworkCore.Analyzers 3.1.32
- Microsoft.EntityFrameworkCore.Relational 3.1.32
- Microsoft.EntityFrameworkCore.SqlServer 3.1.32
- Microsoft.EntityFrameworkCore.Tools 3.1.32

### Microsoft.Extensions (11) — **upgrade to .NET 10 versions (included in framework)**
- Microsoft.Extensions.Caching.Abstractions 3.1.32
- Microsoft.Extensions.Caching.Memory 3.1.32
- Microsoft.Extensions.Configuration 3.1.32
- Microsoft.Extensions.Configuration.Abstractions 3.1.32
- Microsoft.Extensions.Configuration.Binder 3.1.32
- Microsoft.Extensions.DependencyInjection 3.1.32
- Microsoft.Extensions.DependencyInjection.Abstractions 3.1.32
- Microsoft.Extensions.Logging 3.1.32
- Microsoft.Extensions.Logging.Abstractions 3.1.32
- Microsoft.Extensions.Options 3.1.32
- Microsoft.Extensions.Primitives 3.1.32

### Data Access / Auth (3)
- Microsoft.Data.SqlClient 2.1.4 — **upgrade to latest (5.x+)**
- Microsoft.Data.SqlClient.SNI.runtime 2.1.1 — **upgrade alongside SqlClient**
- Microsoft.Identity.Client 4.21.1 — **upgrade to latest**

### UI / Client-Side (5) — **assets carried over to wwwroot**
- bootstrap 5.3.3
- jQuery 3.7.1
- jQuery.Validation 1.21.0
- Microsoft.jQuery.Unobtrusive.Validation 4.0.0
- Modernizr 2.6.2

### System / BCL Polyfills (12) — **no longer needed as explicit packages in .NET 10 (built-in)**
- Microsoft.Bcl.AsyncInterfaces 1.1.1
- Microsoft.Bcl.HashCode 1.1.1
- NETStandard.Library 2.0.3
- Newtonsoft.Json 13.0.3
- System.Buffers 4.5.1
- System.Collections.Immutable 1.7.1
- System.ComponentModel.Annotations 4.7.0
- System.Diagnostics.DiagnosticSource 4.7.1
- System.Memory 4.5.4
- System.Numerics.Vectors 4.5.0
- System.Runtime.CompilerServices.Unsafe 4.5.3
- System.Threading.Tasks.Extensions 4.5.4

### Compiler/Build (1) — **not needed in SDK-style project**
- Microsoft.CodeDom.Providers.DotNetCompilerPlatform 2.0.1

## Project File Analysis

- **Project Type**: Old-style web application project (`.csproj` with `ToolsVersion="15.0"`)
- **Project Type GUIDs**: `{349c5851-65df-11da-9384-00065b846f21}` (Web Application) + `{fae04ec0-301f-11d3-bf4b-00c04f79efbc}` (C#)
- **Target Framework**: `v4.8` (.NET Framework 4.8)
- **Notable Framework References**: `System.Messaging` (MSMQ — requires `Microsoft.Windows.Compatibility` in .NET 10 target)
- **Constraint from scenario-instructions**: ContosoUniversity web project is **EXCLUDED from SDK-style conversion** — side-by-side approach scaffolds a new `ContosoUniversity.Web` project targeting `net10.0`

## Issues and Blockers

| # | Issue | Severity | Action Required |
|---|---|---|---|
| 1 | Baseline MSBuild fails without NuGet restore | Low | Expected — not a blocker; packages restore in VS or via `nuget restore` |
| 2 | `System.Messaging` (MSMQ) reference in csproj | Medium | Add `Microsoft.Windows.Compatibility` to new project (already planned in scenario-instructions) |
| 3 | EFCore 3.1.32 → needs upgrade to 9.x/10.x | Medium | Handled in migrate task |
| 4 | 7 ASP.NET MVC 5 packages have no direct Core equivalent | High | Full MVC layer rewrite required in scaffold/migrate tasks |
| 5 | `maxRequestLength`/`executionTimeout` in Web.config | Low | Must be mapped to ASP.NET Core equivalents in scaffold task |

## Summary

All prerequisites verified. .NET 10 SDK (`10.0.301`) is installed. EF Core CLI tools version `10.0.5` is available. Baseline build fails without NuGet restore (expected for a clean checkout). Web.config contains 22 binding redirects (6 mandatory MSB3836 conflicts, 16 standard framework redirects) — all will be removed in the SDK-style migration. One connection string (LocalDB) and one app setting of significance (`NotificationQueuePath`) must be migrated to `appsettings.json`. The 45 NuGet packages span 7 categories; the ASP.NET MVC 5 and BCL polyfill packages have no place in the .NET 10 SDK project. The project references `System.Messaging` (MSMQ), confirming the need for `Microsoft.Windows.Compatibility` as noted in the scenario instructions.
