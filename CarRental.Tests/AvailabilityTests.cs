using CarRental.Models;

namespace CarRental.Tests;

public class AvailabilityTests
{
    private static DateTime Day(int day) => new(2027, 1, day);

    private static Reservation Existing(ReservationStatus status) =>
        new() { StartDate = Day(10), EndDate = Day(12), Status = status };

    private static bool Overlaps(Reservation existing, int newStart, int newEnd) =>
        ReservationRules.Overlaps(Day(newStart), Day(newEnd)).Compile()(existing);

    [Theory]
    [InlineData(11, 13)] // starts inside the existing period
    [InlineData(9, 11)]  // ends inside it
    [InlineData(10, 12)] // same dates
    [InlineData(11, 12)] // fully inside
    [InlineData(9, 14)]  // fully around it
    public void Overlapping_periods_are_refused(int newStart, int newEnd)
    {
        Assert.True(Overlaps(Existing(ReservationStatus.Confirmed), newStart, newEnd));
    }

    [Theory]
    [InlineData(12, 14)] // starts the day the existing one ends
    [InlineData(8, 10)]  // ends the day the existing one starts
    [InlineData(1, 5)]   // well before
    [InlineData(20, 22)] // well after
    public void Periods_that_do_not_overlap_are_accepted(int newStart, int newEnd)
    {
        Assert.False(Overlaps(Existing(ReservationStatus.Confirmed), newStart, newEnd));
    }

    [Theory]
    [InlineData(ReservationStatus.Pending)]
    [InlineData(ReservationStatus.Confirmed)]
    [InlineData(ReservationStatus.Completed)]
    public void Active_reservations_block_the_dates(ReservationStatus status)
    {
        Assert.True(Overlaps(Existing(status), 11, 13));
    }

    [Fact]
    public void Cancelled_reservation_does_not_block_the_dates()
    {
        Assert.False(Overlaps(Existing(ReservationStatus.Cancelled), 11, 13));
    }
}