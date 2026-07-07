# Task 03.03 – Migrate Controllers: Progress Details

## Status
**complete**

## Files Changed

### Created
- `ContosoUniversity.Web/Controllers/BaseController.cs`
- `ContosoUniversity.Web/Controllers/HomeController.cs`
- `ContosoUniversity.Web/Controllers/StudentsController.cs`
- `ContosoUniversity.Web/Controllers/CoursesController.cs`
- `ContosoUniversity.Web/Controllers/DepartmentsController.cs`
- `ContosoUniversity.Web/Controllers/InstructorsController.cs`
- `ContosoUniversity.Web/Controllers/NotificationsController.cs`
- `ContosoUniversity.Web/Models/ErrorViewModel.cs`

## Build Status
**Build succeeded – 0 errors, 0 warnings**

## Notable Transformations Applied

### All Controllers
- `using System.Web.Mvc` → `using Microsoft.AspNetCore.Mvc`
- Removed `using System.Web`, `using System.Net`, `using System.Web.Routing`
- Namespace: `ContosoUniversity.Controllers` → `ContosoUniversity.Web.Controllers`
- `ActionResult` return types → `IActionResult`
- `HttpNotFound()` → `NotFound()`
- `new HttpStatusCodeResult(HttpStatusCode.BadRequest)` → `BadRequest()`
- `[Bind(Include = "...")]` → `[Bind("...")]` (ASP.NET Core syntax)
- `Dispose()` overrides removed (DI handles lifetime)

### BaseController
- Removed field initialization (`new SchoolContext()`, `new NotificationService()`)
- Constructor injection added for `SchoolContext` and `NotificationService`
- `protected override void Dispose(bool)` removed

### CoursesController (File Upload)
- `HttpPostedFileBase teachingMaterialImage` → `IFormFile? teachingMaterialImage`
- `file.ContentLength > 0` → `file.Length > 0`
- `teachingMaterialImage.SaveAs(path)` → async `FileStream` + `await file.CopyToAsync(stream)`
- `Server.MapPath("~/Uploads/...")` → `Path.Combine(_env.ContentRootPath, "Uploads", "TeachingMaterials")`
- Injected `IWebHostEnvironment _env` via constructor
- Create/Edit actions made `async Task<IActionResult>`
- Added `GetPhysicalPath()` helper to convert `~/...` virtual paths stored in DB to physical paths

### InstructorsController
- `TryUpdateModel(...)` → `await TryUpdateModelAsync<Instructor>(...)` with expression-based property selectors
- `Edit` POST action made `async Task<IActionResult>`
- Fixed potential null-ref: `instructorToUpdate.OfficeAssignment.Location` → `instructorToUpdate.OfficeAssignment?.Location`

### NotificationsController
- `Json(..., JsonRequestBehavior.AllowGet)` → `Json(...)` (AllowGet not needed in ASP.NET Core)
- `Notification?` nullable return type used for `ReceiveNotification()`

### DepartmentsController
- `DbUpdateConcurrencyException` already from `Microsoft.EntityFrameworkCore` (no change needed)
- Concurrency handling logic fully compatible with EF Core

### ErrorViewModel
- Created new `Models/ErrorViewModel.cs` (was absent from new project)
