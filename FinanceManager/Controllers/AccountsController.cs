using FinanceManager.Data;
using FinanceManager.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinanceManager.Controllers;

[Authorize]
public class AccountsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager) : Controller
{
    public async Task<IActionResult> Index()
    {
        var userId = userManager.GetUserId(User)!;
        var accounts = await context.Accounts
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .OrderBy(x => x.IsArchived)
            .ThenBy(x => x.Name)
            .ToListAsync();

        return View(accounts);
    }

    public IActionResult Create()
    {
        return View(new Account { Currency = "RUB" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Type,Currency,InitialBalance")] Account account)
    {
        if (!ModelState.IsValid)
        {
            return View(account);
        }

        account.UserId = userManager.GetUserId(User)!;
        account.CurrentBalance = account.InitialBalance;
        context.Accounts.Add(account);
        await context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        var account = await FindOwnedAccountAsync(id);
        return account == null ? NotFound() : View(account);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, [Bind("Id,Name,Type,Currency,InitialBalance,CurrentBalance,IsArchived")] Account account)
    {
        if (id != account.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(account);
        }

        var existing = await FindOwnedAccountAsync(id);
        if (existing == null)
        {
            return NotFound();
        }

        existing.Name = account.Name;
        existing.Type = account.Type;
        existing.Currency = account.Currency;
        existing.InitialBalance = account.InitialBalance;
        existing.CurrentBalance = account.CurrentBalance;
        existing.IsArchived = account.IsArchived;
        await context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(Guid id)
    {
        var account = await FindOwnedAccountAsync(id);
        return account == null ? NotFound() : View(account);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        var account = await context.Accounts
            .Include(x => x.Transactions)
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userManager.GetUserId(User));

        if (account == null)
        {
            return NotFound();
        }

        if (account.Transactions.Count > 0)
        {
            account.IsArchived = true;
        }
        else
        {
            context.Accounts.Remove(account);
        }

        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private Task<Account?> FindOwnedAccountAsync(Guid id)
    {
        var userId = userManager.GetUserId(User)!;
        return context.Accounts.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);
    }
}
