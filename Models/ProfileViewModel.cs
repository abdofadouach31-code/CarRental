using System.ComponentModel.DataAnnotations;

namespace CarRental.Models;

public class ProfileViewModel
{
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Le nom complet est obligatoire.")]
    [StringLength(100)]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Le téléphone est obligatoire.")]
    [Phone(ErrorMessage = "Numéro invalide.")]
    public string PhoneNumber { get; set; } = "";

    [Required(ErrorMessage = "Le numéro de permis est obligatoire.")]
    [StringLength(30)]
    public string DriverLicenseNumber { get; set; } = "";
}

public class ChangePasswordViewModel
{
    [Required]
    [DataType(DataType.Password)]
    public string CurrentPassword { get; set; } = "";

    [Required]
    [DataType(DataType.Password)]
    public string NewPassword { get; set; } = "";

    [DataType(DataType.Password)]
    [Compare(nameof(NewPassword), ErrorMessage = "Les mots de passe ne correspondent pas.")]
    public string ConfirmNewPassword { get; set; } = "";
}
