# 03.02-services: Migrate Services: LoggingService and NotificationService (MSMQ)

## Objective
Migrate `Services/LoggingService.cs` and `Services/NotificationService.cs` to ContosoUniversity.Web. The NotificationService is the highest-risk file — it uses System.Messaging (MSMQ) which is available through Microsoft.Windows.Compatibility.

## Scope
- Copy `Services/LoggingService.cs` to the new project, update namespace
- Copy `Services/NotificationService.cs` to the new project, update namespace
- Replace `System.Configuration.ConfigurationManager.AppSettings["NotificationQueuePath"]` with `IConfiguration` injection
- Verify `System.Messaging.*` types compile with `Microsoft.Windows.Compatibility` 10.0.0:
  - `MessageQueue`, `MessageQueueAccessRights`, `Message`, `XmlMessageFormatter`
  - `MessageQueue.Create`, `MessageQueue.Exists`, `MessageQueue.Send`, `MessageQueue.Receive`, `SetPermissions`
- Register `NotificationService` in `Program.cs` DI
- Replace `System.Web.HttpPostedFileBase` with `IFormFile` if present in services
- Build and verify 0 errors

## Done when
- Both services compile in ContosoUniversity.Web
- MSMQ types resolve via Microsoft.Windows.Compatibility
- Configuration read via IConfiguration instead of ConfigurationManager
- Services registered in Program.cs DI
- `dotnet build` → 0 errors
