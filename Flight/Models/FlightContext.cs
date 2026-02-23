using Microsoft.EntityFrameworkCore;

namespace Flight.Models
{
    public class FlightContext : DbContext
    {
        public FlightContext(DbContextOptions<FlightContext> options)
            : base(options)
        {
        }

        public DbSet<Flight> Flights => Set<Flight>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Flight>().HasData(
                new Flight {
                    FlightNumber="UA3321",
                    From="Chicago",
                    To="New York",
                    Date=new DateTime(2026,2,15),
                    Price=235
                },
                new Flight {
                    FlightNumber="QA1078",
                    From="Dubai",
                    To="London",
                    Date=new DateTime(2026,3,1),
                    Price=590
                },
                new Flight {
                    FlightNumber="CA9087",
                    From="Hong Kong",
                    To="San Francisco",
                    Date=new DateTime(2026,6,15),
                    Price=900
                }
            );
        }
    }
}