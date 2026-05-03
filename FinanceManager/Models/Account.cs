using System.ComponentModel.DataAnnotations;

namespace FinanceManager.Models;

public class Account
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Display(Name = "Название")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Тип счёта")]
    public AccountType Type { get; set; }

    [Display(Name = "Валюта")]
    public string Currency { get; set; } = "RUB";

    [Display(Name = "Начальный баланс")]
    public decimal InitialBalance { get; set; }

    [Display(Name = "Текущий баланс")]
    public decimal CurrentBalance { get; set; }

    [Display(Name = "Архивный")]
    public bool IsArchived { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    public ICollection<FinancialTransaction> Transactions { get; set; } = new List<FinancialTransaction>();
}
