using MyGarden.Domain.Entities;
using MyGarden.Domain.Interfaces;
using MyGarden.Infrastructure.Interfaces;

namespace MyGarden.Infrastructure.Repositories;

public class WateringLogRepository : IWateringLogRepository
{
    private const string CollectionName = "watering-logs";
    private readonly IDataStore _dataStore;

    public WateringLogRepository(IDataStore dataStore)
    {
        _dataStore = dataStore;
    }

    public async Task<IEnumerable<WateringLog>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dataStore.GetAllAsync<WateringLog>(CollectionName, cancellationToken);
    }

    public async Task<IEnumerable<WateringLog>> GetByPlantIdAsync(Guid plantId, CancellationToken cancellationToken = default)
    {
        var logs = await _dataStore.GetAllAsync<WateringLog>(CollectionName, cancellationToken);
        return logs.Where(l => l.PlantId == plantId);
    }

    public async Task<WateringLog?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var logs = await _dataStore.GetAllAsync<WateringLog>(CollectionName, cancellationToken);
        return logs.FirstOrDefault(l => l.Id == id);
    }

    public async Task AddAsync(WateringLog log, CancellationToken cancellationToken = default)
    {
        var logs = await _dataStore.GetAllAsync<WateringLog>(CollectionName, cancellationToken);
        logs.Add(log);
        await _dataStore.SaveAllAsync(CollectionName, logs, cancellationToken);
    }

    public async Task UpdateAsync(WateringLog log, CancellationToken cancellationToken = default)
    {
        var logs = await _dataStore.GetAllAsync<WateringLog>(CollectionName, cancellationToken);
        var index = logs.FindIndex(l => l.Id == log.Id);
        if (index >= 0)
        {
            logs[index] = log;
            await _dataStore.SaveAllAsync(CollectionName, logs, cancellationToken);
        }
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var logs = await _dataStore.GetAllAsync<WateringLog>(CollectionName, cancellationToken);
        logs.RemoveAll(l => l.Id == id);
        await _dataStore.SaveAllAsync(CollectionName, logs, cancellationToken);
    }
}
