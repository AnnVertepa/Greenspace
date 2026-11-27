using System.ComponentModel.DataAnnotations;

namespace Greenspace.Models;

public class PlantSpecies
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = null!;
}