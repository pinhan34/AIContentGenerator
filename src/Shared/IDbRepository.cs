namespace Shared;

public interface IDbRepository
{
    Task<T?> GetItemAsync<T>(string id, string partitionKey) where T : class;
    Task<T> CreateItemAsync<T>(T item, string partitionKey) where T : class;
    Task<T> UpsertItemAsync<T>(T item, string partitionKey) where T : class;
    Task DeleteItemAsync<T>(string id, string partitionKey) where T : class;
    Task<IEnumerable<T>> GetItemsAsync<T>(string queryText) where T : class;
}