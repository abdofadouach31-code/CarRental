namespace CarRental.Models;

public record TopCar(string Name, int Count);

public class DashboardViewModel
{
    public int TotalCars { get; set; }
    public int ActiveReservations { get; set; }
    public int PendingReservations { get; set; }
    public decimal MonthlyRevenue { get; set; }
    public List<TopCar> TopCars { get; set; } = [];
    public List<string> MonthLabels { get; set; } = [];
    public List<int> MonthCounts { get; set; } = [];
    public List<decimal> MonthRevenues { get; set; } = [];
}
