# 03.04-views-static: Migrate Razor views, layouts, and static assets to wwwroot

## Objective
Migrate all Razor views to ASP.NET Core conventions and move static assets to wwwroot.

## Scope
### Views migration
- Copy all Views/ folders to ContosoUniversity.Web (Students, Courses, Departments, Instructors, Notifications, Home, Shared)
- Copy `Views/_ViewStart.cshtml`
- Add `Views/_ViewImports.cshtml` with `@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers`
- Update `_Layout.cshtml`:
  - Remove `@Scripts.Render(...)` and `@Styles.Render(...)` calls (bundling removed)
  - Add direct `<link>` and `<script>` tags pointing to wwwroot files
  - Update `@Html.ActionLink` → `<a asp-controller asp-action>` Tag Helpers
  - Update `@Html.BeginForm` → `<form asp-action asp-controller>` Tag Helpers
- Update individual views: convert HtmlHelpers to Tag Helpers where straightforward
  - `@Html.LabelFor` → `<label asp-for>`
  - `@Html.TextBoxFor` → `<input asp-for>`
  - `@Html.ValidationMessageFor` → `<span asp-validation-for>`
  - `@Html.DropDownListFor` → `<select asp-for asp-items>`
  - Keep complex helpers as-is for now (SystemWebAdapters provides compatibility)

### Static assets
- Create `wwwroot/` folder in ContosoUniversity.Web
- Copy `Content/Site.css` → `wwwroot/css/site.css`
- Copy `Content/notifications.css` → `wwwroot/css/notifications.css`
- Copy `Scripts/bootstrap*.js` → `wwwroot/lib/bootstrap/`
- Copy `Scripts/jquery*.js` → `wwwroot/lib/jquery/`
- Copy `Scripts/jquery.validate*.js` → `wwwroot/lib/jquery-validation/`
- Copy `Scripts/notifications.js` → `wwwroot/js/notifications.js`
- Configure `UseStaticFiles()` in Program.cs (already in scaffold)

## Done when
- All views copied and updated in ContosoUniversity.Web
- _ViewImports.cshtml present with TagHelper registration
- Layout updated: no bundling references, direct script/link tags
- wwwroot/ populated with CSS/JS assets
- `dotnet build` → 0 errors (view compilation errors are build errors)
