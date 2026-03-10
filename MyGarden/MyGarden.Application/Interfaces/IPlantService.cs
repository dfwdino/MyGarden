using MyGarden.Application.DTOs;

namespace MyGarden.Application.Interfaces;

/// <summary>
/// Service interface for plant business logic operations.
/// The UI layer depends on this interface, never on repositories directly.
/// </summary>
public interface IPlantService
{
    /// <summary>
    /// Gets all plants (active and inactive) with their plant type names resolved.
    /// </summary>
    Task<IEnumerable<PlantDto>> GetAllPlantsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a single plant by its unique identifier. Returns null if not found.
    /// </summary>
    Task<PlantDto?> GetPlantByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a new plant and returns the created plant with its assigned Id.
    /// </summary>
    Task<PlantDto> AddPlantAsync(PlantDto plant, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing plant by matching on Id.
    /// </summary>
    Task UpdatePlantAsync(PlantDto plant, CancellationToken cancellationToken = default);

    /// <summary>
    /// Permanently removes a plant from the data store by its unique identifier.
    /// </summary>
    Task DeletePlantAsync(Guid id, CancellationToken cancellationToken = default);
}
