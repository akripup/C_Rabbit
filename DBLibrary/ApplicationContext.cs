// using Microsoft.EntityFrameworkCore;

using Microsoft.EntityFrameworkCore;

namespace DBLibrary
{
    public class ApplicationContext : DbContext 
    {
        public DbSet<Order> Orders { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public ApplicationContext()
        {
            Database.EnsureCreated();
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=rabbitdb;Username=postgres;Password=leshaperv");
        }
    }
}
