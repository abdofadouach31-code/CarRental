using System.ComponentModel.DataAnnotations;

namespace CarRental.Models;

public class CarReview
{
    public int Id { get; set; }

    public int CarId { get; set; }
    public Car? Car { get; set; }

    [Required]
    public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }

    [Range(1, 5)]
    public int Rating { get; set; }

    [StringLength(500)]
    public string Comment { get; set; } = "";

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
