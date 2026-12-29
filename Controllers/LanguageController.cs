using CarRental.Services;
using Microsoft.AspNetCore.Mvc;

namespace CarRental.Controllers;

public class LanguageController : Controller
{
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Set(string lang, string? returnUrl = null)
    {
        var normalized = string.Equals(lang, "en", StringComparison.OrdinalIgnoreCase) ? "en" : "fr";

        Response.Cookies.Append(LangService.CookieName, normalized, new CookieOptions
        {
            Expires = DateTimeOffset.UtcNow.AddYears(1),
            IsEssential = true,
            HttpOnly = true,
            SameSite = SameSiteMode.Lax,
            Path = "/"
        });

        return Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl) : RedirectToAction("Index", "Home");
    }
}
