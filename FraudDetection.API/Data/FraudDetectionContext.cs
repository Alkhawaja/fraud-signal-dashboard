using Microsoft.EntityFrameworkCore;
using FraudDetection.API.Models;

namespace FraudDetection.API.Data
{
    /// <summary>
    /// Entity Framework DbContext for fraud detection data
    /// </summary>
    public class FraudDetectionContext : DbContext
    {
        public FraudDetectionContext(DbContextOptions<FraudDetectionContext> options) : base(options) { }

        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<UserProfile> UserProfiles { get; set; }
        public DbSet<FraudAlert> FraudAlerts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Transaction
            modelBuilder.Entity<Transaction>()
                .HasKey(t => t.Id);

            modelBuilder.Entity<Transaction>()
                .Property(t => t.Timestamp)
                .HasDefaultValueSql("GETUTCDATE()");

            modelBuilder.Entity<Transaction>()
                .Property(t => t.FraudSignals)
                .HasConversion(
                    v => string.Join(',', v),
                    v => v.Split(',', System.StringSplitOptions.RemoveEmptyEntries).ToList()
                );

            // UserProfile
            modelBuilder.Entity<UserProfile>()
                .HasKey(u => u.Id);

            modelBuilder.Entity<UserProfile>()
                .HasMany(u => u.Transactions)
                .WithOne()
                .HasForeignKey(t => t.UserId);

            // FraudAlert
            modelBuilder.Entity<FraudAlert>()
                .HasKey(a => a.Id);

            modelBuilder.Entity<FraudAlert>()
                .Property(a => a.Reasons)
                .HasConversion(
                    v => string.Join('|', v),
                    v => v.Split('|', System.StringSplitOptions.RemoveEmptyEntries).ToList()
                );

            modelBuilder.Entity<FraudAlert>()
                .HasOne(a => a.Transaction)
                .WithMany()
                .HasForeignKey(a => a.TransactionId);

            // Indexes for performance
            modelBuilder.Entity<Transaction>()
                .HasIndex(t => t.UserId);

            modelBuilder.Entity<Transaction>()
                .HasIndex(t => t.Timestamp);

            modelBuilder.Entity<FraudAlert>()
                .HasIndex(a => a.Status);
        }
    }
}
