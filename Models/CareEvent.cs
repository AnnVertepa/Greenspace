using System.ComponentModel.DataAnnotations;

namespace Greenspace.Models;

public class CareEvent
{
    public int Id { get; set; }
    public int PlantId { get; set; }
    public Plant? Plant { get; set; }

    [Required(ErrorMessage = "Тип ухода обязателен")]
    public string EventType { get; set; } = null!;

    [Required]
    [DataType(DataType.Date)]
    [CustomValidation(typeof(CareEvent), nameof(ValidateDateNotInFuture))]
    public DateTime EventDate { get; set; }

    public string? Comment { get; set; }

    public static ValidationResult? ValidateDateNotInFuture(DateTime date, ValidationContext context)
    {
        if (date > DateTime.Now)
            return new ValidationResult("Дата события не может быть в будущем");
        return ValidationResult.Success;
    }
}