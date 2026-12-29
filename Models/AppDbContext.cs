using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CarRental.Models;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Car> Cars => Set<Car>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<CarReview> CarReviews => Set<CarReview>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Restrict: a category or car that is still used cannot be deleted
        builder.Entity<Car>()
            .HasOne(c => c.Category)
            .WithMany(c => c.Cars)
            .HasForeignKey(c => c.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Reservation>()
            .HasOne(r => r.Car)
            .WithMany(c => c.Reservations)
            .HasForeignKey(r => r.CarId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<CarReview>()
            .HasOne(r => r.Car)
            .WithMany(c => c.Reviews)
            .HasForeignKey(r => r.CarId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<CarReview>()
            .HasOne(r => r.User)
            .WithMany()
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<CarReview>()
            .HasIndex(r => new { r.CarId, r.UserId })
            .IsUnique();

        builder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Citadine" },
            new Category { Id = 2, Name = "Berline" },
            new Category { Id = 3, Name = "SUV" });

        builder.Entity<Car>().HasData(
            new Car { Id = 1, Brand = "Dacia", Model = "Sandero", Year = 2024, PricePerDay = 250, Transmission = Transmission.Manual, Fuel = Fuel.Diesel, Seats = 5, CategoryId = 1 },
            new Car { Id = 2, Brand = "Peugeot", Model = "301", Year = 2023, PricePerDay = 320, Transmission = Transmission.Manual, Fuel = Fuel.Diesel, Seats = 5, CategoryId = 2 },
            new Car { Id = 3, Brand = "Hyundai", Model = "Tucson", Year = 2025, PricePerDay = 600, Transmission = Transmission.Automatic, Fuel = Fuel.Diesel, Seats = 5, CategoryId = 3 });
    }
}