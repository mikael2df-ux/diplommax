using FinanceManager.Models;
using FluentValidation;

namespace FinanceManager.Validators;

public class FinancialGoalValidator : AbstractValidator<FinancialGoal>
{
    public FinancialGoalValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(120);
        RuleFor(x => x.TargetAmount).GreaterThan(0).PrecisionScale(18, 2, true);
        RuleFor(x => x.CurrentAmount).GreaterThanOrEqualTo(0).PrecisionScale(18, 2, true);
        RuleFor(x => x.Description).MaximumLength(500);
        RuleFor(x => x.Status).IsInEnum();
    }
}
