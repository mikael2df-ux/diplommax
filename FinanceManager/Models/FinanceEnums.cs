using System.ComponentModel.DataAnnotations;

namespace FinanceManager.Models;

public enum AccountType
{
    [Display(Name = "Наличные")]
    Cash = 1,

    [Display(Name = "Банковская карта")]
    BankCard = 2,

    [Display(Name = "Банковский счёт")]
    BankAccount = 3,

    [Display(Name = "Электронный кошелёк")]
    ElectronicWallet = 4,

    [Display(Name = "Накопительный счёт")]
    Savings = 5
}

public enum CategoryType
{
    [Display(Name = "Доход")]
    Income = 1,

    [Display(Name = "Расход")]
    Expense = 2
}

public enum TransactionType
{
    [Display(Name = "Доход")]
    Income = 1,

    [Display(Name = "Расход")]
    Expense = 2
}

public enum BudgetPeriod
{
    [Display(Name = "Месяц")]
    Month = 1,

    [Display(Name = "Квартал")]
    Quarter = 2,

    [Display(Name = "Год")]
    Year = 3,

    [Display(Name = "Произвольный период")]
    Custom = 4
}

public enum GoalStatus
{
    [Display(Name = "Активна")]
    Active = 1,

    [Display(Name = "Завершена")]
    Completed = 2,

    [Display(Name = "Приостановлена")]
    Paused = 3
}
