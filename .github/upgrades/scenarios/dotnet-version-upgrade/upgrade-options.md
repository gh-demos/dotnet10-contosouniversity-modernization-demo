# Upgrade Options — ContosoUniversity

Assessment: 1 project (ContosoUniversity.csproj), net48 → net10.0, ASP.NET MVC 5 with System.Web, old-style csproj, binary/source-incompatible APIs, incompatible packages, MSMQ dependency

## Strategy

### Upgrade Strategy
Single .NET Framework project crossing the Framework → modern .NET boundary — no dependency graph to tier, All-at-Once is fixed.

| Value | Description |
|-------|-------------|
| **All-at-Once** (selected) | Upgrade the single project in one pass. No dependency graph to manage; tier-by-tier validation adds overhead without benefit for a single-project solution. |

## Project Structure

### Project Approach
ASP.NET MVC 5 with System.Web; assessment flags binary-incompatible APIs (Api.0001), source-incompatible APIs (Api.0002), Global.asax removal (Feature.1000), and MSMQ (Feature.0008) — high-risk breaking changes make incremental migration safer.

| Value | Description |
|-------|-------------|
| **Side-by-side** (selected) | Creates a new ASP.NET Core project alongside the existing Framework project. Assets migrate incrementally while the old project stays live. Scaffold/migrate tasks are injected into the plan. |
| In-place rewrite | Replaces the Framework web project entirely in one pass. Higher risk; appropriate only for small, low-complexity projects with low-risk assessments. |

## Compatibility

### Unsupported Packages
Assessment identifies incompatible packages (NuGet.0001), security vulnerabilities (NuGet.0004), and deprecated packages (NuGet.0005) — incompatible packages require resolution for the net10.0 target.

| Value | Description |
|-------|-------------|
| **Resolve Inline** (selected) | Research and resolve each incompatible package within the same task. Removes old references and adds replacements or rewrites consuming code. No deferred work. |
| Defer Resolution | Remove incompatible package references and generate minimal type stubs to keep the project compiling; follow-up tasks handle real replacements. |
| Compatibility Mode | Keeps .NET Framework references with `Microsoft.NETFramework.ReferenceAssemblies` and suppresses NU1701. Risk of runtime failures; suitable only for transitive dependencies whose APIs are never called directly. |

### Unsupported API Handling
Assessment flags binary-incompatible (Api.0001) and source-incompatible (Api.0002) API changes that must be resolved as part of the upgrade.

| Value | Description |
|-------|-------------|
| **Fix Inline** (selected) | Resolve every API change — including complex ones — within the same task. No stubs to clean up later; all breaking changes addressed immediately. |
| Defer Complex Changes | Apply simple replacements inline; generate minimal compilable stubs for complex changes and create resolution subtasks. |

### Windows Native APIs
MSMQ dependency (System.Messaging / Feature.0008) is a Windows-only API with no immediate cross-platform requirement indicated.

| Value | Description |
|-------|-------------|
| **Windows Compatibility Pack** (selected) | Adds `Microsoft.Windows.Compatibility` package, enabling Windows APIs (including MSMQ) in .NET Core. App remains Windows-only until APIs are replaced; defers cross-platform work to a separate effort. |
| No Compatibility Pack | Windows API build errors surface immediately and must be replaced with cross-platform alternatives. Enables Linux/container compatibility from the start. |

### System.Web Adapters
ASP.NET MVC 5 project with System.Web references, combined with Side-by-side migration approach, requires compatibility shims during incremental migration.

| Value | Description |
|-------|-------------|
| **Use System.Web Adapters** (selected) | Adds `Microsoft.AspNetCore.SystemWebAdapters` package. Provides compatibility shims for `HttpContext.Current`, `HttpRequest`, and `HttpResponse` during incremental migration. Requires a cleanup pass after migration completes. |
| Direct Migration to ASP.NET Core APIs | Replaces all System.Web usage immediately with native ASP.NET Core equivalents. No compatibility layer to remove later, but requires more upfront effort. |

## Modernization

### Assembly Binding Redirects
Old-style project with packages.config generates assembly binding redirects automatically; these are not needed in .NET Core, which handles assembly resolution differently.

| Value | Description |
|-------|-------------|
| **Remove Binding Redirects** (selected) | Removes all auto-generated binding redirects. .NET Core does not use them and they can be discarded safely during SDK-style project conversion. |
| Document and Review Before Removing | Generates a report of all redirects before removal. Use when redirects span major version jumps or contain hand-authored entries indicating real version conflicts. |

### Nullable Reference Types
Target is net10.0 (nullable-capable); however, assessment shows high-risk breaking changes across multiple dimensions — enabling nullable annotations during an already-demanding migration adds unmanageable warning volume.

| Value | Description |
|-------|-------------|
| **Leave Disabled** (selected) | Does not enable nullable reference types. Maintains existing null handling. Enable separately after migration stabilizes as a distinct low-risk effort. |
| Enable Nullable Reference Types | Adds `<Nullable>enable</Nullable>` to the project file. Provides compile-time null safety but may surface many warnings requiring code updates. |
