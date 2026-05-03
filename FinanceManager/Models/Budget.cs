using System.ComponentModel.DataAnnotations;

namespace FinanceManager.Models;

public class Budget
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Display(Name = "Название")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Период")]
    public BudgetPeriod Period { get; set; } = BudgetPeriod.Month;

    [Display(Name = "Дата начала")]
    public DateOnly StartDate { get; set; } = DateOnly.FromDateTime(new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1));

    [Display(Name = "Дата окончания")]
    public DateOnly EndDate { get; set; } = DateOnly.FromDateTime(new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(1).AddDays(-1));

    [Display(Name = "Лимит")]
    public decimal LimitAmount { get; set; }

    [Display(Name = "Категория")]
    public Guid CategoryId { get; set; }
    public Category? Category { get; set; }

    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }
}
