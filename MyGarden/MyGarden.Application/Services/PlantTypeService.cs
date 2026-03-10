using MyGarden.Application.DTOs;
using MyGarden.Application.Interfaces;
using MyGarden.Domain.Entities;
using MyGarden.Domain.Interfaces;

namespace MyGarden.Application.Services;

public class PlantTypeService : IPlantTypeService
{
    private readonly IPlantTypeRepository _plantTypeRepository;

    public PlantTypeService(IPlantTypeRepository plantTypeRepository)
    {
        _plantTypeRepository = plantTypeRepository;
    }

    public async Task<IEnumerable<PlantTypeDto>> GetAllPlantTypesAsync(CancellationToken cancellationToken = default)
    {
        var types = await _plantTypeRepository.GetAllAsync(cancellationToken);
        return types.Select(MapToDto);
    }

    public async Task<PlantTypeDto?> GetPlantTypeByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var type = await _plantTypeRepository.GetByIdAsync(id, cancellationToken);
        return type is null ? null : MapToDto(type);
    }

    public async Task<PlantTypeDto> AddPlantTypeAsync(PlantTypeDto dto, CancellationToken cancellationToken = default)
    {
        var plantType = MapToEntity(dto);
        plantType.Id = Guid.NewGuid();
        await _plantTypeRepository.AddAsync(plantType, cancellationToken);
        return MapToDto(plantType);
    }

    public async Task UpdatePlantTypeAsync(PlantTypeDto dto, CancellationToken cancellationToken = default)
    {
        await _plantTypeRepository.UpdateAsync(MapToEntity(dto), cancellationToken);
    }

    public async Task DeletePlantTypeAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _plantTypeRepository.DeleteAsync(id, cancellationToken);
    }

    private static PlantTypeDto MapToDto(PlantType plantType) => new()
    {
        Id = plantType.Id,
        Name = plantType.Name,
        Description = plantType.Description,
    };

    private static PlantType MapToEntity(PlantTypeDto dto) => new()
    {
        Id = dto.Id,
        Name = dto.Name,
        Description = dto.Description,
    };
}
