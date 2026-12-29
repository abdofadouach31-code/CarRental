using System.Text;
using CarRental.Models;
using CarRental.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarRental.Controllers;

[Authorize(Roles = "Admin")]
public class AdminReservationsController(AppDbContext db, ILang lang) : Controller
{
    public async Task<IActionResult> Index(ReservationStatus? status, int page = 1)
    {
        IQueryable<Reservation> reservations = db.Reservations
            .Include(r => r.Car)
            .Include(r => r.User);

        if (status is not null)
            reservations = reservations.Where(r => r.Status == status.Value);

        ViewBag.Status = status;
        ViewBag.PendingCount = await db.Reservations.CountAsync(r => r.Status == ReservationStatus.Pending);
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
            TempData["Success"] = lang.T("Statut mis à jour.", "Status updated.");
        }
        else
        {
            TempData["Error"] = lang.T(
                "Ce changement de statut n'est pas possible.",
                "This status change is not allowed.");
        }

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
            TempData["Success"] = lang.T("Réservation supprimée.", "Reservation deleted.");
        }
        else
        {
            TempData["Error"] = lang.T(
                "Seules les réservations annulées peuvent être supprimées.",
                "Only cancelled reservations can be deleted.");
        }

        return RedirectToAction(nameof(Index), new { status, page });
    }

    [HttpGet]
    public async Task<IActionResult> ExportCsv(ReservationStatus? status)
    {
        IQueryable<Reservation> query = db.Reservations
            .Include(r => r.Car)
            .Include(r => r.User);

        if (status is not null)
            query = query.Where(r => r.Status == status.Value);

        var rows = await query.OrderByDescending(r => r.CreatedAt).ToListAsync();

        var sb = new StringBuilder();
        sb.AppendLine("Id,Client,Email,Car,StartDate,EndDate,Days,TotalDH,Status,CreatedAt");
        foreach (var r in rows)
        {
            var days = (r.EndDate.Date - r.StartDate.Date).Days;
            sb.AppendLine(string.Join(",",
                r.Id,
                Csv(r.User?.FullName ?? ""),
                Csv(r.User?.Email ?? ""),
                Csv($"{r.Car?.Brand} {r.Car?.Model}".Trim()),
                r.StartDate.ToString("yyyy-MM-dd"),
                r.EndDate.ToString("yyyy-MM-dd"),
                days,
                r.TotalPrice.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture),
                Csv(lang.EnumText(r.Status)),
                r.CreatedAt.ToString("yyyy-MM-dd HH:mm")));
        }

        // UTF-8 BOM so Excel opens French accents properly
        var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
        var fileName = $"reservations-{DateTime.Today:yyyyMMdd}.csv";
        return File(bytes, "text/csv; charset=utf-8", fileName);
    }

    private static string Csv(string value)
    {
        // Guard against spreadsheet formula injection
        if (value.Length > 0 && (value[0] is '=' or '+' or '-' or '@' or '\t' or '\r'))
            value = "'" + value;
        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }

    private static bool IsAllowed(ReservationStatus from, ReservationStatus to) =>
        (from, to) is (ReservationStatus.Pending, ReservationStatus.Confirmed)
            or (ReservationStatus.Pending, ReservationStatus.Cancelled)
            or (ReservationStatus.Confirmed, ReservationStatus.Completed)
            or (ReservationStatus.Confirmed, ReservationStatus.Cancelled);
}
