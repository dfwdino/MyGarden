using MyGarden.Domain.Entities;
using MyGarden.Domain.Interfaces;
using MyGarden.Infrastructure.Interfaces;

namespace MyGarden.Infrastructure.Repositories;

public class PlantRepository : IPlantRepository
{
    private const string CollectionName = "plants";
    private readonly IDataStore _dataStore;

    public PlantRepository(IDataStore dataStore)
    {
        _dataStore = dataStore;
    }

    public async Task<IEnumerable<Plant>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dataStore.GetAllAsync<Plant>(CollectionName, cancellationToken);
    }

    public async Task<Plant?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var plants = await _dataStore.GetAllAsync<Plant>(CollectionName, cancellationToken);
        return plants.FirstOrDefault(p => p.Id == id);
    }

    public async Task AddAsync(Plant plant, CancellationToken cancellationToken = default)
    {
        var plants = await _dataStore.GetAllAsync<Plant>(CollectionName, cancellationToken);
        plants.Add(plant);
        await _dataStore.SaveAllAsync(CollectionName, plants, cancellationToken);
    }

    public async Task UpdateAsync(Plant plant, CancellationToken cancellationToken = default)
    {
        var plants = await _dataStore.GetAllAsync<Plant>(CollectionName, cancellationToken);
        var index = plants.FindIndex(p => p.Id == plant.Id);
        if (index >= 0)
        {
            plants[index] = plant;
            await _dataStore.SaveAllAsync(CollectionName, plants, cancellationToken);
        }
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var plants = await _dataStore.GetAllAsync<Plant>(CollectionName, cancellationToken);
        plants.RemoveAll(p => p.Id == id);
        await _dataStore.SaveAllAsync(CollectionName, plants, cancellationToken);
    }
}
