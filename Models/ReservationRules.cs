using System.Linq.Expressions;

namespace CarRental.Models;

public static class ReservationRules
{
    // days charged = end date minus start date
    public static decimal CalculateTotal(DateTime start, DateTime end, decimal pricePerDay) =>
        (end - start).Days * pricePerDay;

    // two periods overlap when each one starts before the other ends; cancelled reservations never block
    public static Expression<Func<Reservation, bool>> Overlaps(DateTime start, DateTime end) =>
        r => r.Status != ReservationStatus.Cancelled && r.StartDate < end && r.EndDate > start;
}
