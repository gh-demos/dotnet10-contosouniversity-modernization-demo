// TODO: MSMQ MIGRATION REQUIRED
// System.Messaging (MSMQ) is not available in .NET 10 / Microsoft.Windows.Compatibility 10.0.0.
// The MSMQ send/receive logic has been replaced with no-op stubs so the project compiles.
// Recommended migration path: replace MSMQ with Azure Service Bus
//   - Add package: Azure.Messaging.ServiceBus
//   - Replace MessageQueue send/receive with ServiceBusSender / ServiceBusReceiver
//   - Connection string goes in appsettings.json under AppSettings:NotificationQueuePath (or a new key)
//
// Original source: ContosoUniversity/Services/NotificationService.cs

using ContosoUniversity.Web.Models;

namespace ContosoUniversity.Web.Services;

public class NotificationService : IDisposable
{
    private readonly string _queuePath;
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(IConfiguration configuration, ILogger<NotificationService> logger)
    {
        // Migrated from ConfigurationManager.AppSettings["NotificationQueuePath"]
        _queuePath = configuration["AppSettings:NotificationQueuePath"]
                     ?? @".\Private$\ContosoUniversityNotifications";
        _logger = logger;
    }

    public void SendNotification(string entityType, string entityId, EntityOperation operation, string? userName = null)
    {
        SendNotification(entityType, entityId, null, operation, userName);
    }

    public void SendNotification(string entityType, string entityId, string? entityDisplayName, EntityOperation operation, string? userName = null)
    {
        // TODO: replace with Azure Service Bus or another broker (MSMQ not available on .NET 10)
        var message = GenerateMessage(entityType, entityId, entityDisplayName, operation);
        _logger.LogInformation("[NotificationService STUB] Queue={Queue} Label={Label} Message={Message}",
            _queuePath, $"{entityType} {operation}", message);
    }

    public Notification? ReceiveNotification()
    {
        // TODO: replace with Azure Service Bus receive (MSMQ not available on .NET 10)
        _logger.LogDebug("[NotificationService STUB] ReceiveNotification called — no-op");
        return null;
    }

    public void MarkAsRead(int notificationId)
    {
        // Notifications are stored in the database for persistence and read-status tracking.
        // Use the DbContext to update IsRead/ReadAt.
    }

    private static string GenerateMessage(string entityType, string entityId, string? entityDisplayName, EntityOperation operation)
    {
        var displayText = !string.IsNullOrWhiteSpace(entityDisplayName)
            ? $"{entityType} '{entityDisplayName}'"
            : $"{entityType} (ID: {entityId})";

        return operation switch
        {
            EntityOperation.CREATE => $"New {displayText} has been created",
            EntityOperation.UPDATE => $"{displayText} has been updated",
            EntityOperation.DELETE => $"{displayText} has been deleted",
            _ => $"{displayText} operation: {operation}"
        };
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
    }
}
