using HomeBudget.Data.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HomeBudget.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<RecurringTransaction> RecurringTransactions => Set<RecurringTransaction>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Transaction>().Property(t => t.Amount).HasPrecision(18, 2);
        builder.Entity<RecurringTransaction>().Property(t => t.Amount).HasPrecision(18, 2);

        builder.Entity<Category>().HasIndex(c => new { c.UserId, c.Name });
        builder.Entity<Transaction>().HasIndex(t => new { t.UserId, t.Date });
        builder.Entity<RecurringTransaction>().HasIndex(t => new { t.UserId, t.NextRunDate });

        builder.Entity<Transaction>()
            .HasOne(t => t.Category)
            .WithMany(c => c.Transactions)
            .HasForeignKey(t => t.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<RecurringTransaction>()
            .HasOne(t => t.Category)
            .WithMany()
            .HasForeignKey(t => t.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
