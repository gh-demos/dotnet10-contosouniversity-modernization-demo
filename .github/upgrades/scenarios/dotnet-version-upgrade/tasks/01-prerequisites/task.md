# 01-prerequisites: Verify SDK and upgrade environment

### 01-prerequisites: Verify SDK and upgrade environment

Confirm that the .NET 10 SDK is installed and accessible on the development machine (`dotnet --version` should report `10.x`). Verify that the existing `ContosoUniversity` solution loads and that the baseline build state on .NET Framework 4.8 is documented before any changes are made. Identify all tooling dependencies: Visual Studio 2022 or later (for SDK-style project support), .NET 10 workloads, and Entity Framework Core CLI tools.

The project has 6 **mandatory** binding redirect conflicts in `Web.config` (Newtonsoft.Json, System.Threading.Tasks.Extensions, System.ComponentModel.Annotations, System.Runtime.CompilerServices.Unsafe, System.Memory, Microsoft.Data.SqlClient) that currently cause MSB3836 build warnings and will be removed entirely as part of the migration (SDK-style projects do not use binding redirects). Review `packages.config` (45 packages) and `Web.config` for environment-specific configuration that must be preserved in `appsettings.json`. Capture the current connection string format (LocalDB) and any application settings used by `System.Configuration.ConfigurationManager`.

**Done when**: .NET 10 SDK confirmed installed (`dotnet --version` → `10.x`); baseline build state documented; binding redirect inventory confirmed (6 mandatory, 6 potential); connection strings and app settings catalogued for migration to `appsettings.json`.
