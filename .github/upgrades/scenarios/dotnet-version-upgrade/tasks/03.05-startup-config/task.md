# 03.05-startup-config: Replace Global.asax, routing, configuration, and cleanup

## Objective
Migrate startup infrastructure, routing, filters, and configuration from the old ASP.NET MVC 5 project to ASP.NET Core.

## Scope
### Program.cs / Startup
- `Global.asax` Application_Start → move to `Program.cs` / host builder:
  - `RouteConfig.RegisterRoutes` → app.MapControllerRoute (already in scaffold)
  - `FilterConfig.RegisterGlobalFilters` → `builder.Services.AddControllersWithViews(options => ...)`
  - `BundleConfig.RegisterBundles` → REMOVED (static files only)
  - DbInitializer call → add to startup or use IHostedService
- `App_Start/FilterConfig.cs` → Add `HandleErrorAttribute` equivalent as global exception filter or UseExceptionHandler middleware
- Remove `App_Start/BundleConfig.cs` entirely
- Remove `App_Start/RouteConfig.cs` (handled in Program.cs)

### Configuration
- Replace ALL `ConfigurationManager.AppSettings[...]` usages with `IConfiguration` injection
- Replace ALL `ConfigurationManager.ConnectionStrings[...]` with `IConfiguration.GetConnectionString()`
- Remove `System.Configuration.ConfigurationManager` package from new project (not needed)

### Final cleanup
- Ensure no `using System.Web;` references remain (except SystemWebAdapters)
- Remove any redundant using directives
- Run final `dotnet build` — target: 0 errors, 0 warnings
- Verify all packages in old project that are incompatible are NOT referenced in new project

## Done when
- `Program.cs` registers all services, middleware, and routing
- No ConfigurationManager usage remains
- No System.Web references remain (except SystemWebAdapters)
- `dotnet build ContosoUniversity.Web.csproj` → 0 errors, 0 warnings
- All 7 controllers and all views resolve
