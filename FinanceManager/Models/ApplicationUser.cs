using Microsoft.AspNetCore.Identity;

namespace FinanceManager.Models;

public class ApplicationUser : IdentityUser
{
    public string? FullName { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Account> Accounts { get; set; } = new List<Account>();
    public ICollection<Category> Categories { get; set; } = new List<Category>();
    public ICollection<FinancialTransaction> Transactions { get; set; } = new List<FinancialTransaction>();
    public ICollection<Budget> Budgets { get; set; } = new List<Budget>();
    public ICollection<FinancialGoal> FinancialGoals { get; set; } = new List<FinancialGoal>();
}
