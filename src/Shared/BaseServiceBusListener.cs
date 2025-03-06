using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Shared;

public abstract class BaseServiceListener : BackgroundService
{
    protected readonly ServiceBusProcessor _processor;
    protected readonly ILogger _logger;

    protected BaseServiceListener(
        ServiceBusClient serviceBusClient,
        string queueName,
        ILogger logger)
    {
        _logger = logger;
         var options = ConfigureProcessor();    
        _processor = serviceBusClient.CreateProcessor(queueName,options);
        
        _processor.ProcessMessageAsync += ProcessMessageAsync;
        _processor.ProcessErrorAsync += ProcessErrorAsync;
    }

    protected virtual ServiceBusProcessorOptions ConfigureProcessor()
    {
        return new ServiceBusProcessorOptions
        {
            MaxConcurrentCalls = 1,
            AutoCompleteMessages = false
        };
    }
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            _logger.LogInformation("🚀 Starting Service Bus Processor...");
            await _processor.StartProcessingAsync(stoppingToken);
            
            while (!stoppingToken.IsCancellationRequested)
            {
                await Task.Delay(TimeSpan.FromSeconds(1), stoppingToken);
            }
            
            await _processor.StopProcessingAsync(stoppingToken);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error occurred in message processing");
            throw;
        }
    }

    protected abstract Task ProcessMessageAsync(ProcessMessageEventArgs args);

    protected virtual Task ProcessErrorAsync(ProcessErrorEventArgs args)
    {
        _logger?.LogError(args.Exception, "Error processing message: {ErrorSource}", args.ErrorSource);
        return Task.CompletedTask;
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        await _processor.StopProcessingAsync(cancellationToken);
        await _processor.DisposeAsync();
        await base.StopAsync(cancellationToken);
    }
} 