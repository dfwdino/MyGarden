using MyGarden.Domain.Entities;
using MyGarden.Domain.Interfaces;
using MyGarden.Infrastructure.Interfaces;

namespace MyGarden.Infrastructure.Repositories;

public class PlantTypeRepository : IPlantTypeRepository
{
    private const string CollectionName = "plant-types";
    private readonly IDataStore _dataStore;

    public PlantTypeRepository(IDataStore dataStore)
    {
        _dataStore = dataStore;
    }

    public async Task<IEnumerable<PlantType>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dataStore.GetAllAsync<PlantType>(CollectionName, cancellationToken);
    }

    public async Task<PlantType?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var types = await _dataStore.GetAllAsync<PlantType>(CollectionName, cancellationToken);
        return types.FirstOrDefault(t => t.Id == id);
    }

    public async Task AddAsync(PlantType plantType, CancellationToken cancellationToken = default)
    {
        var types = await _dataStore.GetAllAsync<PlantType>(CollectionName, cancellationToken);
        types.Add(plantType);
        await _dataStore.SaveAllAsync(CollectionName, types, cancellationToken);
    }

    public async Task UpdateAsync(PlantType plantType, CancellationToken cancellationToken = default)
    {
        var types = await _dataStore.GetAllAsync<PlantType>(CollectionName, cancellationToken);
        var index = types.FindIndex(t => t.Id == plantType.Id);
        if (index >= 0)
        {
            types[index] = plantType;
            await _dataStore.SaveAllAsync(CollectionName, types, cancellationToken);
        }
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var types = await _dataStore.GetAllAsync<PlantType>(CollectionName, cancellationToken);
        types.RemoveAll(t => t.Id == id);
        await _dataStore.SaveAllAsync(CollectionName, types, cancellationToken);
    }
}
