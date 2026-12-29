using CarRental.Models;
using CarRental.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarRental.Controllers;

[Authorize(Roles = "Admin")]
public class DashboardController(AppDbContext db, ILang lang) : Controller
{
    public async Task<IActionResult> Index()
    {
        var today = DateTime.Today;
        var monthStart = new DateTime(today.Year, today.Month, 1);

        var counted = db.Reservations.Where(r =>
            r.Status == ReservationStatus.Confirmed || r.Status == ReservationStatus.Completed);

        var model = new DashboardViewModel
        {
            TotalCars = await db.Cars.CountAsync(),

            ActiveReservations = await db.Reservations.CountAsync(r =>
                (r.Status == ReservationStatus.Pending || r.Status == ReservationStatus.Confirmed)
                && r.EndDate >= today),

            PendingReservations = await db.Reservations.CountAsync(r =>
                r.Status == ReservationStatus.Pending),

            MonthlyRevenue = await counted
                .Where(r => r.StartDate >= monthStart && r.StartDate < monthStart.AddMonths(1))
                .SumAsync(r => r.TotalPrice)
        };

        var top = await db.Cars
            .Select(c => new
            {
                Name = c.Brand + " " + c.Model,
                Count = c.Reservations.Count(r =>
                    r.Status == ReservationStatus.Confirmed || r.Status == ReservationStatus.Completed)
            })
            .Where(x => x.Count > 0)
            .OrderByDescending(x => x.Count)
            .Take(5)
            .ToListAsync();
        model.TopCars = top.Select(x => new TopCar(x.Name, x.Count)).ToList();

        // 12 months: 5 back and 6 ahead of the current month
        var first = monthStart.AddMonths(-5);
        var end = monthStart.AddMonths(7);

        var perMonth = await counted
            .Where(r => r.StartDate >= first && r.StartDate < end)
            .GroupBy(r => new { r.StartDate.Year, r.StartDate.Month })
            .Select(g => new { g.Key.Year, g.Key.Month, Count = g.Count(), Revenue = g.Sum(x => x.TotalPrice) })
            .ToListAsync();

        var culture = lang.Culture;
        for (var month = first; month < end; month = month.AddMonths(1))
        {
            model.MonthLabels.Add(month.ToString("MMM yyyy", culture));
            var entry = perMonth.FirstOrDefault(x => x.Year == month.Year && x.Month == month.Month);
            model.MonthCounts.Add(entry?.Count ?? 0);
            model.MonthRevenues.Add(entry?.Revenue ?? 0m);
        }

        return View(model);
    }
}
