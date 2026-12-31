using Microsoft.EntityFrameworkCore;
using Admission_Portal.Models;
using System.Security.Cryptography;
using System.Text;

namespace Admission_Portal.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<AdmissionApplication> Applications { get; set; } = null!;
        public DbSet<PrincipalDecision> PrincipalDecisions { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships
            modelBuilder.Entity<AdmissionApplication>()
                .HasOne(a => a.User)
                .WithMany(u => u.Applications)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PrincipalDecision>()
                .HasOne(d => d.Application)
                .WithMany()
                .HasForeignKey(d => d.ApplicationId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seed Principal User
            var principalPasswordHash = HashPassword("Principal@123");
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    FullName = "Dr. Arthur Vance (Principal)",
                    Email = "principal@university.edu",
                    PasswordHash = principalPasswordHash,
                    PhoneNumber = "+1 800-555-0199",
                    Role = UserRole.Principal,
                    CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                }
            );
        }

        public static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password + "_AdmissionPortal_Salt_2026"));
            return Convert.ToBase64String(bytes);
        }

        public static bool VerifyPassword(string enteredPassword, string storedHash)
        {
            var hash = HashPassword(enteredPassword);
            return hash == storedHash;
        }
    }
}
