using System.ComponentModel.DataAnnotations;
using FinanceManager.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FinanceManager.Areas.Identity.Pages.Account.Manage;

[Authorize]
public class EmailModel(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager) : PageModel
{
    [Display(Name = "Текущая электронная почта")]
    public string Email { get; set; } = string.Empty;
    public bool IsEmailConfirmed { get; set; }

    [TempData]
    public string StatusMessage { get; set; } = string.Empty;

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public class InputModel
    {
        [Required(ErrorMessage = "Введите новый email.")]
        [EmailAddress(ErrorMessage = "Введите корректный email.")]
        [Display(Name = "Новая электронная почта")]
        public string NewEmail { get; set; } = string.Empty;
    }

    public async Task<IActionResult> OnGetAsync()
    {
        var user = await userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound("Пользователь не найден.");
        }

        await LoadAsync(user);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var user = await userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound("Пользователь не найден.");
        }

        if (!ModelState.IsValid)
        {
            await LoadAsync(user);
            return Page();
        }

        var email = await userManager.GetEmailAsync(user);
        if (Input.NewEmail != email)
        {
            await userManager.SetEmailAsync(user, Input.NewEmail);
            await userManager.SetUserNameAsync(user, Input.NewEmail);
            user.EmailConfirmed = true;
            await userManager.UpdateAsync(user);
            await signInManager.RefreshSignInAsync(user);
            StatusMessage = "Электронная почта обновлена.";
        }
        else
        {
            StatusMessage = "Электронная почта не изменилась.";
        }

        return RedirectToPage();
    }

    private async Task LoadAsync(ApplicationUser user)
    {
        Email = await userManager.GetEmailAsync(user) ?? string.Empty;
        IsEmailConfirmed = await userManager.IsEmailConfirmedAsync(user);
        Input = new InputModel { NewEmail = Email };
    }
}
