using Azure.Messaging.ServiceBus;
using Shared;
using ContentService.Services;
using ContentService.Models;

namespace ContentService;

public class ContentGenerateListener : BaseServiceListener
{
    private readonly ICosmosDbRepository _cosmosDbRepository;

    public ContentGenerateListener(
        ServiceBusClient serviceBusClient, 
        ILogger<ContentGenerateListener> logger,
        ICosmosDbRepository cosmosDbRepository)
        : base(serviceBusClient, "content-generator-queue", logger)
    {
        _cosmosDbRepository = cosmosDbRepository;
    }

    protected override ServiceBusProcessorOptions ConfigureProcessor()
    {
        return new ServiceBusProcessorOptions
        {
            MaxConcurrentCalls = 5, // Process up to 5 messages in parallel
            AutoCompleteMessages = false
        };
    }
    protected override async Task ProcessMessageAsync(ProcessMessageEventArgs args)
    {
        string messageBody = args.Message.Body.ToString();
        _logger.LogInformation("📩 Received message: {Message}", messageBody);

        // Simulate AI-powered content generation
        await _cosmosDbRepository.UpsertItemAsync(messageBody, "generated-content");
        await Task.Delay(2000);
        _logger.LogInformation("✅ Content added to Cosmos DB");

        await args.CompleteMessageAsync(args.Message);
    }

    protected override Task ProcessErrorAsync(ProcessErrorEventArgs args)
    {
        _logger.LogError("⚠️ Content Generator Error: {Error}", args.Exception.Message);
        return Task.CompletedTask;
    }
}
