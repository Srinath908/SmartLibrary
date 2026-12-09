using IdentityDemoAPp.Models;
using Microsoft.EntityFrameworkCore;

namespace IdentityDemoAPp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Book> Books => Set<Book>();

        public DbSet<BorrowRequest> BorrowRequests => Set<BorrowRequest>();
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure User table
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Username).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.Property(e => e.PasswordHash).IsRequired();
                entity.Property(e => e.FullName).HasMaxLength(100);
                entity.Property(e => e.CreatedAt).IsRequired();
                entity.Property(e => e.IsActive).IsRequired();

                // Add unique constraints
                entity.HasIndex(e => e.Username).IsUnique();
                entity.HasIndex(e => e.Email).IsUnique();
            });

            // Seed initial data
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Username = "admin",
                    Email = "admin@example.com",
                    PasswordHash = "$2a$11$RwPfXfYcL9bU7pNmW0LHEO/yZQH6wMk7NYJvLGk9yJSvQGt4RKKWa", // BCrypt hash of "Admin@123"
                    FullName = "Administrator",
                    CreatedAt = DateTime.UtcNow,
                    LastLoginAt = null,
                    IsActive = true
                }
            );
        }
    }
}
