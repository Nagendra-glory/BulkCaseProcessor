using Microsoft.EntityFrameworkCore;
using BulkCaseProcessor.Models;

namespace BulkCaseProcessor.Data
{
    public class BulkCaseDbContext : DbContext
    {
        public BulkCaseDbContext(DbContextOptions<BulkCaseDbContext> options)
            : base(options) { }

        public DbSet<BulkCaseRecord> BulkCases { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<BulkCaseRecord>()
                .ToTable("Transaction.BulkCase", "dbo")
                .HasKey(b => b.BulkCaseId);
        }
    }
}
