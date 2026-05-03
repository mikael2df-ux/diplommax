using FinanceManager.Models;

namespace FinanceManager.ViewModels;

public class DashboardViewModel
{
    public decimal TotalBalance { get; set; }
    public decimal MonthIncome { get; set; }
    public decimal MonthExpense { get; set; }
    public decimal MonthResult => MonthIncome - MonthExpense;
    public List<TransactionListItemViewModel> RecentTransactions { get; set; } = [];
    public List<ChartItemViewModel> ExpensesByCategory { get; set; } = [];
    public List<BalanceHistoryItemViewModel> BalanceHistory { get; set; } = [];
    public List<FinancialGoal> Goals { get; set; } = [];
}
