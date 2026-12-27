using Microsoft.AspNetCore.Mvc;

namespace CarRental.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();

    // shown by UseExceptionHandler in production
    public IActionResult Error() => View();

    // shown by UseStatusCodePagesWithReExecute
    public IActionResult HttpError(int code) => View(code);
}