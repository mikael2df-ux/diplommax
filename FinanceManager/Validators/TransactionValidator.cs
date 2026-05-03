using FinanceManager.Models;
using FluentValidation;

namespace FinanceManager.Validators;

public class TransactionValidator : AbstractValidator<FinancialTransaction>
{
    public TransactionValidator()
    {
        RuleFor(x => x.Type).IsInEnum();
        RuleFor(x => x.Amount).GreaterThan(0).PrecisionScale(18, 2, true);
        RuleFor(x => x.AccountId).NotEmpty();
        RuleFor(x => x.CategoryId).NotEmpty();
        RuleFor(x => x.Description).MaximumLength(500);
        RuleFor(x => x.Notes).MaximumLength(1000);
    }
}
