using CarRental.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace CarRental.Controllers;

[Authorize(Roles = "Admin")]
public class CarsController(AppDbContext db, IWebHostEnvironment env) : Controller
{
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];

    public async Task<IActionResult> Index(int page = 1) =>
    View(await PaginatedList<Car>.CreateAsync(
        db.Cars.Include(c => c.Category).OrderBy(c => c.Brand).ThenBy(c => c.Model), page, 10));
    public async Task<IActionResult> Create()
    {
        await LoadCategories();
        return View(new Car());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Brand,Model,Year,PricePerDay,Transmission,Fuel,Seats,IsActive,CategoryId")] Car car,
        IFormFile? image)
    {
        if (image is { Length: > 0 }) ValidateImage(image);

        if (!ModelState.IsValid)
        {
            await LoadCategories();
            return View(car);
        }

        if (image is { Length: > 0 }) car.ImagePath = await SaveImage(image);

        db.Cars.Add(car);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var car = await db.Cars.FindAsync(id);
        if (car is null) return NotFound();

        await LoadCategories();
        return View(car);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, IFormFile? image, bool removeImage)
    {
        var car = await db.Cars.FindAsync(id);
        if (car is null) return NotFound();

        var updated = await TryUpdateModelAsync(car, "",
            c => c.Brand, c => c.Model, c => c.Year, c => c.PricePerDay,
            c => c.Transmission, c => c.Fuel, c => c.Seats, c => c.IsActive, c => c.CategoryId);

        if (image is { Length: > 0 }) ValidateImage(image);

        if (!updated || !ModelState.IsValid)
        {
            await LoadCategories();
            return View(car);
        }
        if (image is { Length: > 0 })
        {
            DeleteImage(car.ImagePath);
            car.ImagePath = await SaveImage(image);
        }
        else if (removeImage)
        {
            DeleteImage(car.ImagePath);
            car.ImagePath = null;
        }
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var car = await db.Cars.FindAsync(id);
        return car is null ? NotFound() : View(car);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var car = await db.Cars.FindAsync(id);
        if (car is null) return NotFound();

        if (await db.Reservations.AnyAsync(r => r.CarId == id))
        {
            ModelState.AddModelError("", "Cette voiture a des réservations : désactivez-la (case « Active ») au lieu de la supprimer.");
            return View(car);
        }

        DeleteImage(car.ImagePath);
        db.Cars.Remove(car);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadCategories() =>
        ViewBag.CategoryId = new SelectList(await db.Categories.OrderBy(c => c.Name).ToListAsync(), "Id", "Name");

    private void ValidateImage(IFormFile image)
    {
        var extension = Path.GetExtension(image.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension) || image.Length > 2 * 1024 * 1024)
            ModelState.AddModelError("", "L'image doit être un fichier .jpg, .png ou .webp de 2 Mo maximum.");
    }

    private async Task<string> SaveImage(IFormFile image)
    {
        var folder = Path.Combine(env.WebRootPath, "images", "cars");
        Directory.CreateDirectory(folder);

        var fileName = Guid.NewGuid() + Path.GetExtension(image.FileName).ToLowerInvariant();
        await using var stream = System.IO.File.Create(Path.Combine(folder, fileName));
        await image.CopyToAsync(stream);

        return "/images/cars/" + fileName;
    }

    private void DeleteImage(string? imagePath)
    {
        if (imagePath is null) return;

        var file = Path.Combine(env.WebRootPath, imagePath.TrimStart('/'));
        if (System.IO.File.Exists(file)) System.IO.File.Delete(file);
    }
}
