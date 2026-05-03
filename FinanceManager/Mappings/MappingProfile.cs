using AutoMapper;
using FinanceManager.Models;
using FinanceManager.ViewModels;

namespace FinanceManager.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Account, Account>();
        CreateMap<Category, Category>();
        CreateMap<FinancialTransaction, TransactionListItemViewModel>()
            .ForMember(x => x.AccountName, opt => opt.MapFrom(x => x.Account == null ? string.Empty : x.Account.Name))
            .ForMember(x => x.CategoryName, opt => opt.MapFrom(x => x.Category == null ? string.Empty : x.Category.Name));
    }
}
