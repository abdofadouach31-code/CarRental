namespace CarRental.Models;

public record ClientListItem(
    string FullName,
    string? Email,
    string? Phone,
    string DriverLicenseNumber,
    int ReservationCount);