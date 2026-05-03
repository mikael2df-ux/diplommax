using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinanceManager.Models;

public class FinancialGoal
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Display(Name = "Название")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Целевая сумма")]
    public decimal TargetAmount { get; set; }

    [Display(Name = "Накоплено")]
    public decimal CurrentAmount { get; set; }

    [Display(Name = "Срок")]
    public DateOnly? Deadline { get; set; }

    [Display(Name = "Описание")]
    public string? Description { get; set; }

    [Display(Name = "Статус")]
    public GoalStatus Status { get; set; } = GoalStatus.Active;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    [NotMapped]
    public decimal ProgressPercent => TargetAmount <= 0 ? 0 : Math.Min(100, Math.Round(CurrentAmount / TargetAmount * 100, 2));
}
