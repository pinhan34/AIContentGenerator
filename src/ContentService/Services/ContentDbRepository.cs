using Shared;
using ContentService.Models;
namespace ContentService.Services;

public class ContentDbRepository : IContentDbRepository
{
    private readonly IDbRepository _dbRepository;

    public ContentDbRepository(IDbRepository dbRepository)
    {
        _dbRepository = dbRepository;
    }

    public async Task<IEnumerable<BlogPostDocument>> GetPostsAsync(string topic, int? promptHash)
    {
        var queryText = "SELECT * FROM c WHERE c.topic = @topic";
        if (promptHash.HasValue)
        {
            queryText += " AND c.promptHash = @promptHash";
        }

        return await _dbRepository.GetItemsAsync<BlogPostDocument>(queryText);
    }

    public async Task<BlogPostDocument> GetPostAsync(string id)
    {
        return await _dbRepository.GetItemAsync<BlogPostDocument>(id, id) ?? throw new Exception("Blog post not found");
    }

    public async Task<BlogPostDocument> CreatePostAsync(BlogPostDocument blogPost)
    {
        blogPost.Id = Guid.NewGuid().ToString();
        blogPost.CreatedAt = DateTime.UtcNow;
        blogPost.Topic = blogPost.Topic.ToLower();
        blogPost.Content = blogPost.Content.Replace("\n", "<br>")
                                         .Replace("\r", "<br>")
                                         .Replace("\t", "<br>")
                                         .Replace("  ", "<br>")
                                         .Replace("    ", "<br>");
                
        return await _dbRepository.CreateItemAsync<BlogPostDocument>(blogPost, blogPost.Id);
    }

    public async Task UpdatePostAsync(string id, BlogPostDocument blogPost)
    {
        await _dbRepository.UpsertItemAsync<BlogPostDocument>(blogPost, blogPost.Id);
    }

    public async Task DeletePostAsync(string id)
    {
        await _dbRepository.DeleteItemAsync<BlogPostDocument>(id, id);
    }



    
} 