using System.Data;
using System.Security.Claims;
using CarRental.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarRental.Controllers;

[Authorize(Roles = "Client")]
public class ReservationsController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        return View(await db.Reservations
            .Include(r => r.Car)
            .Where(r => r.UserId == userId && r.Status != ReservationStatus.Cancelled)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync());
    }

    public async Task<IActionResult> Create(int carId)
    {
        var car = await FindActiveCar(carId);
        return car is null ? NotFound() : View(new ReservationCreateViewModel { CarId = carId, Car = car });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ReservationCreateViewModel model)
    {
        var car = await FindActiveCar(model.CarId);
        if (car is null) return NotFound();
        model.Car = car;

        // comparisons with a missing date are false: the Required message is shown instead
        if (model.StartDate < DateTime.Today)
            ModelState.AddModelError(nameof(model.StartDate), "La date de début ne peut pas être dans le passé.");
        if (model.EndDate <= model.StartDate)
            ModelState.AddModelError(nameof(model.EndDate), "La date de fin doit être après la date de début.");

        if (!ModelState.IsValid) return View(model);

        var start = model.StartDate!.Value;
        var end = model.EndDate!.Value;

        // the check and the insert are one unit: two simultaneous requests cannot both succeed
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);

        // two periods overlap when each one starts before the other ends
        var isTaken = await db.Reservations.AnyAsync(r =>
            r.CarId == car.Id
            && r.Status != ReservationStatus.Cancelled
            && r.StartDate < end
            && r.EndDate > start);

        if (isTaken)
        {
            ModelState.AddModelError("", "Cette voiture n'est pas disponible à ces dates.");
            return View(model);
        }

        db.Reservations.Add(new Reservation
        {
            CarId = car.Id,
            UserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!,
            StartDate = start,
            EndDate = end,
            TotalPrice = (end - start).Days * car.PricePerDay
        });
        await db.SaveChangesAsync();
        await transaction.CommitAsync();

        TempData["Success"] = "Réservation enregistrée. Elle est en attente de confirmation.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var reservation = await db.Reservations.FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);
        if (reservation is null) return NotFound();

        if (!reservation.CanCancel)
        {
            TempData["Error"] = "Cette réservation ne peut plus être annulée.";
            return RedirectToAction(nameof(Index));
        }

        reservation.Status = ReservationStatus.Cancelled;
        await db.SaveChangesAsync();

        TempData["Success"] = "Réservation annulée.";
        return RedirectToAction(nameof(Index));
    }

    private Task<Car?> FindActiveCar(int id) =>
        db.Cars.FirstOrDefaultAsync(c => c.Id == id && c.IsActive);
}
