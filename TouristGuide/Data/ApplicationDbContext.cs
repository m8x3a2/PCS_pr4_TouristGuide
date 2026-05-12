using Microsoft.EntityFrameworkCore;
using TouristGuide.Models;

namespace TouristGuide.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<City> Cities { get; set; }
        public DbSet<Attraction> Attractions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed data - несколько городов для демонстрации
            modelBuilder.Entity<City>().HasData(
                new City
                {
                    Id = 1,
                    Name = "Москва",
                    Region = "Московская область",
                    Population = 12500000,
                    History = "Москва — столица России, один из крупнейших городов мира. Основана в 1147 году.",
                    CoatOfArmsPath = "/images/cities/moscow_coat.png",
                    PhotoPath = "/images/cities/moscow.png"
                },
                new City
                {
                    Id = 2,
                    Name = "Санкт-Петербург",
                    Region = "Ленинградская область",
                    Population = 5600000,
                    History = "Санкт-Петербург основан Петром I в 1703 году. Был столицей Российской империи.",
                    CoatOfArmsPath = "/images/cities/spb_coat.png",
                    PhotoPath = "/images/cities/spb.png"
                }
            );

            modelBuilder.Entity<Attraction>().HasData(
                new Attraction
                {
                    Id = 1,
                    Name = "Красная площадь",
                    Description = "Главная площадь Москвы, объект всемирного наследия ЮНЕСКО.",
                    History = "Красная площадь существует с конца XV века и является историческим центром Москвы.",
                    PhotoPath = "/images/attractions/red_square.png",
                    WorkingHours = "Открыта круглосуточно",
                    TicketPrice = null,
                    CityId = 1
                },
                new Attraction
                {
                    Id = 2,
                    Name = "Эрмитаж",
                    Description = "Один из крупнейших художественных музеев мира.",
                    History = "Эрмитаж основан в 1764 году Екатериной II как частная коллекция.",
                    PhotoPath = "/images/attractions/hermitage.png",
                    WorkingHours = "Вт–Вс: 10:30–18:00, Ср: 10:30–21:00",
                    TicketPrice = 600,
                    CityId = 2
                }
            );
        }
    }
}
