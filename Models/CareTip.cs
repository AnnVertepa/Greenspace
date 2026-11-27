namespace Greenspace.Models;

public class CareTip
{
    public int Id { get; set; }
    public string SpeciesKey { get; set; } = null!;
    public string TipType { get; set; } = null!;
    public string Text { get; set; } = null!;
}