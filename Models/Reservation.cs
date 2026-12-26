using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarRental.Models;

public enum ReservationStatus
{
    [Display(Name = "En attente")] Pending,
    [Display(Name = "Confirmée")] Confirmed,
    [Display(Name = "Annulée")] Cancelled,
    [Display(Name = "Terminée")] Completed
}

public class Reservation
{
    public int Id { get; set; }

    public int CarId { get; set; }
    public Car? Car { get; set; }

    [Required]
    public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }

    [DataType(DataType.Date)]
    public DateTime StartDate { get; set; }

    [DataType(DataType.Date)]
    public DateTime EndDate { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal TotalPrice { get; set; }

    public ReservationStatus Status { get; set; } = ReservationStatus.Pending;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    [NotMapped]
    public bool CanCancel =>
    Status is ReservationStatus.Pending or ReservationStatus.Confirmed && StartDate > DateTime.Today;
}