using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CarRental.Models;

public class CatalogFilterViewModel
{
    [Display(Name = "Marque")]
    public string? Brand { get; set; }

    [Display(Name = "Catégorie")]
    public int? CategoryId { get; set; }

    [Display(Name = "Prix min (DH)")]
    public decimal? MinPrice { get; set; }

    [Display(Name = "Prix max (DH)")]
    public decimal? MaxPrice { get; set; }

    [Display(Name = "Boîte")]
    public Transmission? Transmission { get; set; }

    [Display(Name = "Carburant")]
    public Fuel? Fuel { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Disponible du")]
    public DateTime? StartDate { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "au")]
    public DateTime? EndDate { get; set; }

    public string? Sort { get; set; } = "price_asc";

    public int Page { get; set; } = 1;

    [BindNever]
    public PaginatedList<Car> Cars { get; set; } = null!;

    [BindNever]
    public SelectList Categories { get; set; } = null!;
}
