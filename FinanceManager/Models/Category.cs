using System.ComponentModel.DataAnnotations;

namespace FinanceManager.Models;

public class Category
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Display(Name = "Название")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Тип")]
    public CategoryType Type { get; set; }

    [Display(Name = "Родительская категория")]
    public Guid? ParentCategoryId { get; set; }
    public Category? ParentCategory { get; set; }

    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    public ICollection<Category> Children { get; set; } = new List<Category>();
    public ICollection<FinancialTransaction> Transactions { get; set; } = new List<FinancialTransaction>();
    public ICollection<Budget> Budgets { get; set; } = new List<Budget>();
}
