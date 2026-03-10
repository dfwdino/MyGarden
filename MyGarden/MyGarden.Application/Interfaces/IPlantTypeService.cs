using MyGarden.Application.DTOs;

namespace MyGarden.Application.Interfaces;

/// <summary>
/// Service interface for plant type business logic operations.
/// Plant types categorize plants (e.g., Vegetable, Herb, Flower).
/// </summary>
public interface IPlantTypeService
{
    /// <summary>
    /// Gets all plant types available in the system.
    /// </summary>
    Task<IEnumerable<PlantTypeDto>> GetAllPlantTypesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a single plant type by its unique identifier. Returns null if not found.
    /// </summary>
    Task<PlantTypeDto?> GetPlantTypeByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a new plant type and returns it with its assigned Id.
    /// </summary>
    Task<PlantTypeDto> AddPlantTypeAsync(PlantTypeDto plantType, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing plant type by matching on Id.
    /// </summary>
    Task UpdatePlantTypeAsync(PlantTypeDto plantType, CancellationToken cancellationToken = default);

    /// <summary>
    /// Permanently removes a plant type from the data store by its unique identifier.
    /// </summary>
    Task DeletePlantTypeAsync(Guid id, CancellationToken cancellationToken = default);
}
