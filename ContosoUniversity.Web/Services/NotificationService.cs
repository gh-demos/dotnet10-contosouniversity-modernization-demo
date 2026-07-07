using Azure.Messaging.ServiceBus;
using ContosoUniversity.Web.Models;

namespace ContosoUniversity.Web.Services;

/// <summary>
/// Sends entity-change notifications to Azure Service Bus.
/// Migrated from MSMQ (System.Messaging) — configure the connection string in
/// appsettings.json under "AppSettings:ServiceBusConnectionString" and the queue
/// name under "AppSettings:NotificationQueueName".
/// </summary>
public class NotificationService : IAsyncDisposable
{
    private readonly ServiceBusClient? _client;
    private readonly ServiceBusSender? _sender;
    private readonly ILogger<NotificationService> _logger;
    private readonly bool _enabled;

    public NotificationService(IConfiguration configuration, ILogger<NotificationService> logger)
    {
        _logger = logger;
        var connectionString = configuration["AppSettings:ServiceBusConnectionString"];
        var queueName = configuration["AppSettings:NotificationQueueName"]
                        ?? "contosouniversity-notifications";

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            _logger.LogWarning("NotificationService: 'AppSettings:ServiceBusConnectionString' is not configured. " +
                               "Notifications will be logged only. Set the connection string to enable Service Bus.");
            _enabled = false;
        }
        else
        {
            _client = new ServiceBusClient(connectionString);
            _sender = _client.CreateSender(queueName);
            _enabled = true;
        }
    }

    public void SendNotification(string entityType, string entityId, EntityOperation operation, string? userName = null)
        => SendNotification(entityType, entityId, null, operation, userName);

    public void SendNotification(string entityType, string entityId, string? entityDisplayName,
        EntityOperation operation, string? userName = null)
    {
        var messageText = GenerateMessage(entityType, entityId, entityDisplayName, operation);

        if (!_enabled || _sender is null)
        {
            _logger.LogInformation("[NotificationService] {Operation} {EntityType} {EntityId} — {Message}",
                operation, entityType, entityId, messageText);
            return;
        }

        // Fire-and-forget to preserve the synchronous call sites in controllers.
        // In a production app, consider making controllers async and awaiting this.
        _ = SendMessageAsync(messageText, entityType, operation, userName);
    }

    private async Task SendMessageAsync(string messageText, string entityType,
        EntityOperation operation, string? userName)
    {
        try
        {
            var sbMessage = new ServiceBusMessage(messageText)
            {
                Subject = $"{entityType} {operation}",
                ApplicationProperties =
                {
                    ["EntityType"] = entityType,
                    ["Operation"] = operation.ToString(),
                    ["UserName"] = userName ?? string.Empty
                }
            };
            await _sender!.SendMessageAsync(sbMessage);
            _logger.LogDebug("NotificationService: sent message Subject={Subject}", sbMessage.Subject);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "NotificationService: failed to send Service Bus message for {EntityType} {Operation}",
                entityType, operation);
        }
    }

    public Notification? ReceiveNotification()
    {
        // Notifications are persisted to the database via DbInitializer/SchoolContext.
        // Use the database-backed notifications (NotificationsController) for read-side queries.
        // Async receive from Service Bus is available via ServiceBusReceiver if needed.
        return null;
    }

    public void MarkAsRead(int notificationId)
    {
        // Notification read-status is tracked in the database (Notification.IsRead / ReadAt).
        // Update via SchoolContext in the calling controller.
    }

    private static string GenerateMessage(string entityType, string entityId,
        string? entityDisplayName, EntityOperation operation)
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

    public async ValueTask DisposeAsync()
    {
        if (_sender is not null) await _sender.DisposeAsync();
        if (_client is not null) await _client.DisposeAsync();
        GC.SuppressFinalize(this);
    }
}
