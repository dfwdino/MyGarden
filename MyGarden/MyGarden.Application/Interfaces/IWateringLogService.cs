using MyGarden.Application.DTOs;

namespace MyGarden.Application.Interfaces;

/// <summary>
/// Service interface for watering log business logic operations.
/// Tracks when each plant was watered and any related notes.
/// </summary>
public interface IWateringLogService
{
    /// <summary>
    /// Gets all watering log entries across all plants.
    /// </summary>
    Task<IEnumerable<WateringLogDto>> GetAllWateringLogsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all watering log entries for a specific plant, ordered by date descending.
    /// </summary>
    Task<IEnumerable<WateringLogDto>> GetWateringLogsByPlantIdAsync(Guid plantId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a new watering log entry and returns it with its assigned Id.
    /// </summary>
    Task<WateringLogDto> AddWateringLogAsync(WateringLogDto log, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing watering log entry by matching on Id.
    /// </summary>
    Task UpdateWateringLogAsync(WateringLogDto log, CancellationToken cancellationToken = default);

    /// <summary>
    /// Permanently removes a watering log entry from the data store by its unique identifier.
    /// </summary>
    Task DeleteWateringLogAsync(Guid id, CancellationToken cancellationToken = default);
}
