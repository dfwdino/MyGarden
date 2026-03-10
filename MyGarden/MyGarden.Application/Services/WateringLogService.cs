using MyGarden.Application.DTOs;
using MyGarden.Application.Interfaces;
using MyGarden.Domain.Entities;
using MyGarden.Domain.Interfaces;

namespace MyGarden.Application.Services;

public class WateringLogService : IWateringLogService
{
    private readonly IWateringLogRepository _wateringLogRepository;
    private readonly IPlantRepository _plantRepository;

    public WateringLogService(IWateringLogRepository wateringLogRepository, IPlantRepository plantRepository)
    {
        _wateringLogRepository = wateringLogRepository;
        _plantRepository = plantRepository;
    }

    public async Task<IEnumerable<WateringLogDto>> GetAllWateringLogsAsync(CancellationToken cancellationToken = default)
    {
        var logs = await _wateringLogRepository.GetAllAsync(cancellationToken);
        var plants = await _plantRepository.GetAllAsync(cancellationToken);
        var plantNameMap = plants.ToDictionary(p => p.Id, p => p.Name);

        return logs
            .OrderByDescending(l => l.WateredDate)
            .Select(l => MapToDto(l, plantNameMap.GetValueOrDefault(l.PlantId, string.Empty)));
    }

    public async Task<IEnumerable<WateringLogDto>> GetWateringLogsByPlantIdAsync(Guid plantId, CancellationToken cancellationToken = default)
    {
        var logs = await _wateringLogRepository.GetByPlantIdAsync(plantId, cancellationToken);
        var plant = await _plantRepository.GetByIdAsync(plantId, cancellationToken);
        var plantName = plant?.Name ?? string.Empty;

        return logs
            .OrderByDescending(l => l.WateredDate)
            .Select(l => MapToDto(l, plantName));
    }

    public async Task<WateringLogDto> AddWateringLogAsync(WateringLogDto dto, CancellationToken cancellationToken = default)
    {
        var log = MapToEntity(dto);
        log.Id = Guid.NewGuid();
        await _wateringLogRepository.AddAsync(log, cancellationToken);

        var plant = await _plantRepository.GetByIdAsync(log.PlantId, cancellationToken);
        return MapToDto(log, plant?.Name ?? string.Empty);
    }

    public async Task UpdateWateringLogAsync(WateringLogDto dto, CancellationToken cancellationToken = default)
    {
        await _wateringLogRepository.UpdateAsync(MapToEntity(dto), cancellationToken);
    }

    public async Task DeleteWateringLogAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _wateringLogRepository.DeleteAsync(id, cancellationToken);
    }

    private static WateringLogDto MapToDto(WateringLog log, string plantName) => new()
    {
        Id = log.Id,
        PlantId = log.PlantId,
        PlantName = plantName,
        WateredDate = log.WateredDate,
        Notes = log.Notes,
    };

    private static WateringLog MapToEntity(WateringLogDto dto) => new()
    {
        Id = dto.Id,
        PlantId = dto.PlantId,
        WateredDate = dto.WateredDate,
        Notes = dto.Notes,
    };
}
