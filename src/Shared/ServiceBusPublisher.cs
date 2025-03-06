using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Logging;

namespace Shared;

public class ServiceBusPublisher : IServiceBusPublisher
{
    private readonly ServiceBusClient _serviceBusClient;
    private readonly ILogger<ServiceBusPublisher> _logger;

    public ServiceBusPublisher(ServiceBusClient serviceBusClient, ILogger<ServiceBusPublisher> logger)
    {
        _serviceBusClient = serviceBusClient;
        _logger = logger;
    }

    public async Task PublishMessageAsync<T>(T message, string queueName, CancellationToken cancellationToken = default)
    {
        var sender = _serviceBusClient.CreateSender(queueName);
        var messageBody = System.Text.Json.JsonSerializer.Serialize(message);
        var serviceBusMessage = new ServiceBusMessage(messageBody);

        _logger.LogInformation($"📤 Sending message to {queueName}: {messageBody}");

        await sender.SendMessageAsync(serviceBusMessage, cancellationToken);
    }
}
