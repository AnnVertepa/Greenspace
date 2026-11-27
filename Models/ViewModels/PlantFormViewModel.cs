using System.ComponentModel.DataAnnotations;

namespace Greenspace.Models.ViewModels;

public class PlantFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Название обязательно")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Название — от 2 до 50 символов")]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "Вид обязателен")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Вид — от 2 до 100 символов")]
    public string Species { get; set; } = null!;

    [StringLength(100)]
    public string? Location { get; set; }

    [Required(ErrorMessage = "Укажите дату приобретения")]
    [DataType(DataType.Date)]
    public DateTime AcquiredAt { get; set; } = DateTime.Today;
}