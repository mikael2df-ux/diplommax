using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using FinanceManager.Models;

namespace FinanceManager.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<FinancialTransaction> Transactions => Set<FinancialTransaction>();
    public DbSet<Budget> Budgets => Set<Budget>();
    public DbSet<FinancialGoal> FinancialGoals => Set<FinancialGoal>();
    public DbSet<Tag> Tags => Set<Tag>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Account>()
            .Property(x => x.InitialBalance)
            .HasPrecision(18, 2);

        builder.Entity<Account>()
            .Property(x => x.CurrentBalance)
            .HasPrecision(18, 2);

        builder.Entity<FinancialTransaction>()
            .Property(x => x.Amount)
            .HasPrecision(18, 2);

        builder.Entity<Budget>()
            .Property(x => x.LimitAmount)
            .HasPrecision(18, 2);

        builder.Entity<FinancialGoal>()
            .Property(x => x.TargetAmount)
            .HasPrecision(18, 2);

        builder.Entity<FinancialGoal>()
            .Property(x => x.CurrentAmount)
            .HasPrecision(18, 2);

        builder.Entity<Category>()
            .HasOne(x => x.ParentCategory)
            .WithMany(x => x.Children)
            .HasForeignKey(x => x.ParentCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<FinancialTransaction>()
            .HasMany(x => x.Tags)
            .WithMany(x => x.Transactions)
            .UsingEntity(j => j.ToTable("TransactionTags"));

        builder.Entity<Account>()
            .HasIndex(x => new { x.UserId, x.Name })
            .IsUnique();

        builder.Entity<Category>()
            .HasIndex(x => new { x.UserId, x.Name, x.Type })
            .IsUnique();

        builder.Entity<Tag>()
            .HasIndex(x => new { x.UserId, x.Name })
            .IsUnique();
    }
}
