namespace FinanceManager.ViewModels;

public class ChartItemViewModel
{
    public string Label { get; set; } = string.Empty;
    public decimal Value { get; set; }
}

public class BalanceHistoryItemViewModel
{
    public string Date { get; set; } = string.Empty;
    public decimal Balance { get; set; }
}

public class IncomeExpenseItemViewModel
{
    public string Period { get; set; } = string.Empty;
    public decimal Income { get; set; }
    public decimal Expense { get; set; }
}
