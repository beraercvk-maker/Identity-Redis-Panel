using System.ComponentModel.DataAnnotations;

namespace Identity.Models
{
public class UserCreateModel
   {
    [Required(ErrorMessage = "Kullanici adi zorunludur.")]
    [MinLength(3, ErrorMessage = "Kullanici adi en az 3 karakter olmali.")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email zorunludur.")]
    [EmailAddress(ErrorMessage = "Gecerli bir email giriniz.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Sifre zorunludur.")]
    [DataType(DataType.Password)]
    [MinLength(6, ErrorMessage = "Sifre en az 6 karakter olmali.")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Sifre tekrari zorunludur.")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Sifreler ayni olmali.")]
    public string ConfirmPassword { get; set; } = string.Empty;

    public string? Gender { get; set; }
}
}