namespace ContentService.Services;
using ContentService.Models;
public interface IContentDbRepository
{
    Task<IEnumerable<BlogPostDocument>> GetPostsAsync(string topic, int? promptHash = null);
    Task<BlogPostDocument> GetPostAsync(string id);
    Task<BlogPostDocument> CreatePostAsync(BlogPostDocument blogPost);
    Task UpdatePostAsync(string id, BlogPostDocument blogPost);
    Task DeletePostAsync(string id);
} 