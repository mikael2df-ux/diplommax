using System.Text;
using System.Text.Json;
using FinanceManager.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FinanceManager.Areas.Identity.Pages.Account.Manage;

[Authorize]
public class DownloadPersonalDataModel(UserManager<ApplicationUser> userManager) : PageModel
{
    public IActionResult OnGet()
    {
        return RedirectToPage("./PersonalData");
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var user = await userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound("Пользователь не найден.");
        }

        var personalData = new Dictionary<string, string?>
        {
            ["Id"] = user.Id,
            ["Email"] = user.Email,
            ["UserName"] = user.UserName,
            ["FullName"] = user.FullName,
            ["PhoneNumber"] = user.PhoneNumber,
            ["CreatedAt"] = user.CreatedAt.ToString("O")
        };

        var json = JsonSerializer.Serialize(personalData, new JsonSerializerOptions { WriteIndented = true });
        return File(Encoding.UTF8.GetBytes(json), "application/json", "personal-data.json");
    }
}
