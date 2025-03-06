using Azure.Messaging.ServiceBus;
using Shared;

public class NotificationListener : BaseServiceListener
{
    public NotificationListener(ServiceBusClient serviceBusClient, ILogger<NotificationListener> logger)
        : base(serviceBusClient, "notification-queue", logger)
    {
    }

    protected override async Task ProcessMessageAsync(ProcessMessageEventArgs args)
    {
        string messageBody = args.Message.Body.ToString();
        _logger?.LogInformation("📩 Notification Received: {Message}", messageBody);

        // Simulate sending notification
        await Task.Delay(1000);
        _logger?.LogInformation("📨 Notification Sent: {Message}", messageBody);

        await args.CompleteMessageAsync(args.Message);
    }

    protected override Task ProcessErrorAsync(ProcessErrorEventArgs args)
    {
        _logger?.LogError("⚠️ Notification Error: {Error}", args.Exception.Message);
        return Task.CompletedTask;
    }
}
