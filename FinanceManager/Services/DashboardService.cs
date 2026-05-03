using FinanceManager.Data;
using FinanceManager.Models;
using FinanceManager.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace FinanceManager.Services;

public class DashboardService(ApplicationDbContext context)
{
    public async Task<DashboardViewModel> GetDashboardAsync(string userId)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var monthStart = new DateOnly(today.Year, today.Month, 1);
        var monthEnd = monthStart.AddMonths(1).AddDays(-1);
        var historyStart = today.AddDays(-29);

        var monthTransactions = context.Transactions
            .AsNoTracking()
            .Where(x => x.UserId == userId && x.Date >= monthStart && x.Date <= monthEnd);

        var recentTransactions = await context.Transactions
            .AsNoTracking()
            .Include(x => x.Account)
            .Include(x => x.Category)
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.Date)
            .ThenByDescending(x => x.CreatedAt)
            .Take(8)
            .Select(x => new TransactionListItemViewModel
            {
                Id = x.Id,
                Type = x.Type,
                Amount = x.Amount,
                Date = x.Date,
                Description = x.Description,
                AccountName = x.Account == null ? string.Empty : x.Account.Name,
                CategoryName = x.Category == null ? string.Empty : x.Category.Name
            })
            .ToListAsync();

        var historyTransactions = await context.Transactions
            .AsNoTracking()
            .Where(x => x.UserId == userId && x.Date >= historyStart && x.Date <= today)
            .Select(x => new { x.Date, SignedAmount = x.Type == TransactionType.Income ? x.Amount : -x.Amount })
            .ToListAsync();

        var totalBalance = await context.Accounts
            .AsNoTracking()
            .Where(x => x.UserId == userId && !x.IsArchived)
            .SumAsync(x => x.CurrentBalance);

        var runningBalance = totalBalance - historyTransactions.Sum(x => x.SignedAmount);
        var balanceHistory = new List<BalanceHistoryItemViewModel>();
        for (var date = historyStart; date <= today; date = date.AddDays(1))
        {
            runningBalance += historyTransactions.Where(x => x.Date == date).Sum(x => x.SignedAmount);
            balanceHistory.Add(new BalanceHistoryItemViewModel
            {
                Date = date.ToString("dd.MM"),
                Balance = runningBalance
            });
        }

        return new DashboardViewModel
        {
            TotalBalance = totalBalance,
            MonthIncome = await monthTransactions.Where(x => x.Type == TransactionType.Income).SumAsync(x => x.Amount),
            MonthExpense = await monthTransactions.Where(x => x.Type == TransactionType.Expense).SumAsync(x => x.Amount),
            RecentTransactions = recentTransactions,
            ExpensesByCategory = await monthTransactions
                .Where(x => x.Type == TransactionType.Expense)
                .GroupBy(x => x.Category!.Name)
                .Select(x => new ChartItemViewModel { Label = x.Key, Value = x.Sum(t => t.Amount) })
                .OrderByDescending(x => x.Value)
                .ToListAsync(),
            BalanceHistory = balanceHistory,
            Goals = await context.FinancialGoals
                .AsNoTracking()
                .Where(x => x.UserId == userId && x.Status == GoalStatus.Active)
                .OrderByDescending(x => x.CreatedAt)
                .Take(4)
                .ToListAsync()
        };
    }
}
