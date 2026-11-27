using System.ComponentModel.DataAnnotations;

namespace Greenspace.Models.ViewModels;

public class PlantFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введите название растения")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Название должно быть от 2 до 50 символов")]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "Выберите вид растения")]
    public string Species { get; set; } = null!;

    public string? Location { get; set; }

    [Required(ErrorMessage = "Укажите дату приобретения")]
    [DataType(DataType.Date)]
    public DateTime AcquiredAt { get; set; } = DateTime.Today;
}