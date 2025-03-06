#nullable enable
using Microsoft.Azure.Cosmos;

namespace Shared;

public class DbRepository : IDbRepository
{
    private readonly Container _container;

    public DbRepository(CosmosClient cosmosClient, 
                              string databaseName, 
                              string containerName)
    {
        _container = cosmosClient.GetContainer(databaseName, containerName);
    }
public async Task<T?> GetItemAsync<T>(string id, string partitionKey) where T : class
    {
        try
        {
            var response = await _container.ReadItemAsync<T>(id, new PartitionKey(partitionKey));
            return response.Resource;
        }
        catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }
    }

    public async Task<T> CreateItemAsync<T>(T item, string partitionKey) where T : class
    {
        var response = await _container.CreateItemAsync(item, new PartitionKey(partitionKey));
        return response.Resource;
    }

    public async Task<T> UpsertItemAsync<T>(T item, string partitionKey) where T : class
    {
        var response = await _container.UpsertItemAsync(item, new PartitionKey(partitionKey));
        return response.Resource;
    }

    public async Task DeleteItemAsync<T>(string id, string partitionKey) where T : class
    {
        await _container.DeleteItemAsync<T>(id, new PartitionKey(partitionKey));
    }

    public async Task<IEnumerable<T>> GetItemsAsync<T>(string queryText) where T : class
    {
        var query = _container.GetItemQueryIterator<T>(new QueryDefinition(queryText));
        List<T> results = [];
        
        while (query.HasMoreResults)
        {
            var response = await query.ReadNextAsync();
            results.AddRange(response.ToList());
        }
        
        return results;
    }
}