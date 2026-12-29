using CarRental.Models;
using CarRental.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// checks the anti-forgery token on every POST, so a forgotten attribute can never open a hole
builder.Services.AddControllersWithViews(options =>
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ILang, LangService>();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.User.RequireUniqueEmail = true;
    options.Password.RequireNonAlphanumeric = false; // 6+ characters, with upper, lower and digit
})
    .AddEntityFrameworkStores<AppDbContext>()
    .AddErrorDescriber<FrenchIdentityErrorDescriber>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// 404, 400, 405... re-run the pipeline on our own page, keeping the layout
app.UseStatusCodePagesWithReExecute("/Home/HttpError", "?code={0}");

app.UseHttpsRedirection();
app.UseStaticFiles(); // serves images uploaded while the app is running
app.UseRequestLocalization("en-US"); // decimals always use a dot (250.50), so form and validation agree
app.UseRouting();
app.UseAuthentication(); // who is the user?
app.UseAuthorization();  // is the user allowed?

app.MapStaticAssets();
app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

using (var scope = app.Services.CreateScope())
{
    await IdentitySeeder.SeedAsync(scope.ServiceProvider);
}

app.Run();