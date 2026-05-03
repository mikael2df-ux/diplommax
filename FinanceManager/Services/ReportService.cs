using FinanceManager.Data;
using FinanceManager.Models;
using FinanceManager.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace FinanceManager.Services;

public class ReportService(ApplicationDbContext context)
{
    public IQueryable<FinancialTransaction> BuildQuery(
        string userId,
        DateOnly startDate,
        DateOnly endDate,
        Guid? categoryId,
        Guid? accountId,
        TransactionType? type)
    {
        var query = context.Transactions
            .AsNoTracking()
            .Include(x => x.Account)
            .Include(x => x.Category)
            .Include(x => x.Tags)
            .Where(x => x.UserId == userId && x.Date >= startDate && x.Date <= endDate);

        if (categoryId.HasValue)
        {
            query = query.Where(x => x.CategoryId == categoryId.Value);
        }

        if (accountId.HasValue)
        {
            query = query.Where(x => x.AccountId == accountId.Value);
        }

        if (type.HasValue)
        {
            query = query.Where(x => x.Type == type.Value);
        }

        return query;
    }

    public async Task<ReportViewModel> GetReportAsync(
        string userId,
        DateOnly? startDate,
        DateOnly? endDate,
        Guid? categoryId,
        Guid? accountId,
        TransactionType? type)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var start = startDate ?? new DateOnly(today.Year, today.Month, 1);
        var end = endDate ?? today;
        var transactions = await BuildQuery(userId, start, end, categoryId, accountId, type)
            .OrderByDescending(x => x.Date)
            .ThenByDescending(x => x.CreatedAt)
            .ToListAsync();

        return new ReportViewModel
        {
            StartDate = start,
            EndDate = end,
            CategoryId = categoryId,
            AccountId = accountId,
            Type = type,
            TotalIncome = transactions.Where(x => x.Type == TransactionType.Income).Sum(x => x.Amount),
            TotalExpense = transactions.Where(x => x.Type == TransactionType.Expense).Sum(x => x.Amount),
            Transactions = transactions.Select(x => new TransactionListItemViewModel
            {
                Id = x.Id,
                Type = x.Type,
                Amount = x.Amount,
                Date = x.Date,
                Description = x.Description,
                AccountName = x.Account?.Name ?? string.Empty,
                CategoryName = x.Category?.Name ?? string.Empty
            }).ToList(),
            ExpensesByCategory = transactions
                .Where(x => x.Type == TransactionType.Expense)
                .GroupBy(x => x.Category?.Name ?? "Без категории")
                .Select(x => new ChartItemViewModel { Label = x.Key, Value = x.Sum(t => t.Amount) })
                .OrderByDescending(x => x.Value)
                .ToList(),
            IncomeExpenseByMonth = transactions
                .GroupBy(x => $"{x.Date.Year:D4}-{x.Date.Month:D2}")
                .Select(x => new IncomeExpenseItemViewModel
                {
                    Period = x.Key,
                    Income = x.Where(t => t.Type == TransactionType.Income).Sum(t => t.Amount),
                    Expense = x.Where(t => t.Type == TransactionType.Expense).Sum(t => t.Amount)
                })
                .OrderBy(x => x.Period)
                .ToList()
        };
    }
}
