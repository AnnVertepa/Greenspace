namespace Greenspace.Models;

public class CareEvent
{
    public int Id { get; set; }
    public int PlantId { get; set; }
    public Plant? Plant { get; set; }
    public string EventType { get; set; } = null!;
    public DateTime EventDate { get; set; }
    public string? Comment { get; set; }
}