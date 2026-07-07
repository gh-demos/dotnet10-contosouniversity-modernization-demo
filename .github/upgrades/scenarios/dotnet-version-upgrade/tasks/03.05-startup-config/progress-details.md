# Task 03.05-startup-config: Startup, Configuration, and Final Cleanup

## Changes to Program.cs

**Removed (incremental migration scaffolding no longer needed):**
- `builder.Services.AddSystemWebAdapters()` — removed
- `builder.Services.AddHttpForwarder()` — removed
- `app.UseSystemWebAdapters()` — removed
- `app.MapForwarder("/{**catch-all}", ...)` — proxy catch-all removed

**Added / Updated:**
- `app.UseExceptionHandler("/Home/Error")` added inside `if (!app.Environment.IsDevelopment())` block (replaces MVC 5 `HandleErrorAttribute`)
- `app.UseHsts()` moved inside the non-Development block (correct placement)
- `app.MapDefaultControllerRoute()` replaced with explicit `app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}")` matching old `RouteConfig`
- Uploads directory creation added: `Directory.CreateDirectory(Path.Combine(app.Environment.ContentRootPath, "Uploads", "TeachingMaterials"))`
- `using` directives consolidated (removed blank line between them)

**Middleware pipeline order (final):**
```
Build services → Build app → DbInitializer → ExceptionHandler/HSTS → HttpsRedirection → StaticFiles → Routing → Authorization → MapControllerRoute → Uploads dir → Run
```

## csproj cleanup

Removed unused packages (proxy/adapter no longer needed):
- `Microsoft.AspNetCore.SystemWebAdapters.CoreServices` 2.3.0 — removed
- `Yarp.ReverseProxy` 2.3.0 — removed

## ConfigurationManager / System.Configuration References

**Result: None found.** `grep` across all `Controllers/`, `Services/`, `Data/` files returned 0 matches. All configuration access was already migrated to `IConfiguration` injection in previous subtasks (e.g., `NotificationService` uses `configuration["AppSettings:NotificationQueuePath"]`).

## Nullable Warning Fixes (26 → 0 warnings)

Applied null-forgiving operator (`!`) at navigation property access sites where EF Core lazy-load navigation properties are declared nullable but known to be loaded in context:

| File | Fix |
|---|---|
| `Controllers/HomeController.cs` | Added `new` keyword to `Unauthorized()` hiding `ControllerBase.Unauthorized()` |
| `Controllers/InstructorsController.cs` | `.ThenInclude(d => d!.Department)`, `Select(s => s.Course!)`, `c.Course!.CourseID` |
| `Views/Courses/Details.cshtml` | `model.Department!.Name` (×2) |
| `Views/Courses/Delete.cshtml` | `model.Department!.Name` (×2) |
| `Views/Courses/Index.cshtml` | `model.Department!.Name`, `item.Department!.Name` |
| `Views/Departments/Details.cshtml` | `model.Administrator!.FullName` (×2) |
| `Views/Departments/Delete.cshtml` | `model.Administrator!.FullName` (×2) |
| `Views/Departments/Index.cshtml` | `model.Administrator!.FullName`, `item.Administrator!.FullName` |
| `Views/Instructors/Index.cshtml` | `course.Course!.CourseID`, `course.Course!.Title`, `item.Department!.Name`, `item.Student!.FullName` |
| `Views/Instructors/Edit.cshtml` | `model.OfficeAssignment!.Location` (×3) |
| `Views/Instructors/Create.cshtml` | `model.OfficeAssignment!.Location` (×3) |
| `Views/Students/Details.cshtml` | `item.Course!.Title` |

## Final Build Result

```
Build succeeded in 2.6s
0 Error(s)
0 Warning(s)
```
