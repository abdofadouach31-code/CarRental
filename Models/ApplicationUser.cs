using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace CarRental.Models;

public class ApplicationUser : IdentityUser
{
    [Required, StringLength(100)]
    public string FullName { get; set; } = "";

    [Required, StringLength(30)]
    public string DriverLicenseNumber { get; set; } = "";

    public List<Reservation> Reservations { get; set; } = [];
}
