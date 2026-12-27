using CarRental.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarRental.Controllers;

[Authorize(Roles = "Admin")]
public class ClientsController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index(int page = 1)
    {
        // users that have the Client role; the Admin account is not listed
        var clients = db.Users
            .Where(u => db.UserRoles.Any(ur => ur.UserId == u.Id
                && db.Roles.Any(r => r.Id == ur.RoleId && r.Name == "Client")))
            .OrderBy(u => u.FullName)
            .Select(u => new ClientListItem(
                u.FullName, u.Email, u.PhoneNumber, u.DriverLicenseNumber, u.Reservations.Count));

        return View(await PaginatedList<ClientListItem>.CreateAsync(clients, page, 10));
    }
}