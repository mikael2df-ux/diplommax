using FinanceManager.Models;
using FluentValidation;

namespace FinanceManager.Validators;

public class BudgetValidator : AbstractValidator<Budget>
{
    public BudgetValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LimitAmount).GreaterThan(0).PrecisionScale(18, 2, true);
        RuleFor(x => x.CategoryId).NotEmpty();
        RuleFor(x => x.EndDate).GreaterThanOrEqualTo(x => x.StartDate);
    }
}
