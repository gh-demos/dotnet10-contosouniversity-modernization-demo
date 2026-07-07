# Task 03.02-services — Progress Details

## Status: Complete (with MSMQ stub)

## Files Changed

| File | Action |
|------|--------|
| `ContosoUniversity.Web/Services/LoggingService.cs` | Created — empty stub (source was empty) |
| `ContosoUniversity.Web/Services/NotificationService.cs` | Created — migrated with MSMQ replaced by no-op stub |
| `ContosoUniversity.Web/Program.cs` | Updated — added `LoggingService` (Singleton) and `NotificationService` (Scoped) DI registrations |

Note: `ContosoUniversity.Web/Models/Notification.cs` was already present with the correct namespace; no changes needed.

## Build Status
**Build succeeded — 0 errors, 0 warnings.**

## MSMQ Status
**System.Messaging is NOT available in .NET 10.**

`Microsoft.Windows.Compatibility 10.0.0` does not expose `System.Messaging` (MSMQ) for `net10.0`.
The package dropped MSMQ support after .NET Core 3.x.

### What was done
- All MSMQ code (`MessageQueue`, `Message`, `XmlMessageFormatter`) was replaced with a **no-op stub**.
- The stub logs via `ILogger<NotificationService>` so that notification events are visible in logs during the migration phase.
- `SendNotification` logs the notification details at `Information` level; `ReceiveNotification` is a no-op returning `null`.

### Recommended migration path
Replace the MSMQ stub with **Azure Service Bus**:
1. Add NuGet package: `Azure.Messaging.ServiceBus`
2. Replace `SendNotification` body with `ServiceBusSender.SendMessageAsync()`
3. Replace `ReceiveNotification` body with `ServiceBusReceiver.ReceiveMessageAsync()`
4. Update `appsettings.json` with a `ServiceBusConnectionString` key
5. Register `ServiceBusClient` in `Program.cs`

## Key Migration Notes
| Concern | Old (.NET Framework) | New (ASP.NET Core 10) |
|---------|---------------------|----------------------|
| Config access | `ConfigurationManager.AppSettings["NotificationQueuePath"]` | `IConfiguration` injected; key `AppSettings:NotificationQueuePath` |
| JSON serialization | `Newtonsoft.Json` (JsonConvert) | `System.Text.Json` (no longer needed in stub) |
| Messaging | `System.Messaging.MessageQueue` | **STUB — replace with Azure Service Bus** |
| Logging | `System.Diagnostics.Debug.WriteLine` | `ILogger<NotificationService>` |
| Nullable annotations | Not present | Added throughout |
