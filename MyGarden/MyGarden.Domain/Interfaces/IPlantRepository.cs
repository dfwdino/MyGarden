using MyGarden.Domain.Entities;

namespace MyGarden.Domain.Interfaces;

/// <summary>
/// Repository interface for plant data access operations.
/// </summary>
public interface IPlantRepository
{
    /// <summary>
    /// Gets all plants from the data store.
    /// </summary>
    Task<IEnumerable<Plant>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a single plant by its unique identifier. Returns null if not found.
    /// </summary>
    Task<Plant?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a new plant to the data store.
    /// </summary>
    Task AddAsync(Plant plant, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing plant in the data store.
    /// </summary>
    Task UpdateAsync(Plant plant, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a plant from the data store by its unique identifier.
    /// </summary>
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
