using Microsoft.EntityFrameworkCore;
using EventPlanningCompany.Models;

namespace EventPlanningCompany.Data
{
    public class EventDbContext : DbContext
    {
        public DbSet<Event> Events { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=(local);Database=EventPlanningDb;Trusted_Connection=True;TrustServerCertificate=True");
        }
    }
}
