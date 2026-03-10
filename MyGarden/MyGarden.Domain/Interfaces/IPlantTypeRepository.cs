using MyGarden.Domain.Entities;

namespace MyGarden.Domain.Interfaces;

/// <summary>
/// Repository interface for plant type data access operations.
/// </summary>
public interface IPlantTypeRepository
{
    /// <summary>
    /// Gets all plant types from the data store.
    /// </summary>
    Task<IEnumerable<PlantType>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a single plant type by its unique identifier. Returns null if not found.
    /// </summary>
    Task<PlantType?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a new plant type to the data store.
    /// </summary>
    Task AddAsync(PlantType plantType, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing plant type in the data store.
    /// </summary>
    Task UpdateAsync(PlantType plantType, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a plant type from the data store by its unique identifier.
    /// </summary>
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
