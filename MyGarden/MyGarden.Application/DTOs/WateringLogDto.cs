namespace MyGarden.Application.DTOs;

public class WateringLogDto
{
    public Guid Id { get; set; }
    public Guid PlantId { get; set; }
    public string PlantName { get; set; } = string.Empty;
    public DateOnly WateredDate { get; set; }
    public string Notes { get; set; } = string.Empty;
}
