using System.ComponentModel.DataAnnotations;

namespace CarRental.Models;

public class ReservationCreateViewModel
{
    public int CarId { get; set; }

    [Required(ErrorMessage = "La date de début est obligatoire.")]
    [DataType(DataType.Date)]
    [Display(Name = "Date de début")]
    public DateTime? StartDate { get; set; }

    [Required(ErrorMessage = "La date de fin est obligatoire.")]
    [DataType(DataType.Date)]
    [Display(Name = "Date de fin")]
    public DateTime? EndDate { get; set; }

    public Car? Car { get; set; } // only used to display the car, reloaded from the database on every request
}