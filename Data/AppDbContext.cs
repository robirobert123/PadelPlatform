using Microsoft.EntityFrameworkCore;
using PadelPlatform.Models;
   
namespace PadelPlatform.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Court> Courts { get; set; }
        public DbSet<Reservation> Reservations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Name = "Admin",
                    Email = "admin@admin.com",
                    Password = BCrypt.Net.BCrypt.HashPassword("admin123"),
                    Role = "Admin",
                    CreatedAt = new DateTime(2024, 1, 1)
                }
            );

            modelBuilder.Entity<Court>().HasData(
                    new Court
                    {
                        Id = 1,
                        Name = "Court 1",
                        Description = "Teren acoperit",
                        PricePerHour = 80,
                        IsAvailable = true
                    },
                    new Court
                    {
                        Id = 2,
                        Name = "Court 2",
                        Description = "Teren exterior",
                        PricePerHour = 60,
                        IsAvailable = true
                    },
                    new Court
                    {
                        Id = 3,
                        Name = "Court 3",
                        Description = "Teren VIP",
                        PricePerHour = 100,
                        IsAvailable = true
                    }
                );
        }

    }
}
