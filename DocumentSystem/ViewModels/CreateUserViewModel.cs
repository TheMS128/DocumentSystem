using System.ComponentModel.DataAnnotations;

namespace DocumentSystem.ViewModels;

public class CreateUserViewModel
{
    [Required] [EmailAddress] public string Email { get; set; }

    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; }

    [Required] [Display(Name = "Имя")] public string FirstName { get; set; }

    [Required] [Display(Name = "Фамилия")] public string LastName { get; set; }

    [Display(Name = "Дата рождения")]
    [DataType(DataType.Date)]
    public DateTime? DateOfBirth { get; set; }

    [Required(ErrorMessage = "Выберите роль")]
    public string Role { get; set; }
}