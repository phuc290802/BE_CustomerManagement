using Microsoft.EntityFrameworkCore;
using CustomerManagementAPI.Models;

namespace CustomerManagementAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Customer> Customers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>().HasData(new User
            {
                Id = 1,
                Username = "admin",
                PasswordHash = "$2a$11$8fQJHqSxV1sKq8n1z7z0xOe5h7hKqWwK1Q0xJc8sR3p0Z7K9y1K5e",
                FullName = "Administrator",
                CreatedAt = DateTime.SpecifyKind(
                    new DateTime(2024, 1, 1),
                    DateTimeKind.Utc
                )
            });

            modelBuilder.Entity<Customer>(entity =>
            {
                entity.Property(x => x.CreatedAt)
                    .HasColumnType("datetime");

                entity.Property(x => x.UpdatedAt)
                    .HasColumnType("datetime");
            });
        }
    }
}