using CarRental.Models;

namespace CarRental.Tests;

public class PriceCalculationTests
{
    private static readonly DateTime Start = new(2027, 1, 10);

    [Theory]
    [InlineData(1, 250, 250)]
    [InlineData(2, 250, 500)]
    [InlineData(7, 320, 2240)]
    [InlineData(30, 600, 18000)]
    public void Total_is_days_times_price_per_day(int days, int pricePerDay, int expected)
    {
        var total = ReservationRules.CalculateTotal(Start, Start.AddDays(days), pricePerDay);

        Assert.Equal(expected, total);
    }

    [Fact]
    public void Total_keeps_decimal_prices()
    {
        var total = ReservationRules.CalculateTotal(Start, Start.AddDays(3), 99.5m);

        Assert.Equal(298.5m, total);
    }
}