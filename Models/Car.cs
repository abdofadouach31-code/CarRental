using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarRental.Models;

public enum Transmission
{
    [Display(Name = "Manuelle")] Manual,
    [Display(Name = "Automatique")] Automatic
}

public enum Fuel
{
    [Display(Name = "Essence")] Petrol,
    Diesel,
    [Display(Name = "Hybride")] Hybrid,
    [Display(Name = "Électrique")] Electric
}

public class Car
{
    public int Id { get; set; }

    [Required(ErrorMessage = "La marque est obligatoire.")]
    [StringLength(50)]
    [Display(Name = "Marque")]
    public string Brand { get; set; } = "";

    [Required(ErrorMessage = "Le modèle est obligatoire.")]
    [StringLength(50)]
    [Display(Name = "Modèle")]
    public string Model { get; set; } = "";

    [Range(2000, 2027, ErrorMessage = "Année entre {1} et {2}.")]
    [Display(Name = "Année")]
    public int Year { get; set; }

    [Range(1, 10000, ErrorMessage = "Prix entre {1} et {2}.")]
    [Column(TypeName = "decimal(10,2)")]
    [Display(Name = "Prix par jour (DH)")]
    public decimal PricePerDay { get; set; }

    [Display(Name = "Boîte")]
    public Transmission Transmission { get; set; }

    [Display(Name = "Carburant")]
    public Fuel Fuel { get; set; }

    [Range(2, 9, ErrorMessage = "Entre {1} et {2} places.")]
    [Display(Name = "Places")]
    public int Seats { get; set; }

    public string? ImagePath { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "Catégorie")]
    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public List<Reservation> Reservations { get; set; } = [];

    public List<CarReview> Reviews { get; set; } = [];
}
