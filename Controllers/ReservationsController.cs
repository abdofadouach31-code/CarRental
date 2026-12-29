using System.Data;
using System.Security.Claims;
using CarRental.Models;
using CarRental.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarRental.Controllers;

[Authorize]
public class ReservationsController(AppDbContext db, ILang lang) : Controller
{
    [Authorize(Roles = "Client")]
    public async Task<IActionResult> Index(bool showCancelled = false)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var query = db.Reservations
            .Include(r => r.Car)
            .Where(r => r.UserId == userId);

        if (!showCancelled)
            query = query.Where(r => r.Status != ReservationStatus.Cancelled);

        ViewBag.ShowCancelled = showCancelled;
        ViewBag.CancelledCount = await db.Reservations.CountAsync(r =>
            r.UserId == userId && r.Status == ReservationStatus.Cancelled);

        return View(await query.OrderByDescending(r => r.CreatedAt).ToListAsync());
    }

    [Authorize(Roles = "Client")]
    public async Task<IActionResult> Create(int carId, DateTime? start = null)
    {
        var car = await db.Cars.Include(c => c.Category).FirstOrDefaultAsync(c => c.Id == carId && c.IsActive);
        if (car is null) return NotFound();

        var model = new ReservationCreateViewModel { CarId = carId, Car = car };
        if (start is not null && start.Value.Date >= DateTime.Today)
        {
            model.StartDate = start.Value.Date;
            model.EndDate = start.Value.Date.AddDays(1);
        }
        return View(model);
    }

    [Authorize(Roles = "Client")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ReservationCreateViewModel model)
    {
        var car = await db.Cars.Include(c => c.Category).FirstOrDefaultAsync(c => c.Id == model.CarId && c.IsActive);
        if (car is null) return NotFound();
        model.Car = car;

        if (model.StartDate < DateTime.Today)
            ModelState.AddModelError(nameof(model.StartDate), lang.T(
                "La date de début ne peut pas être dans le passé.",
                "Start date cannot be in the past."));
        if (model.EndDate <= model.StartDate)
            ModelState.AddModelError(nameof(model.EndDate), lang.T(
                "La date de fin doit être après la date de début.",
                "End date must be after start date."));

        if (!ModelState.IsValid) return View(model);

        var start = model.StartDate!.Value;
        var end = model.EndDate!.Value;

        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);

        var isTaken = await db.Reservations
            .Where(r => r.CarId == car.Id)
            .AnyAsync(ReservationRules.Overlaps(start, end));

        if (isTaken)
        {
            ModelState.AddModelError("", lang.T(
                "Cette voiture n'est pas disponible à ces dates.",
                "This car is not available for the selected dates."));
            return View(model);
        }

        db.Reservations.Add(new Reservation
        {
            CarId = car.Id,
            UserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!,
            StartDate = start,
            EndDate = end,
            TotalPrice = ReservationRules.CalculateTotal(start, end, car.PricePerDay)
        });
        await db.SaveChangesAsync();
        await transaction.CommitAsync();

        TempData["Success"] = lang.T(
            "Réservation enregistrée. Elle est en attente de confirmation.",
            "Booking submitted. It is now pending confirmation.");
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Client")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var reservation = await db.Reservations.FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);
        if (reservation is null) return NotFound();

        if (!reservation.CanCancel)
        {
            TempData["Error"] = lang.T(
                "Cette réservation ne peut plus être annulée.",
                "This reservation can no longer be cancelled.");
            return RedirectToAction(nameof(Index));
        }

        reservation.Status = ReservationStatus.Cancelled;
        await db.SaveChangesAsync();

        TempData["Success"] = lang.T("Réservation annulée.", "Reservation cancelled.");
        return RedirectToAction(nameof(Index));
    }

    // Printable receipt / contract — accessible to the owning Client or an Admin
    public async Task<IActionResult> Receipt(int id)
    {
        var reservation = await db.Reservations
            .Include(r => r.Car)
                .ThenInclude(c => c!.Category)
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.Id == id);
        if (reservation is null) return NotFound();

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (reservation.UserId != userId && !User.IsInRole("Admin"))
            return Forbid();

        return View(reservation);
    }
}
