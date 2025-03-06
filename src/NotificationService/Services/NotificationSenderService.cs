using Shared;
using Microsoft.Extensions.Logging;

namespace NotificationService.Services;

public class NotificationSenderService : INotificationSenderService
{
    private readonly ILogger<NotificationSenderService> _logger;
    private readonly IServiceBusPublisher _publisher;
    public NotificationSenderService(IServiceBusPublisher publisher, ILogger<NotificationSenderService> logger)
    {
        _publisher = publisher;
        _logger = logger;
    }

    public async Task SendNotificationAsync(string userId, string message)
    {
        _logger.LogInformation($"🔔 Sending notification to {userId}");

        // Publish notification event
        await _publisher.PublishMessageAsync(new { UserId = userId, Message = message }, "notifications-queue");

        _logger.LogInformation($"✅ Notification sent to {userId}");
    }
}

