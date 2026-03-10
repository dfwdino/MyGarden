using MyGarden.Domain.Entities;

namespace MyGarden.Domain.Interfaces;

/// <summary>
/// Repository interface for watering log data access operations.
/// </summary>
public interface IWateringLogRepository
{
    /// <summary>
    /// Gets all watering log entries from the data store.
    /// </summary>
    Task<IEnumerable<WateringLog>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all watering log entries for a specific plant.
    /// </summary>
    Task<IEnumerable<WateringLog>> GetByPlantIdAsync(Guid plantId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a single watering log entry by its unique identifier. Returns null if not found.
    /// </summary>
    Task<WateringLog?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a new watering log entry to the data store.
    /// </summary>
    Task AddAsync(WateringLog log, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing watering log entry in the data store.
    /// </summary>
    Task UpdateAsync(WateringLog log, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a watering log entry from the data store by its unique identifier.
    /// </summary>
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
