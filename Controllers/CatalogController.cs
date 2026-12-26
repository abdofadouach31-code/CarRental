using CarRental.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarRental.Controllers;

public class CatalogController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index() =>
        View(await db.Cars
            .Include(c => c.Category)
            .Where(c => c.IsActive)
            .OrderBy(c => c.PricePerDay)
            .ToListAsync());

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