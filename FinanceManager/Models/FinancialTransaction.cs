using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinanceManager.Models;

public class FinancialTransaction
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Display(Name = "Тип")]
    public TransactionType Type { get; set; }

    [Display(Name = "Сумма")]
    public decimal Amount { get; set; }

    [Display(Name = "Дата")]
    public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [Display(Name = "Описание")]
    public string? Description { get; set; }

    [Display(Name = "Заметки")]
    public string? Notes { get; set; }

    [NotMapped]
    [Display(Name = "Теги")]
    public string? TagList { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Display(Name = "Счёт")]
    public Guid AccountId { get; set; }
    public Account? Account { get; set; }

    [Display(Name = "Категория")]
    public Guid CategoryId { get; set; }
    public Category? Category { get; set; }

    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    public ICollection<Tag> Tags { get; set; } = new List<Tag>();
}
