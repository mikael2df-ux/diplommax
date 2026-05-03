using System.ComponentModel.DataAnnotations;
using FinanceManager.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FinanceManager.Areas.Identity.Pages.Account.Manage;

[Authorize]
public class IndexModel(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager) : PageModel
{
    [Display(Name = "Имя пользователя")]
    public string Username { get; set; } = string.Empty;

    [TempData]
    public string StatusMessage { get; set; } = string.Empty;

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public class InputModel
    {
        [Display(Name = "ФИО")]
        [StringLength(120, ErrorMessage = "ФИО не должно быть длиннее 120 символов.")]
        public string? FullName { get; set; }

        [Phone(ErrorMessage = "Введите корректный номер телефона.")]
        [Display(Name = "Номер телефона")]
        public string? PhoneNumber { get; set; }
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

        var phoneNumber = await userManager.GetPhoneNumberAsync(user);
        if (Input.PhoneNumber != phoneNumber)
        {
            var setPhoneResult = await userManager.SetPhoneNumberAsync(user, Input.PhoneNumber);
            if (!setPhoneResult.Succeeded)
            {
                StatusMessage = "Ошибка: не удалось обновить номер телефона.";
                return RedirectToPage();
            }
        }

        if (user.FullName != Input.FullName)
        {
            user.FullName = Input.FullName;
            var updateResult = await userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
            {
                StatusMessage = "Ошибка: не удалось обновить профиль.";
                return RedirectToPage();
            }
        }

        await signInManager.RefreshSignInAsync(user);
        StatusMessage = "Профиль обновлён.";
        return RedirectToPage();
    }

    private async Task LoadAsync(ApplicationUser user)
    {
        Username = await userManager.GetUserNameAsync(user) ?? string.Empty;
        Input = new InputModel
        {
            FullName = user.FullName,
            PhoneNumber = await userManager.GetPhoneNumberAsync(user)
        };
    }
}
