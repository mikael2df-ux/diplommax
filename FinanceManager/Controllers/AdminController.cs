using FinanceManager.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinanceManager.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController(UserManager<ApplicationUser> userManager) : Controller
{
    public async Task<IActionResult> Users()
    {
        return View(await userManager.Users.OrderBy(x => x.Email).ToListAsync());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleAdmin(string id)
    {
        var user = await userManager.FindByIdAsync(id);
        if (user == null)
        {
            return NotFound();
        }

        if (await userManager.IsInRoleAsync(user, "Admin"))
        {
            await userManager.RemoveFromRoleAsync(user, "Admin");
            await userManager.AddToRoleAsync(user, "User");
        }
        else
        {
            await userManager.AddToRoleAsync(user, "Admin");
        }

        return RedirectToAction(nameof(Users));
    }
}
