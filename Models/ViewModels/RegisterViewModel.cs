using System.ComponentModel.DataAnnotations;

namespace Greenspace.Models.ViewModels;

public class RegisterViewModel
{
    [Required(ErrorMessage = "Укажите имя")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Имя — от 3 до 50 символов")]
    public string UserName { get; set; } = null!;

    [Required(ErrorMessage = "Укажите email")]
    [EmailAddress(ErrorMessage = "Некорректный email")]
    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "Укажите пароль")]
    [MinLength(6, ErrorMessage = "Пароль — минимум 6 символов")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = null!;

    [Compare(nameof(Password), ErrorMessage = "Пароли не совпадают")]
    [DataType(DataType.Password)]
    public string ConfirmPassword { get; set; } = null!;
}