using System.Text.Json;
using System.Text.Json.Serialization;
using MyGarden.Infrastructure.Interfaces;

namespace MyGarden.Infrastructure.DataStore;

/// <summary>
/// JSON file-based data store. Each collection is stored as a separate .json file
/// in the configured data directory. Swap this class for a SQL Server implementation
/// without touching any repository or service code.
/// </summary>
public class JsonDataStore : IDataStore
{
    private readonly string _dataDirectory;
    private readonly JsonSerializerOptions _jsonOptions;
    private readonly SemaphoreSlim _lock = new(1, 1);

    public JsonDataStore(string dataDirectory)
    {
        _dataDirectory = dataDirectory;
        Directory.CreateDirectory(_dataDirectory);

        _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            Converters = { new JsonStringEnumConverter() },
        };
    }

    public async Task<List<T>> GetAllAsync<T>(string collectionName, CancellationToken cancellationToken = default)
    {
        var filePath = GetFilePath(collectionName);

        if (!File.Exists(filePath))
            return [];

        await _lock.WaitAsync(cancellationToken);
        try
        {
            var json = await File.ReadAllTextAsync(filePath, cancellationToken);
            return JsonSerializer.Deserialize<List<T>>(json, _jsonOptions) ?? [];
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task SaveAllAsync<T>(string collectionName, List<T> items, CancellationToken cancellationToken = default)
    {
        var filePath = GetFilePath(collectionName);

        await _lock.WaitAsync(cancellationToken);
        try
        {
            var json = JsonSerializer.Serialize(items, _jsonOptions);
            await File.WriteAllTextAsync(filePath, json, cancellationToken);
        }
        finally
        {
            _lock.Release();
        }
    }

    private string GetFilePath(string collectionName) =>
        Path.Combine(_dataDirectory, $"{collectionName}.json");
}
