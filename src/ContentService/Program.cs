using Azure.Messaging.ServiceBus;
using Serilog;
using Shared;
using ContentService.Services;
using StackExchange.Redis;
using Microsoft.Azure.Cosmos;
using ContentService;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

// Read environment
var isProduction = builder.Environment.IsProduction();
Console.WriteLine("Current environment: " + builder.Environment.EnvironmentName);
if (isProduction)
{
    // Use Application Insights in Production
    builder.Services.AddApplicationInsightsTelemetry(options => 
        options.ConnectionString = builder.Configuration["ApplicationInsights:ConnectionString"]);
        Log.Logger = new LoggerConfiguration()
        .WriteTo.ApplicationInsights(
            builder.Configuration["ApplicationInsights:InstrumentationKey"], 
            TelemetryConverter.Traces)
        .CreateLogger();
}
else
{
    // Use Serilog in Development
    Log.Logger = new LoggerConfiguration()
        .ReadFrom.Configuration(builder.Configuration)
        .CreateLogger();

    builder.Host.UseSerilog();
}

// Add services
builder.Services.AddControllers();
builder.Services.AddSingleton(sp => new ServiceBusClient(builder.Configuration["AzureServiceBus:ConnectionString"]));
builder.Services.AddSingleton<IServiceBusPublisher, ServiceBusPublisher>();
builder.Services.AddHostedService<ContentGenerateListener>();
builder.Services.AddSingleton<IOpenAIService>(sp => new OpenAIService(new OpenAIOptions
{
    ApiKey = builder.Configuration["OpenAI:ApiKey"] ?? throw new InvalidOperationException("OpenAI API key is not configured")
}));
// Register Redis
var redisConnectionString = builder.Configuration["Redis:ConnectionString"] ?? 
    throw new InvalidOperationException("Redis connection string is not configured");
builder.Services.AddSingleton<IConnectionMultiplexer>(ConnectionMultiplexer.Connect(redisConnectionString));
builder.Services.AddSingleton<IRedisCacheService, RedisCacheService>();

// Register Cosmos DB
var cosmosDbConnectionString = builder.Configuration["CosmosDB:ConnectionString"] ??
    throw new InvalidOperationException("Cosmos DB connection string is not configured");
var databaseName = builder.Configuration["CosmosDB:DatabaseName"] ?? "content-db";
var containerName = builder.Configuration["CosmosDB:ContainerName"] ?? "generated-content";

builder.Services.AddSingleton(new CosmosClient(cosmosDbConnectionString));
builder.Services.AddSingleton<ICosmosDbRepository>(sp => 
{
    var cosmosClient = sp.GetRequiredService<CosmosClient>();
    return new CosmosDbRepository(cosmosClient, databaseName, containerName);
});

var app = builder.Build();
app.MapControllers();
await app.RunAsync();
