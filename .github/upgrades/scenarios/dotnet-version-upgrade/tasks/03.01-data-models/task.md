# 03.01-data-models: Migrate data layer, models, and EF Core upgrade to 10.x

## Objective
Migrate the data access layer and all domain models from the old ContosoUniversity project to ContosoUniversity.Web, and upgrade EF Core from 3.1.32 to 10.0.5.

## Scope
- Copy `Data/SchoolContext.cs`, `Data/DbInitializer.cs`, `Data/SchoolContextFactory.cs`, `PaginatedList.cs` to the new project
- Copy `Models/` folder (Student, Instructor, Course, Department, Enrollment, CourseAssignment, OfficeAssignment, Person, Notification)
- Copy `Models/SchoolViewModels/` (AssignedCourseData, EnrollmentDateGroup, InstructorIndexData)
- Update all namespaces from `ContosoUniversity` to `ContosoUniversity.Web`
- Fix EF Core 3.1 → 10.0 breaking changes:
  - `UseSqlServer` moved to `Microsoft.EntityFrameworkCore.SqlServer` package (already added)
  - `DbContext` constructor patterns
  - Remove `SchoolContextFactory` if redundant (Program.cs handles DI)
- Register `SchoolContext` in `Program.cs` with `builder.Services.AddDbContext<SchoolContext>()`
- Remove `System.ComponentModel.Annotations` package reference (inbox in .NET 10)
- Build and verify 0 errors

## Done when
- All data files and model files copied and compiling in ContosoUniversity.Web
- `SchoolContext` registered in DI in `Program.cs`
- EF Core 10 packages resolving correctly
- `dotnet build` → 0 errors on the new project
