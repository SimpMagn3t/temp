using Microsoft.EntityFrameworkCore;

namespace Directory_Management
{
    public class ApplicationDbContext : DbContext
    {
        // Constructor to pass DbContextOptions to the base class
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // DbSet properties to represent tables in the database
        public DbSet<Business> Businesses { get; set; }
        public DbSet<Category> Categories { get; set; }
    }
}
