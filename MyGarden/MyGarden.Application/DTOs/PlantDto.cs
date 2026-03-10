namespace MyGarden.Application.DTOs;

public class PlantDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid PlantTypeId { get; set; }
    public string PlantTypeName { get; set; } = string.Empty;
    public string Zone { get; set; } = string.Empty;
    public DateOnly? PlantedDate { get; set; }
    public DateOnly? ExpectedHarvestDate { get; set; }
    public int WaterFrequencyDays { get; set; }
    public string Notes { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}
