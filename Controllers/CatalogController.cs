using System.Security.Claims;
using CarRental.Models;
using CarRental.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CarRental.Controllers;

public class CatalogController(AppDbContext db, ILang lang) : Controller
{
    private const int PageSize = 6;

    public async Task<IActionResult> Index(CatalogFilterViewModel filter)
    {
        var cars = db.Cars
            .Include(c => c.Category)
            .Include(c => c.Reviews)
            .Where(c => c.IsActive);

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
                ModelState.AddModelError("", lang.T(
                    "Pour filtrer par disponibilité, choisissez une date de début et une date de fin postérieure.",
                    "To filter by availability, select a start date and a later end date."));
            }
            else
            {
                var start = filter.StartDate.Value;
                var end = filter.EndDate.Value;

                cars = cars.Where(c => !c.Reservations.Any(r =>
                    r.Status != ReservationStatus.Cancelled && r.StartDate < end && r.EndDate > start));
            }
        }

        cars = (filter.Sort ?? "price_asc") switch
        {
            "price_desc" => cars.OrderByDescending(c => c.PricePerDay),
            "year_desc" => cars.OrderByDescending(c => c.Year).ThenBy(c => c.PricePerDay),
            "name_asc" => cars.OrderBy(c => c.Brand).ThenBy(c => c.Model),
            "rating_desc" => cars
                .OrderByDescending(c => c.Reviews.Any() ? c.Reviews.Average(r => (double)r.Rating) : 0.0)
                .ThenByDescending(c => c.Reviews.Count)
                .ThenBy(c => c.PricePerDay),
            _ => cars.OrderBy(c => c.PricePerDay)
        };

        filter.Cars = await PaginatedList<Car>.CreateAsync(cars, filter.Page, PageSize);
        filter.Categories = new SelectList(await db.Categories.OrderBy(c => c.Name).ToListAsync(), "Id", "Name");
        return View(filter);
    }

    public async Task<IActionResult> Details(int id)
    {
        var car = await db.Cars
            .Include(c => c.Category)
            .Include(c => c.Reviews)
                .ThenInclude(r => r.User)
            .FirstOrDefaultAsync(c => c.Id == id && c.IsActive);
        if (car is null) return NotFound();

        ViewBag.Bookings = await db.Reservations
            .Where(r => r.CarId == id && r.Status != ReservationStatus.Cancelled && r.EndDate > DateTime.Today)
            .OrderBy(r => r.StartDate)
            .ToListAsync();

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var canReview = false;
        CarReview? myReview = null;
        if (userId is not null && User.IsInRole("Client"))
        {
            canReview = await db.Reservations.AnyAsync(r =>
                r.CarId == id && r.UserId == userId && r.Status == ReservationStatus.Completed);
            myReview = car.Reviews.FirstOrDefault(r => r.UserId == userId);
        }

        ViewBag.CanReview = canReview;
        ViewBag.MyReview = myReview;
        return View(car);
    }

    [Authorize(Roles = "Client")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddReview(int carId, int rating, string? comment)
    {
        var car = await db.Cars.FirstOrDefaultAsync(c => c.Id == carId && c.IsActive);
        if (car is null) return NotFound();

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var hasCompleted = await db.Reservations.AnyAsync(r =>
            r.CarId == carId && r.UserId == userId && r.Status == ReservationStatus.Completed);

        if (!hasCompleted)
        {
            TempData["ReviewError"] = lang.T(
                "Vous devez avoir terminé une location de cette voiture pour laisser un avis.",
                "You must complete a rental of this car before leaving a review.");
            return RedirectToAction(nameof(Details), new { id = carId });
        }

        if (rating is < 1 or > 5)
        {
            TempData["ReviewError"] = lang.T(
                "Veuillez sélectionner une note entre 1 et 5 étoiles.",
                "Please select a rating between 1 and 5 stars.");
            return RedirectToAction(nameof(Details), new { id = carId });
        }

        var cleanComment = (comment ?? "").Trim();
        if (cleanComment.Length > 500) cleanComment = cleanComment[..500];

        var existing = await db.CarReviews.FirstOrDefaultAsync(r => r.CarId == carId && r.UserId == userId);
        if (existing is not null)
        {
            existing.Rating = rating;
            existing.Comment = cleanComment;
            existing.CreatedAt = DateTime.Now;
            TempData["ReviewSuccess"] = lang.T("Votre avis a été mis à jour.", "Your review has been updated.");
        }
        else
        {
            db.CarReviews.Add(new CarReview
            {
                CarId = carId,
                UserId = userId,
                Rating = rating,
                Comment = cleanComment,
                CreatedAt = DateTime.Now
            });
            TempData["ReviewSuccess"] = lang.T("Merci pour votre avis !", "Thank you for your review!");
        }

        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id = carId });
    }

    [Authorize]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteReview(int id)
    {
        var review = await db.CarReviews.FindAsync(id);
        if (review is null) return NotFound();

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (review.UserId != userId && !User.IsInRole("Admin"))
            return Forbid();

        var carId = review.CarId;
        db.CarReviews.Remove(review);
        await db.SaveChangesAsync();
        TempData["ReviewSuccess"] = lang.T("Avis supprimé.", "Review deleted.");
        return RedirectToAction(nameof(Details), new { id = carId });
    }
}
