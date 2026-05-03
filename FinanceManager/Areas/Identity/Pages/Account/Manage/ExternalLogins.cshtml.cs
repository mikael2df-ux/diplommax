using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FinanceManager.Areas.Identity.Pages.Account.Manage;

[Authorize]
public class ExternalLoginsModel : PageModel
{
    public void OnGet()
    {
    }
}
