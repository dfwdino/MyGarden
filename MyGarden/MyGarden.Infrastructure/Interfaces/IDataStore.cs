namespace MyGarden.Infrastructure.Interfaces;

/// <summary>
/// Generic data store interface that abstracts the underlying storage mechanism.
/// Swap implementations to switch between JSON files, SQL Server, MongoDB, etc.
/// without changing any repository code.
/// </summary>
public interface IDataStore
{
    /// <summary>
    /// Retrieves all items of type <typeparamref name="T"/> from the named collection.
    /// Returns an empty list if the collection does not exist yet.
    /// </summary>
    Task<List<T>> GetAllAsync<T>(string collectionName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Replaces the entire contents of the named collection with the provided list.
    /// </summary>
    Task SaveAllAsync<T>(string collectionName, List<T> items, CancellationToken cancellationToken = default);
}
