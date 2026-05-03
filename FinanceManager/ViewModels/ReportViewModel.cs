using FinanceManager.Models;

namespace FinanceManager.ViewModels;

public class ReportViewModel
{
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public Guid? CategoryId { get; set; }
    public Guid? AccountId { get; set; }
    public TransactionType? Type { get; set; }
    public decimal TotalIncome { get; set; }
    public decimal TotalExpense { get; set; }
    public decimal Result => TotalIncome - TotalExpense;
    public List<TransactionListItemViewModel> Transactions { get; set; } = [];
    public List<ChartItemViewModel> ExpensesByCategory { get; set; } = [];
    public List<IncomeExpenseItemViewModel> IncomeExpenseByMonth { get; set; } = [];
}
