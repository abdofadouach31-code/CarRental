using CarRental.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarRental.Controllers;

[Authorize(Roles = "Admin")]
public class AdminReservationsController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index(ReservationStatus? status, int page = 1)
    {
        IQueryable<Reservation> reservations = db.Reservations
            .Include(r => r.Car)
            .Include(r => r.User);

        if (status is not null)
            reservations = reservations.Where(r => r.Status == status.Value);

        ViewBag.Status = status;
        return View(await PaginatedList<Reservation>.CreateAsync(
            reservations.OrderByDescending(r => r.CreatedAt), page, 10));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SetStatus(int id, ReservationStatus newStatus, ReservationStatus? status, int page = 1)
    {
        var reservation = await db.Reservations.FindAsync(id);
        if (reservation is null) return NotFound();

        if (IsAllowed(reservation.Status, newStatus))
        {
            reservation.Status = newStatus;
            await db.SaveChangesAsync();
            TempData["Success"] = "Statut mis à jour.";
        }
        else
        {
            TempData["Error"] = "Ce changement de statut n'est pas possible.";
        }

        // status and page come back so the admin stays on the same filtered page
        return RedirectToAction(nameof(Index), new { status, page });
    }


    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, ReservationStatus? status, int page = 1)
    {
        var reservation = await db.Reservations.FindAsync(id);
        if (reservation is null) return NotFound();

        if (reservation.Status == ReservationStatus.Cancelled)
        {
            db.Reservations.Remove(reservation);
            await db.SaveChangesAsync();
            TempData["Success"] = "Réservation supprimée.";
        }
        else
        {
            TempData["Error"] = "Seules les réservations annulées peuvent être supprimées.";
        }

        return RedirectToAction(nameof(Index), new { status, page });
    }


    private static bool IsAllowed(ReservationStatus from, ReservationStatus to) =>
        (from, to) is (ReservationStatus.Pending, ReservationStatus.Confirmed)
            or (ReservationStatus.Pending, ReservationStatus.Cancelled)
            or (ReservationStatus.Confirmed, ReservationStatus.Completed)
            or (ReservationStatus.Confirmed, ReservationStatus.Cancelled);
}
