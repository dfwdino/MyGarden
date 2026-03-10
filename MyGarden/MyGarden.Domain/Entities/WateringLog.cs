namespace MyGarden.Domain.Entities;

public class WateringLog
{
    public Guid Id { get; set; }
    public Guid PlantId { get; set; }
    public DateOnly WateredDate { get; set; }
    public string Notes { get; set; } = string.Empty;
}
