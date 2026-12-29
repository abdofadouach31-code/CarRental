using CarRental.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarRental.Controllers;

public class HomeController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var featured = await db.Cars
            .Include(c => c.Category)
            .Include(c => c.Reviews)
            .Where(c => c.IsActive)
            .OrderByDescending(c => c.Reservations.Count(r =>
                r.Status == ReservationStatus.Confirmed || r.Status == ReservationStatus.Completed))
            .ThenByDescending(c => c.Year)
            .ThenBy(c => c.PricePerDay)
            .Take(6)
            .ToListAsync();

        ViewBag.TotalCars = await db.Cars.CountAsync(c => c.IsActive);
        ViewBag.TotalReviews = await db.CarReviews.CountAsync();
        ViewBag.AvgRating = await db.CarReviews.AnyAsync()
            ? await db.CarReviews.AverageAsync(r => (double)r.Rating)
            : 0.0;

        return View(featured);
    }

    // shown by UseExceptionHandler in production
    public IActionResult Error() => View();

    // shown by UseStatusCodePagesWithReExecute
    public IActionResult HttpError(int code) => View(code);
}
