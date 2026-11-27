using System.ComponentModel.DataAnnotations.Schema;

namespace Greenspace.Models;

public class Plant
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Species { get; set; } = null!;
    public string? Location { get; set; }
    public DateTime AcquiredAt { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }

    [NotMapped]
    public string? SpeciesKey => Species.ToLower() switch
    {
        var s when s.Contains("кактус")  => "cactus",
        var s when s.Contains("фикус")   => "ficus",
        var s when s.Contains("орхидея") => "orchid",
        _ => null
    };
}