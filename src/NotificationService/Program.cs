using Azure.Messaging.ServiceBus;
using Serilog;
using Shared;

var builder = Host.CreateDefaultBuilder(args);

// Configure Serilog for logging
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.UseSerilog();

// Register ServiceBusClient (Singleton)
builder.ConfigureServices((hostContext, services) =>
{
    var configuration = hostContext.Configuration;
    services.AddSingleton(sp => new ServiceBusClient(configuration["AzureServiceBus:ConnectionString"]));
    
    // Register workers
    services.AddHostedService<NotificationListener>();
    services.AddSingleton<IServiceBusPublisher, ServiceBusPublisher>();
});

var app = builder.Build();
await app.RunAsync();
