using System.ComponentModel.DataAnnotations;

namespace Greenspace.Models.ViewModels;

public class CareEventFormViewModel
{
    public int PlantId { get; set; }

    [Required(ErrorMessage = "Выберите тип ухода")]
    public string EventType { get; set; } = null!;

    [Required(ErrorMessage = "Укажите дату")]
    [DataType(DataType.Date)]
    public DateTime EventDate { get; set; } = DateTime.Today;

    [StringLength(500)]
    public string? Comment { get; set; }
}