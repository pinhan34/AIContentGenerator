using Shared;
using ContentService.Models;

namespace ContentService.Services;

public class ContentGeneratorService : IContentGeneratorService
{
    private readonly ILogger<ContentGeneratorService> _logger;
    private readonly IServiceBusPublisher _publisher;
    private readonly IRedisCacheService _redisCacheService;
    private readonly IOpenAIService _openAIService;

    
    public ContentGeneratorService(IServiceBusPublisher publisher, 
                                    ILogger<ContentGeneratorService> logger, 
                                    IRedisCacheService redisCacheService,
                                    IOpenAIService openAIService)
    {
        _publisher = publisher;
        _logger = logger;
        _redisCacheService = redisCacheService;
        _openAIService = openAIService;
    }

    public async Task SendContentMessageAsync(object content)
    {
        if(await _redisCacheService.IsCacheEmpty("content-queue"))
        {
            await _publisher.PublishMessageAsync(content, "content-queue");
            _logger.LogInformation("✅ Content message sent to the content queue!");
        }
    }

    public async Task<string> GenerateContentAsync(RequestModel request)
    {
        // Create a cache key combining both topic and prompt
        string cacheKey = $"content:{request.Topic}:{request.Prompt.GetHashCode()}";
        
        // Try to get from cache first
        var cachedContent = await _redisCacheService.GetCacheAsync<string>(cacheKey);
        if (!string.IsNullOrEmpty(cachedContent))
        {
            _logger.LogInformation("✅ Returning cached content for topic: {Topic}", request.Topic);
            return cachedContent;
        }

        // Build the complete prompt
        var fullPrompt = BuildPrompt(request);
        
        // Call OpenAI if cache miss
        var content = await _openAIService.GenerateContentAsync(fullPrompt);
        
        // Store in cache for 5 minutes
        await _redisCacheService.SetCacheAsync(cacheKey, content, TimeSpan.FromMinutes(5));
        _logger.LogInformation("✅ Generated and cached new content for topic: {Topic}", request.Topic);
        
        await _publisher.PublishMessageAsync(new GeneratedContent
        {
            Content = "Content Generated",
        }, "content-queue");

        return content;
    }

    private string BuildPrompt(RequestModel request)
    {
        var promptBuilder = new System.Text.StringBuilder();
        
        // Add topic context if provided
        if (!string.IsNullOrEmpty(request.Topic))
        {
            promptBuilder.AppendLine($"Topic: {request.Topic}");
        }
        
        // Add keywords if provided
        if (!string.IsNullOrEmpty(request.Keywords))
        {
            promptBuilder.AppendLine($"Keywords to include: {request.Keywords}");
        }
        
        // Add the main prompt
        promptBuilder.AppendLine(request.Prompt);
        
        return promptBuilder.ToString().Trim();
    }
}
