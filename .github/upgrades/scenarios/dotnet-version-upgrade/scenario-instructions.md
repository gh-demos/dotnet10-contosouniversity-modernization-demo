# Scenario Instructions

## Scenario
- **Scenario ID**: dotnet-version-upgrade
- **Description**: Upgrade ContosoUniversity from .NET Framework 4.8 / ASP.NET MVC 5 to .NET 10

## Upgrade Parameters
- **Target Framework**: net10.0
- **Source Branch**: main
- **Working Branch**: upgrade/dotnet10
- **Commit Strategy**: per-task

## User Preferences

### Execution Style
- **Flow Mode**: Automatic
- Include mandatory component upgrades and validation/build verification

### Technical Preferences
- Upgrade all mandatory components as part of the upgrade
- Perform build validation after upgrade tasks

## Upgrade Options
- **Upgrade Strategy**: All-at-Once
- **Project Approach**: Side-by-side
- **Unsupported Packages**: Resolve Inline
- **Unsupported API Handling**: Fix Inline
- **Windows Native APIs**: Windows Compatibility Pack
- **System.Web Adapters**: Use System.Web Adapters
- **Assembly Binding Redirects**: Remove Binding Redirects
- **Nullable Reference Types**: Leave Disabled

## Strategy
**Selected**: All-at-Once with Side-by-side Project Approach
**Rationale**: Single project solution — all-at-once is most efficient. Side-by-side chosen due to high-risk ASP.NET MVC 5 to ASP.NET Core migration with binary-incompatible APIs (63 binary incompatible, 29 source incompatible), MSMQ dependencies, System.Web removal, Global.asax replacement, and bundling/routing overhaul.

### Execution Constraints
- ContosoUniversity (web project) is EXCLUDED from SDK-style conversion — web projects stay old-style throughout side-by-side migration
- Side-by-side: scaffold new `ContosoUniversity.Web` project targeting net10.0 alongside existing project; old project remains live and deployable throughout entire migrate phase
- Scaffold task must complete and validate (builds, stub 200 response) before migrate starts
- Add `Microsoft.Windows.Compatibility` in scaffold task for MSMQ support in `NotificationService`
- Add `Microsoft.AspNetCore.SystemWebAdapters` in scaffold task to ease System.Web migration
- Leave nullable reference types disabled throughout migration (`<Nullable>disable</Nullable>`)
- Remove all assembly binding redirects — auto-handled by SDK-style projects (6 mandatory conflicts documented in assessment)
- Migrate task will be broken into subtasks at execution time
- Old project is NOT deleted by the agent — documented as post-upgrade step for the user
- Commit strategy: per-task (as specified in Upgrade Parameters)

### Side-by-Side Web Migration Constraints
- Scaffold task must complete and validate (builds, stub 200 response) before migrate starts
- Old Framework project remains live and deployable throughout entire migrate phase
- Migrate task will be broken into subtasks at execution time — load migrating-aspnet-framework-to-core skill
- Libraries in migrate task scope are handled in dependency order before web layer assets
- Reference cleanup (test projects, multi-targeting) is part of migrate, not a separate task
- Old project is NOT deleted by the agent — documented as post-upgrade step for user
