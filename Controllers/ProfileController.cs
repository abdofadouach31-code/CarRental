using CarRental.Models;
using CarRental.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CarRental.Controllers;

[Authorize]
public class ProfileController(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    ILang lang) : Controller
{
    public async Task<IActionResult> Index()
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return NotFound();

        ViewBag.PasswordModel = new ChangePasswordViewModel();
        return View(new ProfileViewModel
        {
            Email = user.Email ?? "",
            FullName = user.FullName,
            PhoneNumber = user.PhoneNumber ?? "",
            DriverLicenseNumber = user.DriverLicenseNumber
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateProfile(ProfileViewModel model)
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return NotFound();

        model.Email = user.Email ?? "";
        if (!ModelState.IsValid)
        {
            ViewBag.PasswordModel = new ChangePasswordViewModel();
            return View(nameof(Index), model);
        }

        user.FullName = model.FullName.Trim();
        user.PhoneNumber = model.PhoneNumber.Trim();
        user.DriverLicenseNumber = model.DriverLicenseNumber.Trim();

        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);
            ViewBag.PasswordModel = new ChangePasswordViewModel();
            return View(nameof(Index), model);
        }

        TempData["ProfileSuccess"] = lang.T("Profil mis à jour avec succès.", "Profile updated successfully.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return NotFound();

        if (!ModelState.IsValid)
        {
            TempData["PasswordError"] = lang.T(
                "Vérifiez les champs du mot de passe.",
                "Please check the password fields.");
            return RedirectToAction(nameof(Index));
        }

        var result = await userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
        if (!result.Succeeded)
        {
            TempData["PasswordError"] = string.Join(" ", result.Errors.Select(e => e.Description).Distinct());
            return RedirectToAction(nameof(Index));
        }

        await signInManager.RefreshSignInAsync(user);
        TempData["PasswordSuccess"] = lang.T("Mot de passe modifié avec succès.", "Password changed successfully.");
        return RedirectToAction(nameof(Index));
    }
}
