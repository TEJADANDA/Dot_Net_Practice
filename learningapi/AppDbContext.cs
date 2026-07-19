using Microsoft.EntityFrameworkCore;
using learningapi.Models; // Make sure this matches your namespace for Master

namespace learningapi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // This represents your table in the database
        public DbSet<Master> Phones { get; set; }
    }
}