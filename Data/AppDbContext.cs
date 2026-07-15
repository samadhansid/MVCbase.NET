using Microsoft.EntityFrameworkCore;
using MVCbase.NET.Models;

namespace MVCbase.NET.Data
{
    /// <summary>
    /// Application database context - replaces PHP's Model.php (PDO wrapper).
    /// Provides access to the Users table via Entity Framework Core.
    /// </summary>
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        /// <summary>
        /// Users table - maps to 'users' in the database.
        /// </summary>
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed a default admin user for testing
            // Password: "admin123" — pre-computed BCrypt hash (static to avoid EF Core PendingModelChangesWarning)
            modelBuilder.Entity<User>().HasData(new User
            {
                Id = 1,
                Name = "Admin",
                Email = "admin@example.com",
                Password = "$2a$11$KIvtMOZEJgpMVB2CF0MYneDqXjsWMjSMP1N8lRlMEhgjMTLdxVxbO",
                Role = "admin"
            });
        }
    }
}
