using MyGarden.Application.DTOs;
using MyGarden.Application.Interfaces;
using MyGarden.Domain.Entities;
using MyGarden.Domain.Interfaces;

namespace MyGarden.Application.Services;

public class PlantService : IPlantService
{
    private readonly IPlantRepository _plantRepository;
    private readonly IPlantTypeRepository _plantTypeRepository;

    public PlantService(IPlantRepository plantRepository, IPlantTypeRepository plantTypeRepository)
    {
        _plantRepository = plantRepository;
        _plantTypeRepository = plantTypeRepository;
    }

    public async Task<IEnumerable<PlantDto>> GetAllPlantsAsync(CancellationToken cancellationToken = default)
    {
        var plants = await _plantRepository.GetAllAsync(cancellationToken);
        var plantTypes = await _plantTypeRepository.GetAllAsync(cancellationToken);
        var typeNameMap = plantTypes.ToDictionary(pt => pt.Id, pt => pt.Name);

        return plants.Select(p => MapToDto(p, typeNameMap.GetValueOrDefault(p.PlantTypeId, string.Empty)));
    }

    public async Task<PlantDto?> GetPlantByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var plant = await _plantRepository.GetByIdAsync(id, cancellationToken);
        if (plant is null) return null;

        var plantType = await _plantTypeRepository.GetByIdAsync(plant.PlantTypeId, cancellationToken);
        return MapToDto(plant, plantType?.Name ?? string.Empty);
    }

    public async Task<PlantDto> AddPlantAsync(PlantDto dto, CancellationToken cancellationToken = default)
    {
        var plant = MapToEntity(dto);
        plant.Id = Guid.NewGuid();
        await _plantRepository.AddAsync(plant, cancellationToken);

        var plantType = await _plantTypeRepository.GetByIdAsync(plant.PlantTypeId, cancellationToken);
        return MapToDto(plant, plantType?.Name ?? string.Empty);
    }

    public async Task UpdatePlantAsync(PlantDto dto, CancellationToken cancellationToken = default)
    {
        await _plantRepository.UpdateAsync(MapToEntity(dto), cancellationToken);
    }

    public async Task DeletePlantAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _plantRepository.DeleteAsync(id, cancellationToken);
    }

    private static PlantDto MapToDto(Plant plant, string plantTypeName) => new()
    {
        Id = plant.Id,
        Name = plant.Name,
        PlantTypeId = plant.PlantTypeId,
        PlantTypeName = plantTypeName,
        Zone = plant.Zone,
        PlantedDate = plant.PlantedDate,
        ExpectedHarvestDate = plant.ExpectedHarvestDate,
        WaterFrequencyDays = plant.WaterFrequencyDays,
        Notes = plant.Notes,
        IsActive = plant.IsActive,
    };

    private static Plant MapToEntity(PlantDto dto) => new()
    {
        Id = dto.Id,
        Name = dto.Name,
        PlantTypeId = dto.PlantTypeId,
        Zone = dto.Zone,
        PlantedDate = dto.PlantedDate,
        ExpectedHarvestDate = dto.ExpectedHarvestDate,
        WaterFrequencyDays = dto.WaterFrequencyDays,
        Notes = dto.Notes,
        IsActive = dto.IsActive,
    };
}
