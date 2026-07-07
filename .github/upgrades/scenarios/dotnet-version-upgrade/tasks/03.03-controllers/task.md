# 03.03-controllers: Migrate all 7 controllers from System.Web.Mvc to ASP.NET Core MVC

## Objective
Migrate all 7 controllers to ASP.NET Core MVC, replacing System.Web.Mvc.Controller with Microsoft.AspNetCore.Mvc.Controller and updating incompatible APIs.

## Scope
Controllers to migrate:
- `BaseController.cs` — base class, migrate first
- `HomeController.cs`
- `StudentsController.cs` (search/sort/pagination)
- `CoursesController.cs` (file upload — replace HttpPostedFileBase with IFormFile)
- `DepartmentsController.cs` (optimistic concurrency with RowVersion)
- `InstructorsController.cs` (complex multi-entity edit)
- `NotificationsController.cs` (AJAX JSON endpoints)

## Key Changes
- Change `using System.Web.Mvc;` to `using Microsoft.AspNetCore.Mvc;`
- Base class: `System.Web.Mvc.Controller` → `Microsoft.AspNetCore.Mvc.Controller`
- Replace `HttpPostedFileBase` with `IFormFile` in CoursesController
- Replace `System.Web.Routing.RouteCollection` with attribute routing or conventional routing
- `ActionResult` return types are compatible, but update to `IActionResult` where appropriate
- `Request.Files` → `IFormFile` parameter binding
- `Server.MapPath` → `IWebHostEnvironment.WebRootPath` + `IWebHostEnvironment.ContentRootPath`
- Inject dependencies (SchoolContext, NotificationService) via constructor DI instead of manual instantiation
- Replace `ConfigurationManager` with `IConfiguration` where used in controllers
- Copy `Uploads/TeachingMaterials/` logic, update path to use wwwroot or ContentRoot

## Done when
- All 7 controllers compile in ContosoUniversity.Web
- File upload uses IFormFile
- Constructor injection used for all dependencies
- No System.Web references remaining in controllers
- `dotnet build` → 0 errors
