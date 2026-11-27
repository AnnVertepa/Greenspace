using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Greenspace.Models;

public class Plant
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Название обязательно")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Название должно быть от 2 до 50 символов")]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "Вид растения обязателен")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Вид должен быть от 2 до 100 символов")]
    public string Species { get; set; } = null!;

    public string? Location { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [CustomValidation(typeof(Plant), nameof(ValidateDateNotInFuture))]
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

    public static ValidationResult? ValidateDateNotInFuture(DateTime date, ValidationContext context)
    {
        if (date > DateTime.Now)
            return new ValidationResult("Дата приобретения не может быть в будущем");
        return ValidationResult.Success;
    }
}