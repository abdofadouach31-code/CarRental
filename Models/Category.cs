using System.ComponentModel.DataAnnotations;

namespace CarRental.Models;

public class Category
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [StringLength(50)]
    [Display(Name = "Nom")]
    public string Name { get; set; } = "";

    public List<Car> Cars { get; set; } = [];
}
