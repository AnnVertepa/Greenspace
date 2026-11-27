using System.ComponentModel.DataAnnotations;

namespace Greenspace.Models;

public class PlantTip
{
    public int Id { get; set; }

    [Required]
    public string Species { get; set; } = null!; // Например, "Фикус Бенджамина"

    [Required]
    public string Category { get; set; } = null!; // "Location", "General" или "Watering"

    [Required]
    public string Text { get; set; } = null!; // Сама рекомендация
}