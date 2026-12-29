using System.Globalization;
using CarRental.Models;

namespace CarRental.Services;

public interface ILang
{
    string Current { get; }
    bool IsEn { get; }
    CultureInfo Culture { get; }
    string T(string fr, string en);
    string EnumText(Transmission transmission);
    string EnumText(Fuel fuel);
    string EnumText(ReservationStatus status);
}

public class LangService(IHttpContextAccessor httpContextAccessor) : ILang
{
    public const string CookieName = "car_rental_lang";

    public string Current
    {
        get
        {
            var value = httpContextAccessor.HttpContext?.Request.Cookies[CookieName];
            return string.Equals(value, "en", StringComparison.OrdinalIgnoreCase) ? "en" : "fr";
        }
    }

    public bool IsEn => Current == "en";

    public CultureInfo Culture => new(IsEn ? "en-US" : "fr-FR");

    public string T(string fr, string en) => IsEn ? en : fr;

    public string EnumText(Transmission transmission) => transmission switch
    {
        Transmission.Manual => T("Manuelle", "Manual"),
        Transmission.Automatic => T("Automatique", "Automatic"),
        _ => transmission.ToString()
    };

    public string EnumText(Fuel fuel) => fuel switch
    {
        Fuel.Petrol => T("Essence", "Petrol"),
        Fuel.Diesel => "Diesel",
        Fuel.Hybrid => T("Hybride", "Hybrid"),
        Fuel.Electric => T("Électrique", "Electric"),
        _ => fuel.ToString()
    };

    public string EnumText(ReservationStatus status) => status switch
    {
        ReservationStatus.Pending => T("En attente", "Pending"),
        ReservationStatus.Confirmed => T("Confirmée", "Confirmed"),
        ReservationStatus.Cancelled => T("Annulée", "Cancelled"),
        ReservationStatus.Completed => T("Terminée", "Completed"),
        _ => status.ToString()
    };
}
