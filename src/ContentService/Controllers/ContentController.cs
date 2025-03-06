using Microsoft.AspNetCore.Mvc;
using ContentService.Services;
using ContentService.Models;

namespace ContentService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContentController : ControllerBase
{
    private readonly IContentGeneratorService _contentGeneratorService;
    private readonly ILogger<ContentController> _logger;

    public ContentController(IContentGeneratorService contentGeneratorService, ILogger<ContentController> logger)
    {
        _contentGeneratorService = contentGeneratorService;
        _logger = logger;
    }

    [HttpPost("generate")]
    public async Task<IActionResult> GenerateContent([FromBody] RequestModel request)
    {
        _logger.LogInformation("Generating content for request: {@Request}", request);
        await _contentGeneratorService.SendContentMessageAsync(request);
        _logger.LogInformation("Content generation request accepted: {@Request}", request);
        return Accepted();  // 202 Accepted - Processing will happen asynchronously
    }
}
