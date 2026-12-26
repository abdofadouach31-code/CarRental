using CarRental.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CarRental.Controllers;

public class CatalogController(AppDbContext db) : Controller
{
    private const int PageSize = 6;

    public async Task<IActionResult> Index(CatalogFilterViewModel filter)
    {
        var cars = db.Cars.Include(c => c.Category).Where(c => c.IsActive);

        if (!string.IsNullOrWhiteSpace(filter.Brand))
            cars = cars.Where(c => c.Brand.Contains(filter.Brand));
        if (filter.CategoryId is not null)
            cars = cars.Where(c => c.CategoryId == filter.CategoryId.Value);
        if (filter.MinPrice is not null)
            cars = cars.Where(c => c.PricePerDay >= filter.MinPrice.Value);
        if (filter.MaxPrice is not null)
            cars = cars.Where(c => c.PricePerDay <= filter.MaxPrice.Value);
        if (filter.Transmission is not null)
            cars = cars.Where(c => c.Transmission == filter.Transmission.Value);
        if (filter.Fuel is not null)
            cars = cars.Where(c => c.Fuel == filter.Fuel.Value);

        if (filter.StartDate is not null || filter.EndDate is not null)
        {
            if (filter.StartDate is null || filter.EndDate is null || filter.EndDate <= filter.StartDate)
            {
                ModelState.AddModelError("", "Pour filtrer par disponibilité, choisissez une date de début et une date de fin postérieure.");
            }
            else
            {
                var start = filter.StartDate.Value;
                var end = filter.EndDate.Value;

                // same overlap rule as the booking: keep only cars with no non-cancelled reservation in the period
                cars = cars.Where(c => !c.Reservations.Any(r =>
                    r.Status != ReservationStatus.Cancelled && r.StartDate < end && r.EndDate > start));
            }
        }

        filter.Cars = await PaginatedList<Car>.CreateAsync(cars.OrderBy(c => c.PricePerDay), filter.Page, PageSize);
        filter.Categories = new SelectList(await db.Categories.OrderBy(c => c.Name).ToListAsync(), "Id", "Name");
        return View(filter);
    }

    public async Task<IActionResult> Details(int id)
    {
        var car = await db.Cars
            .Include(c => c.Category)
            .FirstOrDefaultAsync(c => c.Id == id && c.IsActive);
        if (car is null) return NotFound();

        ViewBag.Bookings = await db.Reservations
            .Where(r => r.CarId == id && r.Status != ReservationStatus.Cancelled && r.EndDate > DateTime.Today)
            .OrderBy(r => r.StartDate)
            .ToListAsync();

        return View(car);
    }
}